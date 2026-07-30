// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeGen;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Emit;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.CodeAnalysis.Symbols;
using Roslyn.Utilities;
using Sonar.CodeAnalysis.Java.Syntax;

namespace Sonar.CodeAnalysis.Java;

/// <summary>
/// A compilation that compiles nothing. Its only job is to be the thing an analyzer runs against: hold the trees,
/// hand out symbols and a semantic model, and - the part that actually matters - drive the compilation event queue
/// that the analyzer driver consumes.
/// </summary>
/// <remarks>
/// Of the ~95 abstract members on <see cref="Compilation"/>, about a dozen are on the analyzer path. The rest are
/// emit, references, metadata and tree mutation, and they throw.
/// </remarks>
internal sealed class JavaCompilation : Compilation
{
    private readonly ImmutableArray<SyntaxTree> _syntaxTrees;
    private readonly JavaCompilationOptions _options;
    private readonly ConcurrentDictionary<ClassDeclarationSyntax, JavaClassSymbol> _classSymbols;
    private readonly JavaAssemblySymbol _assembly;

    public static JavaCompilation Create(string assemblyName, IEnumerable<SyntaxTree> trees, JavaCompilationOptions? options = null) =>
        new(assemblyName,
            trees.ToImmutableArray(),
            options ?? JavaCompilationOptions.Default,
            new ConcurrentDictionary<ClassDeclarationSyntax, JavaClassSymbol>(),
            semanticModelProvider: null,
            eventQueue: null);

    private JavaCompilation(
        string? assemblyName,
        ImmutableArray<SyntaxTree> syntaxTrees,
        JavaCompilationOptions options,
        ConcurrentDictionary<ClassDeclarationSyntax, JavaClassSymbol> classSymbols,
        SemanticModelProvider? semanticModelProvider,
        AsyncQueue<CompilationEvent>? eventQueue)
        : base(assemblyName, ImmutableArray<MetadataReference>.Empty, new Dictionary<string, string>(), isSubmission: false, semanticModelProvider, eventQueue)
    {
        _syntaxTrees = syntaxTrees;
        _options = options;
        _classSymbols = classSymbols;
        _assembly = new JavaAssemblySymbol(this, assemblyName ?? "Java");
        // Mirrors CSharpCompilation: the driver expects this to be the first event on the queue.
        EventQueue?.TryEnqueue(new CompilationStartedEvent(this));
    }

    /// <remarks>
    /// Every clone carries the symbol cache, so the semantic model and the event queue hand out the same symbol
    /// instances. <c>CompilationWithAnalyzers</c> chains three of these before the driver ever runs.
    /// </remarks>
    private JavaCompilation Clone(SemanticModelProvider? semanticModelProvider, AsyncQueue<CompilationEvent>? eventQueue) =>
        new(AssemblyName, _syntaxTrees, _options, _classSymbols, semanticModelProvider, eventQueue);

    public override string Language => LanguageConstants.Java;

    public override bool IsCaseSensitive => true;

    public new JavaCompilationOptions Options => _options;

    protected override CompilationOptions CommonOptions => _options;

    protected internal override ImmutableArray<SyntaxTree> CommonSyntaxTrees => _syntaxTrees;

    /// <remarks>
    /// A <c>Debug.Assert</c> in <see cref="CompilationUnitCompletedEvent"/>'s constructor calls this.
    /// </remarks>
    protected override bool CommonContainsSyntaxTree(SyntaxTree? syntaxTree) =>
        syntaxTree is not null && _syntaxTrees.Contains(syntaxTree);

    protected override IAssemblySymbol CommonAssembly => _assembly;

    /// <remarks>
    /// Called unconditionally by the analyzer driver looking for <c>GeneratedCodeAttribute</c>. Returning null -
    /// rather than throwing - is what disables generated-code scanning and <c>[SuppressMessage]</c> resolution for
    /// this prototype.
    /// </remarks>
    protected override INamedTypeSymbol? CommonGetTypeByMetadataName(string metadataName) => null;

    internal override CommonMessageProvider MessageProvider => JavaMessageProvider.Instance;

    #region Symbols

