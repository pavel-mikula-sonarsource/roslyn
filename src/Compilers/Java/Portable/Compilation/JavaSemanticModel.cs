// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Immutable;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.PooledObjects;
using Microsoft.CodeAnalysis.Text;
using Sonar.CodeAnalysis.Java.Syntax;

namespace Sonar.CodeAnalysis.Java;

/// <summary>
/// The declaration half of a semantic model and nothing else: which node declares which symbol. The entire
/// binding surface - expressions, types, data flow, lookup, operations - throws, because the grammar has no
/// expressions to bind.
/// </summary>
/// <remarks>
/// Deliberately does not override <c>GetTopmostNodeForDiagnosticAnalysis</c>,
/// <c>ShouldSkipSyntaxNodeAnalysis</c> or <c>GetSyntaxNodesToAnalyzeFilter</c>: those are virtual with defaults
/// that already do the right thing for a tree this shallow.
/// </remarks>
internal sealed class JavaSemanticModel : SemanticModel
{
    private readonly JavaCompilation _compilation;
    private readonly JavaSyntaxTree _tree;

    public JavaSemanticModel(JavaCompilation compilation, JavaSyntaxTree tree)
    {
        _compilation = compilation;
        _tree = tree;
    }

    public override string Language => LanguageConstants.Java;

    protected override Compilation CompilationCore => _compilation;

    protected override SyntaxTree SyntaxTreeCore => _tree;

    protected override SyntaxNode RootCore => _tree.GetRoot();

    public override bool IsSpeculativeSemanticModel => false;

    public override bool NullableAnalysisIsDisabled => true;

    public override int OriginalPositionForSpeculation => 0;

    protected override SemanticModel? ParentModelCore => null;

    internal override SemanticModel ContainingPublicModelOrSelf => this;

    // The parser throws rather than reporting, so a model over a parsed tree has nothing to say.
    public override ImmutableArray<Diagnostic> GetSyntaxDiagnostics(TextSpan? span = null, CancellationToken cancellationToken = default) =>
        ImmutableArray<Diagnostic>.Empty;

    public override ImmutableArray<Diagnostic> GetDeclarationDiagnostics(TextSpan? span = null, CancellationToken cancellationToken = default) =>
        ImmutableArray<Diagnostic>.Empty;

    public override ImmutableArray<Diagnostic> GetMethodBodyDiagnostics(TextSpan? span = null, CancellationToken cancellationToken = default) =>
        ImmutableArray<Diagnostic>.Empty;

    public override ImmutableArray<Diagnostic> GetDiagnostics(TextSpan? span = null, CancellationToken cancellationToken = default) =>
        ImmutableArray<Diagnostic>.Empty;

    protected override ISymbol? GetDeclaredSymbolCore(SyntaxNode declaration, CancellationToken cancellationToken = default) =>
        declaration switch
        {
            ClassDeclarationSyntax x => _compilation.GetOrCreateClassSymbol(x),
            MethodDeclarationSyntax x => _compilation.GetMethodSymbol(x),
            _ => null,
        };

    /// <remarks>
    /// Reached once per reported diagnostic through <c>SuppressMessageAttributeState</c>.
    /// </remarks>
    protected override ImmutableArray<ISymbol> GetDeclaredSymbolsCore(SyntaxNode declaration, CancellationToken cancellationToken = default) =>
        GetDeclaredSymbolCore(declaration, cancellationToken) is { } symbol
            ? ImmutableArray.Create(symbol)
            : ImmutableArray<ISymbol>.Empty;

    /// <remarks>
    /// One <see cref="DeclarationInfo"/> per class and per method, each with no executable code blocks - a method
    /// body in this grammar is always empty, so there is nothing in it to execute.
    /// </remarks>
    internal override void ComputeDeclarationsInNode(
        SyntaxNode node,
        ISymbol associatedSymbol,
        bool getSymbol,
        ArrayBuilder<DeclarationInfo> builder,
        CancellationToken cancellationToken,
        int? levelsToCompute = null)
    {
        switch (node)
        {
            case CompilationUnitSyntax unit:
                foreach (var @class in unit.Members)
                {
                    ComputeDeclarationsInNode(@class, associatedSymbol, getSymbol, builder, cancellationToken);
                }
                break;
            case ClassDeclarationSyntax @class:
                Add(@class);
                foreach (var method in @class.Members)
                {
                    Add(method);
                }
                break;
            case MethodDeclarationSyntax method:
                Add(method);
                break;
            default:
                throw new NotSupportedException($"Cannot compute declarations in {node.Kind()}.");
        }

        void Add(JavaSyntaxNode declaration) =>
            builder.Add(new DeclarationInfo(
                declaration,
                ImmutableArray<SyntaxNode>.Empty,
                getSymbol ? GetDeclaredSymbolCore(declaration, cancellationToken) : null));
    }

