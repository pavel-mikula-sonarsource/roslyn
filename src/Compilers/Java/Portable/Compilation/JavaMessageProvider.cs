// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Globalization;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace Sonar.CodeAnalysis.Java;

/// <summary>
/// <see cref="CommonMessageProvider"/> has 99 abstract members and no virtual ones, all of them about compiler
/// errors this prototype never produces: the parser throws instead of reporting, and there is no binding, emit or
/// command line. Only the four members below are ever reached, and only because <c>GetIdForErrorCode</c> is
/// non-virtual and builds its ids out of <see cref="CodePrefix"/>. Everything else throws, which is deliberate -
/// a throw names the member that would have to become real if this ever grew up.
/// </summary>
internal sealed class JavaMessageProvider : CommonMessageProvider
{
    public static readonly JavaMessageProvider Instance = new();

    private JavaMessageProvider()
    {
    }

    public override string CodePrefix => "JAVA";

    public override DiagnosticSeverity GetSeverity(int code) => DiagnosticSeverity.Error;

    public override LocalizableString GetMessageFormat(int code) => string.Empty;

    public override string LoadMessage(int code, CultureInfo? language) => throw new NotSupportedException();
    public override LocalizableString GetTitle(int code) => throw new NotSupportedException();
    public override LocalizableString GetDescription(int code) => throw new NotSupportedException();
    public override string GetHelpLink(int code) => throw new NotSupportedException();
    public override string GetCategory(int code) => throw new NotSupportedException();
    public override int GetWarningLevel(int code) => throw new NotSupportedException();
    public override Type ErrorCodeType => throw new NotSupportedException();
    public override Diagnostic CreateDiagnostic(DiagnosticInfo info) => throw new NotSupportedException();
    public override Diagnostic CreateDiagnostic(int code, Location location, params object[] args) => throw new NotSupportedException();
    public override string GetMessagePrefix(string id, DiagnosticSeverity severity, bool isWarningAsError, CultureInfo? culture) => throw new NotSupportedException();
    public override string GetErrorDisplayString(ISymbol symbol) => throw new NotSupportedException();
    public override bool GetIsEnabledByDefault(int code) => throw new NotSupportedException();
    public override ReportDiagnostic GetDiagnosticReport(DiagnosticInfo diagnosticInfo, CompilationOptions options) => throw new NotSupportedException();
    internal override bool ShouldAssertExpectedMessageArgumentsLength(int errorCode) => throw new NotSupportedException();
    public override int ERR_FailedToCreateTempFile => throw new NotSupportedException();
    public override int ERR_MultipleAnalyzerConfigsInSameDir => throw new NotSupportedException();
    public override int ERR_ExpectedSingleScript => throw new NotSupportedException();
    public override int ERR_OpenResponseFile => throw new NotSupportedException();
    public override int ERR_InvalidPathMap => throw new NotSupportedException();
    public override int FTL_InvalidInputFileName => throw new NotSupportedException();
    public override int ERR_FileNotFound => throw new NotSupportedException();
    public override int ERR_NoSourceFile => throw new NotSupportedException();
    public override int ERR_CantOpenFileWrite => throw new NotSupportedException();
    public override int ERR_OutputWriteFailed => throw new NotSupportedException();
    public override int WRN_NoConfigNotOnCommandLine => throw new NotSupportedException();
    public override int ERR_BinaryFile => throw new NotSupportedException();
    public override int WRN_UnableToLoadAnalyzer => throw new NotSupportedException();
    public override int INF_UnableToLoadSomeTypesInAnalyzer => throw new NotSupportedException();
    public override int WRN_AnalyzerCannotBeCreated => throw new NotSupportedException();
    public override int WRN_NoAnalyzerInAssembly => throw new NotSupportedException();
    public override int WRN_AnalyzerReferencesFramework => throw new NotSupportedException();
    public override int WRN_AnalyzerReferencesNewerCompiler => throw new NotSupportedException();
    public override int WRN_DuplicateAnalyzerReference => throw new NotSupportedException();
    public override int ERR_CantReadRulesetFile => throw new NotSupportedException();
    public override int ERR_CompileCancelled => throw new NotSupportedException();
    public override int ERR_BadSourceCodeKind => throw new NotSupportedException();
    public override int ERR_BadDocumentationMode => throw new NotSupportedException();
    public override int ERR_BadCompilationOptionValue => throw new NotSupportedException();
    public override int ERR_MutuallyExclusiveOptions => throw new NotSupportedException();
    public override int ERR_InvalidDebugInformationFormat => throw new NotSupportedException();
    public override int ERR_InvalidFileAlignment => throw new NotSupportedException();
    public override int ERR_InvalidSubsystemVersion => throw new NotSupportedException();
    public override int ERR_InvalidOutputName => throw new NotSupportedException();
    public override int ERR_InvalidInstrumentationKind => throw new NotSupportedException();
    public override int ERR_InvalidHashAlgorithmName => throw new NotSupportedException();
    public override int ERR_MetadataFileNotAssembly => throw new NotSupportedException();
    public override int ERR_MetadataFileNotModule => throw new NotSupportedException();
    public override int ERR_InvalidAssemblyMetadata => throw new NotSupportedException();
    public override int ERR_InvalidModuleMetadata => throw new NotSupportedException();
    public override int ERR_ErrorOpeningAssemblyFile => throw new NotSupportedException();
    public override int ERR_ErrorOpeningModuleFile => throw new NotSupportedException();
    public override int ERR_MetadataFileNotFound => throw new NotSupportedException();
    public override int ERR_MetadataReferencesNotSupported => throw new NotSupportedException();
    public override int ERR_LinkedNetmoduleMetadataMustProvideFullPEImage => throw new NotSupportedException();
    public override void ReportDuplicateMetadataReferenceStrong(DiagnosticBag diagnostics, Location location, MetadataReference reference, AssemblyIdentity identity, MetadataReference equivalentReference, AssemblyIdentity equivalentIdentity) => throw new NotSupportedException();
    public override void ReportDuplicateMetadataReferenceWeak(DiagnosticBag diagnostics, Location location, MetadataReference reference, AssemblyIdentity identity, MetadataReference equivalentReference, AssemblyIdentity equivalentIdentity) => throw new NotSupportedException();
    public override int ERR_PublicKeyFileFailure => throw new NotSupportedException();
    public override int ERR_PublicKeyContainerFailure => throw new NotSupportedException();
    public override int ERR_OptionMustBeAbsolutePath => throw new NotSupportedException();
    public override int ERR_CantReadResource => throw new NotSupportedException();
    public override int ERR_CantOpenWin32Resource => throw new NotSupportedException();
    public override int ERR_CantOpenWin32Manifest => throw new NotSupportedException();
    public override int ERR_CantOpenWin32Icon => throw new NotSupportedException();
    public override int ERR_BadWin32Resource => throw new NotSupportedException();
    public override int ERR_ErrorBuildingWin32Resource => throw new NotSupportedException();
    public override int ERR_ResourceNotUnique => throw new NotSupportedException();
    public override int ERR_ResourceFileNameNotUnique => throw new NotSupportedException();
    public override int ERR_ResourceInModule => throw new NotSupportedException();
    public override int ERR_PermissionSetAttributeFileReadError => throw new NotSupportedException();
    public override int ERR_MethodImplAttributeAsyncCannotBeUsed => throw new NotSupportedException();
    public override int ERR_EncodinglessSyntaxTree => throw new NotSupportedException();
    public override int WRN_PdbUsingNameTooLong => throw new NotSupportedException();
    public override int WRN_PdbLocalNameTooLong => throw new NotSupportedException();
    public override int ERR_PdbWritingFailed => throw new NotSupportedException();
    public override int ERR_MetadataNameTooLong => throw new NotSupportedException();
    public override int ERR_EncReferenceToAddedMember => throw new NotSupportedException();
    public override int ERR_TooManyUserStrings => throw new NotSupportedException();
    public override int ERR_TooManyUserStrings_RestartRequired => throw new NotSupportedException();
    public override int ERR_PeWritingFailure => throw new NotSupportedException();
    public override int ERR_ModuleEmitFailure => throw new NotSupportedException();
    public override int ERR_EncUpdateFailedMissingSymbol => throw new NotSupportedException();
    public override int ERR_InvalidDebugInfo => throw new NotSupportedException();
    public override int ERR_FunctionPointerTypesInAttributeNotSupported => throw new NotSupportedException();
    public override int ERR_DataSectionStringLiteralHashCollision => throw new NotSupportedException();
    public override int ERR_EncUpdateRequiresEmittingExplicitInterfaceImplementationNotSupportedByTheRuntime => throw new NotSupportedException();
    public override int WRN_GeneratorFailedDuringInitialization => throw new NotSupportedException();
    public override int WRN_GeneratorFailedDuringGeneration => throw new NotSupportedException();
    protected override void ReportInvalidAttributeArgument(DiagnosticBag diagnostics, SyntaxNode attributeSyntax, int parameterIndex, AttributeData attribute) => throw new NotSupportedException();
    protected override void ReportInvalidNamedArgument(DiagnosticBag diagnostics, SyntaxNode attributeSyntax, int namedArgumentIndex, ITypeSymbol attributeClass, string parameterName) => throw new NotSupportedException();
    protected override void ReportParameterNotValidForType(DiagnosticBag diagnostics, SyntaxNode attributeSyntax, int namedArgumentIndex) => throw new NotSupportedException();
    protected override void ReportMarshalUnmanagedTypeNotValidForFields(DiagnosticBag diagnostics, SyntaxNode attributeSyntax, int parameterIndex, string unmanagedTypeName, AttributeData attribute) => throw new NotSupportedException();
    protected override void ReportMarshalUnmanagedTypeOnlyValidForFields(DiagnosticBag diagnostics, SyntaxNode attributeSyntax, int parameterIndex, string unmanagedTypeName, AttributeData attribute) => throw new NotSupportedException();
    protected override void ReportAttributeParameterRequired(DiagnosticBag diagnostics, SyntaxNode attributeSyntax, string parameterName) => throw new NotSupportedException();
    protected override void ReportAttributeParameterRequired(DiagnosticBag diagnostics, SyntaxNode attributeSyntax, string parameterName1, string parameterName2) => throw new NotSupportedException();
    public override int ERR_BadAssemblyName => throw new NotSupportedException();
    public override int? WRN_ByValArraySizeConstRequired => throw new NotSupportedException();
}