    public JavaClassSymbol GetOrCreateClassSymbol(ClassDeclarationSyntax declaration) =>
        _classSymbols.GetOrAdd(declaration, x => new JavaClassSymbol(this, x));

    public JavaMethodSymbol GetMethodSymbol(MethodDeclarationSyntax declaration) =>
        GetOrCreateClassSymbol((ClassDeclarationSyntax)declaration.Parent!).Methods.Single(x => x.Declaration == declaration);

    #endregion

    #region Semantic model

    protected override SemanticModel CommonGetSemanticModel(SyntaxTree syntaxTree, SemanticModelOptions options) =>
        SemanticModelProvider?.GetSemanticModel(syntaxTree, this, options) ?? CreateSemanticModel(syntaxTree, options);

    internal override SemanticModel CreateSemanticModel(SyntaxTree syntaxTree, SemanticModelOptions options) =>
        new JavaSemanticModel(this, (JavaSyntaxTree)syntaxTree);

    #endregion

    #region Clones

    protected override Compilation CommonClone() => Clone(SemanticModelProvider, EventQueue);

    internal override Compilation WithEventQueue(AsyncQueue<CompilationEvent>? eventQueue) => Clone(SemanticModelProvider, eventQueue);

    internal override Compilation WithSemanticModelProvider(SemanticModelProvider semanticModelProvider) => Clone(semanticModelProvider, EventQueue);

    protected override Compilation CommonWithAssemblyName(string? outputName) =>
        new JavaCompilation(outputName, _syntaxTrees, _options, _classSymbols, SemanticModelProvider, EventQueue);

    protected override Compilation CommonWithOptions(CompilationOptions options) =>
        new JavaCompilation(AssemblyName, _syntaxTrees, (JavaCompilationOptions)options, _classSymbols, SemanticModelProvider, EventQueue);

    #endregion

    #region The event pump

    /// <summary>
    /// The whole reason a <see cref="Compilation"/> exists in this prototype. <c>CompilationWithAnalyzers</c> calls
    /// this, and every callback the analyzer will ever receive is dispatched from the events enqueued here:
    /// <c>RegisterSyntaxNodeAction</c> at compilation level is driven by <see cref="SymbolDeclaredCompilationEvent"/>,
    /// not by walking trees.
    /// </summary>
    /// <remarks>
    /// <c>EnsureCompilationEventQueueCompleted</c> is not optional: without it the driver awaits a
    /// <c>CompilationCompletedEvent</c> that never arrives and <c>GetAnalyzerDiagnosticsAsync</c> hangs forever.
    /// </remarks>
    public override ImmutableArray<Diagnostic> GetDiagnostics(CancellationToken cancellationToken = default)
    {
        if (EventQueue is not null)
        {
            foreach (var tree in _syntaxTrees)
            {
                foreach (var declaration in ((CompilationUnitSyntax)tree.GetRoot(cancellationToken)).Members)
                {
                    var classSymbol = GetOrCreateClassSymbol(declaration);
                    EventQueue.TryEnqueue(new SymbolDeclaredCompilationEvent(this, classSymbol));
                    foreach (var method in classSymbol.Methods)
                    {
                        EventQueue.TryEnqueue(new SymbolDeclaredCompilationEvent(this, method));
                    }
                }
                EventQueue.TryEnqueue(new CompilationUnitCompletedEvent(this, tree));
            }
            EnsureCompilationEventQueueCompleted();
        }
        return ImmutableArray<Diagnostic>.Empty;
    }

    internal override AnalyzerDriver CreateAnalyzerDriver(ImmutableArray<DiagnosticAnalyzer> analyzers, AnalyzerManager analyzerManager, SeverityFilter severityFilter) =>
        new AnalyzerDriver<SyntaxKind>(analyzers, node => ((JavaSyntaxNode)node).Kind(), analyzerManager, severityFilter, isComment: _ => false);

    #endregion

    #region Not supported — emit, references, metadata, tree mutation