    internal override void ComputeDeclarationsInSpan(TextSpan span, bool getSymbol, ArrayBuilder<DeclarationInfo> builder, CancellationToken cancellationToken)
    {
        var all = ArrayBuilder<DeclarationInfo>.GetInstance();
        ComputeDeclarationsInNode(RootCore, associatedSymbol: null!, getSymbol, all, cancellationToken);
        foreach (var declaration in all)
        {
            if (declaration.DeclaredNode.FullSpan.OverlapsWith(span))
            {
                builder.Add(declaration);
            }
        }
        all.Free();
    }

    #region Not supported — the entire binding surface

    protected override ImmutableArray<ISymbol> LookupSymbolsCore(int position, INamespaceOrTypeSymbol? container, string? name, bool includeReducedExtensionMethods) => throw new NotSupportedException();
    protected override ImmutableArray<ISymbol> LookupBaseMembersCore(int position, string? name) => throw new NotSupportedException();
    protected override ImmutableArray<ISymbol> LookupStaticMembersCore(int position, INamespaceOrTypeSymbol? container, string? name) => throw new NotSupportedException();
    protected override ImmutableArray<ISymbol> LookupNamespacesAndTypesCore(int position, INamespaceOrTypeSymbol? container, string? name) => throw new NotSupportedException();
    protected override ImmutableArray<ISymbol> LookupLabelsCore(int position, string? name) => throw new NotSupportedException();
    protected override IOperation? GetOperationCore(SyntaxNode node, CancellationToken cancellationToken) => throw new NotSupportedException();
    protected override SymbolInfo GetSymbolInfoCore(SyntaxNode node, CancellationToken cancellationToken = default(CancellationToken)) => throw new NotSupportedException();
    protected override SymbolInfo GetSpeculativeSymbolInfoCore(int position, SyntaxNode expression, SpeculativeBindingOption bindingOption) => throw new NotSupportedException();
    protected override TypeInfo GetSpeculativeTypeInfoCore(int position, SyntaxNode expression, SpeculativeBindingOption bindingOption) => throw new NotSupportedException();
    protected override TypeInfo GetTypeInfoCore(SyntaxNode node, CancellationToken cancellationToken = default(CancellationToken)) => throw new NotSupportedException();
    protected override IAliasSymbol? GetAliasInfoCore(SyntaxNode nameSyntax, CancellationToken cancellationToken = default(CancellationToken)) => throw new NotSupportedException();
    protected override IAliasSymbol? GetSpeculativeAliasInfoCore(int position, SyntaxNode nameSyntax, SpeculativeBindingOption bindingOption) => throw new NotSupportedException();
    protected override ControlFlowAnalysis AnalyzeControlFlowCore(SyntaxNode firstStatement, SyntaxNode lastStatement) => throw new NotSupportedException();
    protected override ControlFlowAnalysis AnalyzeControlFlowCore(SyntaxNode statement) => throw new NotSupportedException();
    protected override DataFlowAnalysis AnalyzeDataFlowCore(SyntaxNode firstStatement, SyntaxNode lastStatement) => throw new NotSupportedException();
    protected override DataFlowAnalysis AnalyzeDataFlowCore(SyntaxNode statementOrExpression) => throw new NotSupportedException();
    protected override Optional<object?> GetConstantValueCore(SyntaxNode node, CancellationToken cancellationToken = default(CancellationToken)) => throw new NotSupportedException();
    protected override ImmutableArray<ISymbol> GetMemberGroupCore(SyntaxNode node, CancellationToken cancellationToken = default(CancellationToken)) => throw new NotSupportedException();
    protected override ISymbol? GetEnclosingSymbolCore(int position, CancellationToken cancellationToken = default(CancellationToken)) => throw new NotSupportedException();
    private protected override ImmutableArray<IImportScope> GetImportScopesCore(int position, CancellationToken cancellationToken) => throw new NotSupportedException();
    protected override bool IsAccessibleCore(int position, ISymbol symbol) => throw new NotSupportedException();
    protected override bool IsEventUsableAsFieldCore(int position, IEventSymbol eventSymbol) => throw new NotSupportedException();
    protected override PreprocessingSymbolInfo GetPreprocessingSymbolInfoCore(SyntaxNode nameSyntax) => throw new NotSupportedException();
    public override NullableContext GetNullableContext(int position) => throw new NotSupportedException();

    #endregion
}
