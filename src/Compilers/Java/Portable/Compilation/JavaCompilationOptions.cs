// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.PooledObjects;

namespace Sonar.CodeAnalysis.Java;

/// <summary>
/// There is nothing to configure here either, but <see cref="Compilation"/> requires an instance and the analyzer
/// driver reads a handful of members off it.
/// </summary>
// CS0659: CompilationOptions.GetHashCode is 'sealed override' and forwards to ComputeHashCode, which we do
// implement - so the compiler's advice to override GetHashCode here is both wrong and impossible to follow.
#pragma warning disable CS0659
public sealed class JavaCompilationOptions : CompilationOptions, IEquatable<JavaCompilationOptions>
#pragma warning restore CS0659
{
    public static JavaCompilationOptions Default { get; } = new(reportSuppressedDiagnostics: false);

    private JavaCompilationOptions(bool reportSuppressedDiagnostics)
        : base(
            outputKind: OutputKind.DynamicallyLinkedLibrary,
            reportSuppressedDiagnostics: reportSuppressedDiagnostics,
            moduleName: null,
            mainTypeName: null,
            scriptClassName: null,
            cryptoKeyContainer: null,
            cryptoKeyFile: null,
            cryptoPublicKey: ImmutableArray<byte>.Empty,
            delaySign: null,
            publicSign: false,
            optimizationLevel: OptimizationLevel.Debug,
            checkOverflow: false,
            platform: Platform.AnyCpu,
            generalDiagnosticOption: ReportDiagnostic.Default,
            warningLevel: 4,
            specificDiagnosticOptions: ImmutableDictionary<string, ReportDiagnostic>.Empty,
            concurrentBuild: true,
            deterministic: true,
            currentLocalTime: default,
            debugPlusMode: false,
            xmlReferenceResolver: null,
            sourceReferenceResolver: null,
            syntaxTreeOptionsProvider: null,
            metadataReferenceResolver: null,
            assemblyIdentityComparer: null,
            strongNameProvider: null,
            metadataImportOptions: MetadataImportOptions.Public,
            referencesSupersedeLowerVersions: false)
    {
    }

    public override string Language => LanguageConstants.Java;

    public override NullableContextOptions NullableContextOptions
    {
        get => NullableContextOptions.Disable;
        protected set => throw new NotSupportedException();
    }

    /// <remarks>
    /// Must be real: <c>AnalyzerDriver</c> runs every reported diagnostic through this.
    /// </remarks>
    internal override Diagnostic? FilterDiagnostic(Diagnostic diagnostic, CancellationToken cancellationToken) =>
        diagnostic;

    /// <remarks>
    /// Must genuinely clone: <c>CompilationWithAnalyzers</c> flips this on so suppressed diagnostics survive long
    /// enough to be attributed, and compares the result against the original.
    /// </remarks>
    protected override CompilationOptions CommonWithReportSuppressedDiagnostics(bool reportSuppressedDiagnostics) =>
        reportSuppressedDiagnostics == ReportSuppressedDiagnostics ? this : new JavaCompilationOptions(reportSuppressedDiagnostics);

    internal override ImmutableArray<string> GetImports() => ImmutableArray<string>.Empty;

    internal override void ValidateOptions(ArrayBuilder<Diagnostic> builder)
    {
    }

    public bool Equals(JavaCompilationOptions? other) =>
        other is not null && other.ReportSuppressedDiagnostics == ReportSuppressedDiagnostics;

    public override bool Equals(object? obj) => Equals(obj as JavaCompilationOptions);

    protected override int ComputeHashCode() => ReportSuppressedDiagnostics ? 1 : 0;

    #region Not supported — nothing else about these options is meaningful

    internal override DeterministicKeyBuilder CreateDeterministicKeyBuilder() => throw new NotSupportedException();

    protected override CompilationOptions CommonWithConcurrentBuild(bool concurrent) => throw new NotSupportedException();
    protected override CompilationOptions CommonWithDeterministic(bool deterministic) => throw new NotSupportedException();
    protected override CompilationOptions CommonWithOutputKind(OutputKind kind) => throw new NotSupportedException();
    protected override CompilationOptions CommonWithPlatform(Platform platform) => throw new NotSupportedException();
    protected override CompilationOptions CommonWithPublicSign(bool publicSign) => throw new NotSupportedException();
    protected override CompilationOptions CommonWithOptimizationLevel(OptimizationLevel value) => throw new NotSupportedException();
    protected override CompilationOptions CommonWithXmlReferenceResolver(XmlReferenceResolver? resolver) => throw new NotSupportedException();
    protected override CompilationOptions CommonWithSourceReferenceResolver(SourceReferenceResolver? resolver) => throw new NotSupportedException();
    protected override CompilationOptions CommonWithSyntaxTreeOptionsProvider(SyntaxTreeOptionsProvider? resolver) => throw new NotSupportedException();
    protected override CompilationOptions CommonWithMetadataReferenceResolver(MetadataReferenceResolver? resolver) => throw new NotSupportedException();
    protected override CompilationOptions CommonWithAssemblyIdentityComparer(AssemblyIdentityComparer? comparer) => throw new NotSupportedException();
    protected override CompilationOptions CommonWithStrongNameProvider(StrongNameProvider? provider) => throw new NotSupportedException();
    protected override CompilationOptions CommonWithGeneralDiagnosticOption(ReportDiagnostic generalDiagnosticOption) => throw new NotSupportedException();
    protected override CompilationOptions CommonWithSpecificDiagnosticOptions(ImmutableDictionary<string, ReportDiagnostic>? specificDiagnosticOptions) => throw new NotSupportedException();
    protected override CompilationOptions CommonWithSpecificDiagnosticOptions(IEnumerable<KeyValuePair<string, ReportDiagnostic>> specificDiagnosticOptions) => throw new NotSupportedException();
    protected override CompilationOptions CommonWithModuleName(string? moduleName) => throw new NotSupportedException();
    protected override CompilationOptions CommonWithMainTypeName(string? mainTypeName) => throw new NotSupportedException();
    protected override CompilationOptions CommonWithScriptClassName(string scriptClassName) => throw new NotSupportedException();
    protected override CompilationOptions CommonWithCryptoKeyContainer(string? cryptoKeyContainer) => throw new NotSupportedException();
    protected override CompilationOptions CommonWithCryptoKeyFile(string? cryptoKeyFile) => throw new NotSupportedException();
    protected override CompilationOptions CommonWithCryptoPublicKey(ImmutableArray<byte> cryptoPublicKey) => throw new NotSupportedException();
    protected override CompilationOptions CommonWithDelaySign(bool? delaySign) => throw new NotSupportedException();
    protected override CompilationOptions CommonWithCheckOverflow(bool checkOverflow) => throw new NotSupportedException();
    protected override CompilationOptions CommonWithMetadataImportOptions(MetadataImportOptions value) => throw new NotSupportedException();
    [Obsolete]
    protected override CompilationOptions CommonWithFeatures(ImmutableArray<string> features) => throw new NotSupportedException();

    #endregion
}