    internal override ScriptCompilationInfo? CommonScriptCompilationInfo => throw new NotSupportedException();
    internal override void SerializePdbEmbeddedCompilationOptions(BlobBuilder builder) => throw new NotSupportedException();
    protected override INamedTypeSymbol CommonCreateErrorTypeSymbol(INamespaceOrTypeSymbol? container, string name, int arity) => throw new NotSupportedException();
    protected override INamespaceSymbol CommonCreateErrorNamespaceSymbol(INamespaceSymbol container, string name) => throw new NotSupportedException();
    protected override IPreprocessingSymbol CommonCreatePreprocessingSymbol(string name) => throw new NotSupportedException();
    internal override bool HasSubmissionResult() => throw new NotSupportedException();
    protected override Compilation CommonWithScriptCompilationInfo(ScriptCompilationInfo? info) => throw new NotSupportedException();
    protected override Compilation CommonAddSyntaxTrees(IEnumerable<SyntaxTree> trees) => throw new NotSupportedException();
    protected override Compilation CommonRemoveSyntaxTrees(IEnumerable<SyntaxTree> trees) => throw new NotSupportedException();
    protected override Compilation CommonRemoveAllSyntaxTrees() => throw new NotSupportedException();
    protected override Compilation CommonReplaceSyntaxTree(SyntaxTree oldTree, SyntaxTree newTree) => throw new NotSupportedException();
    internal override CommonReferenceManager CommonGetBoundReferenceManager() => throw new NotSupportedException();
    public override ImmutableArray<MetadataReference> DirectiveReferences => throw new NotSupportedException();
    internal override IEnumerable<ReferenceDirective> ReferenceDirectives => throw new NotSupportedException();
    internal override IDictionary<(string path, string content), MetadataReference> ReferenceDirectiveMap => throw new NotSupportedException();
    public override CompilationReference ToMetadataReference(ImmutableArray<string> aliases = default(ImmutableArray<string>), bool embedInteropTypes = false) => throw new NotSupportedException();
    protected override Compilation CommonWithReferences(IEnumerable<MetadataReference> newReferences) => throw new NotSupportedException();
    protected override ISymbol? CommonGetAssemblyOrModuleSymbol(MetadataReference reference) => throw new NotSupportedException();
    internal override TSymbol? GetSymbolInternal<TSymbol>(ISymbol? symbol) where TSymbol : class => throw new NotSupportedException();
    private protected override MetadataReference? CommonGetMetadataReference(IAssemblySymbol assemblySymbol) => throw new NotSupportedException();
    public override IEnumerable<AssemblyIdentity> ReferencedAssemblyNames => throw new NotSupportedException();
    protected override IModuleSymbol CommonSourceModule => throw new NotSupportedException();
    protected override INamespaceSymbol CommonGlobalNamespace => throw new NotSupportedException();
    protected override INamespaceSymbol? CommonGetCompilationNamespace(INamespaceSymbol namespaceSymbol) => throw new NotSupportedException();
    internal override CommonAnonymousTypeManager CommonAnonymousTypeManager => throw new NotSupportedException();
    protected override IMethodSymbol? CommonGetEntryPoint(CancellationToken cancellationToken) => throw new NotSupportedException();
    internal override ISymbolInternal CommonGetSpecialTypeMember(SpecialMember specialMember) => throw new NotSupportedException();
    internal override bool IsSystemTypeReference(ITypeSymbolInternal type) => throw new NotSupportedException();
    private protected override INamedTypeSymbolInternal CommonGetSpecialType(SpecialType specialType) => throw new NotSupportedException();
    internal override ISymbolInternal? CommonGetWellKnownTypeMember(WellKnownMember member) => throw new NotSupportedException();
    internal override ITypeSymbolInternal CommonGetWellKnownType(WellKnownType wellknownType) => throw new NotSupportedException();
    internal override bool IsAttributeType(ITypeSymbol type) => throw new NotSupportedException();
    protected override INamedTypeSymbol CommonObjectType => throw new NotSupportedException();
    protected override ITypeSymbol CommonDynamicType => throw new NotSupportedException();
    protected override ITypeSymbol? CommonScriptGlobalsType => throw new NotSupportedException();
    protected override INamedTypeSymbol? CommonScriptClass => throw new NotSupportedException();
    protected override IArrayTypeSymbol CommonCreateArrayTypeSymbol(ITypeSymbol elementType, int rank, NullableAnnotation elementNullableAnnotation) => throw new NotSupportedException();
    protected override IPointerTypeSymbol CommonCreatePointerTypeSymbol(ITypeSymbol elementType) => throw new NotSupportedException();
    protected override IFunctionPointerTypeSymbol CommonCreateFunctionPointerTypeSymbol( ITypeSymbol returnType, RefKind returnRefKind, ImmutableArray<ITypeSymbol> parameterTypes, ImmutableArray<RefKind> parameterRefKinds, SignatureCallingConvention callingConvention, ImmutableArray<INamedTypeSymbol> callingConventionTypes) => throw new NotSupportedException();
    protected override INamedTypeSymbol CommonCreateNativeIntegerTypeSymbol(bool signed) => throw new NotSupportedException();
    protected override INamedTypeSymbol CommonCreateTupleTypeSymbol( ImmutableArray<ITypeSymbol> elementTypes, ImmutableArray<string?> elementNames, ImmutableArray<Location?> elementLocations, ImmutableArray<NullableAnnotation> elementNullableAnnotations) => throw new NotSupportedException();
    protected override INamedTypeSymbol CommonCreateTupleTypeSymbol( INamedTypeSymbol underlyingType, ImmutableArray<string?> elementNames, ImmutableArray<Location?> elementLocations, ImmutableArray<NullableAnnotation> elementNullableAnnotations) => throw new NotSupportedException();
    protected override INamedTypeSymbol CommonCreateAnonymousTypeSymbol( ImmutableArray<ITypeSymbol> memberTypes, ImmutableArray<string> memberNames, ImmutableArray<Location> memberLocations, ImmutableArray<bool> memberIsReadOnly, ImmutableArray<NullableAnnotation> memberNullableAnnotations) => throw new NotSupportedException();
    protected override IMethodSymbol CommonCreateBuiltinOperator(string name, ITypeSymbol returnType, ITypeSymbol leftType, ITypeSymbol rightType) => throw new NotSupportedException();
    protected override IMethodSymbol CommonCreateBuiltinOperator(string name, ITypeSymbol returnType, ITypeSymbol operandType) => throw new NotSupportedException();
    public override CommonConversion ClassifyCommonConversion(ITypeSymbol source, ITypeSymbol destination) => throw new NotSupportedException();
    private protected override bool IsSymbolAccessibleWithinCore( ISymbol symbol, ISymbol within, ITypeSymbol? throughType) => throw new NotSupportedException();
    internal override IConvertibleConversion ClassifyConvertibleConversion(IOperation source, ITypeSymbol destination, out ConstantValue? constantValue) => throw new NotSupportedException();
    public override ImmutableArray<Diagnostic> GetParseDiagnostics(CancellationToken cancellationToken = default(CancellationToken)) => throw new NotSupportedException();
    public override ImmutableArray<Diagnostic> GetDeclarationDiagnostics(CancellationToken cancellationToken = default(CancellationToken)) => throw new NotSupportedException();
    public override ImmutableArray<Diagnostic> GetMethodBodyDiagnostics(CancellationToken cancellationToken = default(CancellationToken)) => throw new NotSupportedException();
    internal override void GetDiagnostics(CompilationStage stage, bool includeEarlierStages, DiagnosticBag diagnostics, CancellationToken cancellationToken = default) => throw new NotSupportedException();
    public override ImmutableArray<MetadataReference> GetUsedAssemblyReferences(CancellationToken cancellationToken = default(CancellationToken)) => throw new NotSupportedException();
    protected override void AppendDefaultVersionResource(Stream resourceStream) => throw new NotSupportedException();
    internal override byte LinkerMajorVersion => throw new NotSupportedException();
    internal override bool HasCodeToEmit() => throw new NotSupportedException();
    internal override bool IsDelaySigned => throw new NotSupportedException();
    internal override StrongNameKeys StrongNameKeys => throw new NotSupportedException();
    internal override CommonPEModuleBuilder? CreateModuleBuilder( EmitOptions emitOptions, IMethodSymbol? debugEntryPoint, Stream? sourceLinkStream, IEnumerable<EmbeddedText>? embeddedTexts, IEnumerable<ResourceDescription>? manifestResources, CompilationTestData? testData, DiagnosticBag diagnostics, CancellationToken cancellationToken) => throw new NotSupportedException();
    internal override bool CompileMethods( CommonPEModuleBuilder moduleBuilder, bool emittingPdb, DiagnosticBag diagnostics, Predicate<ISymbolInternal>? filterOpt, CancellationToken cancellationToken) => throw new NotSupportedException();
    internal override Guid DebugSourceDocumentLanguageId => throw new NotSupportedException();
    internal override void AddDebugSourceDocumentsForChecksumDirectives(DebugDocumentsBuilder documentsBuilder, SyntaxTree tree, DiagnosticBag diagnostics) => throw new NotSupportedException();
    internal override bool GenerateResources( CommonPEModuleBuilder moduleBuilder, Stream? win32Resources, bool useRawWin32Resources, DiagnosticBag diagnostics, CancellationToken cancellationToken) => throw new NotSupportedException();
    internal override bool GenerateDocumentationComments( Stream? xmlDocStream, string? outputNameOverride, DiagnosticBag diagnostics, CancellationToken cancellationToken) => throw new NotSupportedException();
    internal override void ReportUnusedImports( DiagnosticBag diagnostics, CancellationToken cancellationToken) => throw new NotSupportedException();
    internal override void CompleteTrees(SyntaxTree? filterTree) => throw new NotSupportedException();
    internal override EmitDifferenceResult EmitDifference( EmitBaseline baseline, IEnumerable<SemanticEdit> edits, Func<ISymbol, bool> isAddedSymbol, Stream metadataStream, Stream ilStream, Stream pdbStream, EmitDifferenceOptions options, CompilationTestData? testData, CancellationToken cancellationToken) => throw new NotSupportedException();
    internal override void ValidateDebugEntryPoint(IMethodSymbol debugEntryPoint, DiagnosticBag diagnostics) => throw new NotSupportedException();
    private protected override SymbolMatcher CreatePreviousToCurrentSourceAssemblyMatcher( EmitBaseline previousGeneration, SynthesizedTypeMaps otherSynthesizedTypes, IReadOnlyDictionary<ISymbolInternal, ImmutableArray<ISymbolInternal>> otherSynthesizedMembers, IReadOnlyDictionary<ISymbolInternal, ImmutableArray<ISymbolInternal>> otherDeletedMembers) => throw new NotSupportedException();
    internal override int GetSyntaxTreeOrdinal(SyntaxTree tree) => throw new NotSupportedException();
    internal override int CompareSourceLocations(Location loc1, Location loc2) => throw new NotSupportedException();
    internal override int CompareSourceLocations(SyntaxReference loc1, SyntaxReference loc2) => throw new NotSupportedException();
    internal override int CompareSourceLocations(SyntaxNode loc1, SyntaxNode loc2) => throw new NotSupportedException();
    public override bool ContainsSymbolsWithName(Func<string, bool> predicate, SymbolFilter filter = SymbolFilter.TypeAndMember, CancellationToken cancellationToken = default(CancellationToken)) => throw new NotSupportedException();
    public override IEnumerable<ISymbol> GetSymbolsWithName(Func<string, bool> predicate, SymbolFilter filter = SymbolFilter.TypeAndMember, CancellationToken cancellationToken = default(CancellationToken)) => throw new NotSupportedException();
    public override bool ContainsSymbolsWithName(string name, SymbolFilter filter = SymbolFilter.TypeAndMember, CancellationToken cancellationToken = default(CancellationToken)) => throw new NotSupportedException();
    public override IEnumerable<ISymbol> GetSymbolsWithName(string name, SymbolFilter filter = SymbolFilter.TypeAndMember, CancellationToken cancellationToken = default(CancellationToken)) => throw new NotSupportedException();
    internal override bool IsUnreferencedAssemblyIdentityDiagnosticCode(int code) => throw new NotSupportedException();
    private protected override bool SupportsRuntimeCapabilityCore(RuntimeCapability capability) => throw new NotSupportedException();

    #endregion
}
