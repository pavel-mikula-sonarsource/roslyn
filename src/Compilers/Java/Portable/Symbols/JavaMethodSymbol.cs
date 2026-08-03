// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Immutable;
using System.Reflection;
using System.Reflection.Metadata;
using Microsoft.CodeAnalysis;
using Sonar.CodeAnalysis.Java.Syntax;

namespace Sonar.CodeAnalysis.Java;

/// <summary>
/// A parameterless <c>void</c> method with an empty body, exposed as a real <see cref="IMethodSymbol"/>.
/// </summary>
/// <remarks>
/// <see cref="IMethodSymbol.ReturnType"/> is the one member that cannot be answered: it is a non-nullable
/// <see cref="ITypeSymbol"/> and this prototype has no type symbol for <c>void</c>. <see cref="ReturnsVoid"/>
/// carries that information instead.
/// </remarks>
internal sealed class JavaMethodSymbol : JavaSymbol, IMethodSymbol
{
    private readonly JavaClassSymbol _containingClass;

    public JavaMethodSymbol(JavaCompilation compilation, JavaClassSymbol containingClass, MethodDeclarationSyntax declaration)
        : base(compilation)
    {
        _containingClass = containingClass;
        Declaration = declaration;
    }

    public MethodDeclarationSyntax Declaration { get; }

    public override SymbolKind Kind => SymbolKind.Method;

    public override string Name => Declaration.Identifier.ValueText;

    public override ISymbol ContainingSymbol => _containingClass;

    public override INamedTypeSymbol ContainingType => _containingClass;

    public override ISymbol OriginalDefinition => this;

    public override ImmutableArray<Location> Locations =>
        ImmutableArray.Create(Declaration.Identifier.GetLocation());

    public override ImmutableArray<SyntaxReference> DeclaringSyntaxReferences =>
        ImmutableArray.Create(Declaration.SyntaxTree.GetReference(Declaration));

    #region IMethodSymbol

    public MethodKind MethodKind => MethodKind.Ordinary;

    public int Arity => 0;

    public bool ReturnsVoid => true;

    public bool IsGenericMethod => false;

    public bool IsExtensionMethod => false;

    public bool IsAsync => false;

    public bool IsVararg => false;

    public bool IsCheckedBuiltin => false;

    public bool HidesBaseMethodsByName => false;

    public bool ReturnsByRef => false;

    public bool ReturnsByRefReadonly => false;

    public bool IsReadOnly => false;

    public bool IsInitOnly => false;

    public bool IsPartialDefinition => false;

    public bool IsConditional => false;

    public bool IsIterator => false;

    public RefKind RefKind => RefKind.None;

    public SignatureCallingConvention CallingConvention => SignatureCallingConvention.Default;

    public MethodImplAttributes MethodImplementationFlags => default;

    public NullableAnnotation ReturnNullableAnnotation => NullableAnnotation.None;

    public NullableAnnotation ReceiverNullableAnnotation => NullableAnnotation.None;

    public ITypeSymbol? ReceiverType => _containingClass;

    public IMethodSymbol ConstructedFrom => this;

    public ImmutableArray<IParameterSymbol> Parameters => ImmutableArray<IParameterSymbol>.Empty;

    public ImmutableArray<ITypeParameterSymbol> TypeParameters => ImmutableArray<ITypeParameterSymbol>.Empty;

    public ImmutableArray<ITypeSymbol> TypeArguments => ImmutableArray<ITypeSymbol>.Empty;

    public ImmutableArray<NullableAnnotation> TypeArgumentNullableAnnotations => ImmutableArray<NullableAnnotation>.Empty;

    public ImmutableArray<IMethodSymbol> ExplicitInterfaceImplementations => ImmutableArray<IMethodSymbol>.Empty;

    public ImmutableArray<CustomModifier> ReturnTypeCustomModifiers => ImmutableArray<CustomModifier>.Empty;

    public ImmutableArray<CustomModifier> RefCustomModifiers => ImmutableArray<CustomModifier>.Empty;

    public ImmutableArray<INamedTypeSymbol> UnmanagedCallingConventionTypes => ImmutableArray<INamedTypeSymbol>.Empty;

    public ImmutableArray<AttributeData> GetReturnTypeAttributes() => ImmutableArray<AttributeData>.Empty;

    public IMethodSymbol? OverriddenMethod => null;

    public IMethodSymbol? ReducedFrom => null;

    public IMethodSymbol? PartialDefinitionPart => null;

    public IMethodSymbol? PartialImplementationPart => null;

    public IMethodSymbol? AssociatedExtensionImplementation => null;

    public INamedTypeSymbol? AssociatedAnonymousDelegate => null;

    public ISymbol? AssociatedSymbol => null;

    public DllImportData? GetDllImportData() => null;

    IMethodSymbol IMethodSymbol.OriginalDefinition => this;

    #endregion

    #region Not supported

    /// <remarks>There is no type symbol for <c>void</c>; see <see cref="ReturnsVoid"/>.</remarks>
    public ITypeSymbol ReturnType => throw new NotSupportedException();

    public ITypeSymbol? GetTypeInferredDuringReduction(ITypeParameterSymbol reducedFromTypeParameter) => throw new NotSupportedException();

    public IMethodSymbol? ReduceExtensionMethod(ITypeSymbol receiverType) => throw new NotSupportedException();

    public IMethodSymbol? ReduceExtensionMember(ITypeSymbol receiverType) => throw new NotSupportedException();

    public IMethodSymbol Construct(params ITypeSymbol[] typeArguments) => throw new NotSupportedException();

    public IMethodSymbol Construct(ImmutableArray<ITypeSymbol> typeArguments, ImmutableArray<NullableAnnotation> typeArgumentNullableAnnotations) => throw new NotSupportedException();

    #endregion
}
