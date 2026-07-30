// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using Microsoft.CodeAnalysis;
using Sonar.CodeAnalysis.Java.Syntax;

namespace Sonar.CodeAnalysis.Java;

/// <summary>
/// A class declaration, exposed as a real <see cref="INamedTypeSymbol"/>.
/// </summary>
/// <remarks>
/// <see cref="INamedTypeSymbol"/> inherits from <see cref="ITypeSymbol"/> and
/// <see cref="INamespaceOrTypeSymbol"/>, which is ~70 members on top of <see cref="ISymbol"/>. The ones that can
/// be answered honestly for a Java class with no generics, no bases and no nesting are answered; the rest throw.
/// </remarks>
internal sealed class JavaClassSymbol : JavaSymbol, INamedTypeSymbol
{
    public JavaClassSymbol(JavaCompilation compilation, ClassDeclarationSyntax declaration)
        : base(compilation)
    {
        Declaration = declaration;
        Methods = declaration.Members.Select(x => new JavaMethodSymbol(compilation, this, x)).ToImmutableArray();
    }

    public ClassDeclarationSyntax Declaration { get; }

    public ImmutableArray<JavaMethodSymbol> Methods { get; }

    public override SymbolKind Kind => SymbolKind.NamedType;

    public override string Name => Declaration.Identifier.ValueText;

    public override ImmutableArray<Location> Locations =>
        ImmutableArray.Create(Declaration.Identifier.GetLocation());

    public override ImmutableArray<SyntaxReference> DeclaringSyntaxReferences =>
        ImmutableArray.Create(Declaration.SyntaxTree.GetReference(Declaration));

    public override ISymbol OriginalDefinition => this;

    #region INamespaceOrTypeSymbol

    public bool IsNamespace => false;

    public bool IsType => true;

    public ImmutableArray<ISymbol> GetMembers() => ImmutableArray<ISymbol>.CastUp(Methods);

    public ImmutableArray<ISymbol> GetMembers(string name) =>
        Methods.Where(x => x.Name == name).ToImmutableArray<ISymbol>();

    public ImmutableArray<INamedTypeSymbol> GetTypeMembers() => ImmutableArray<INamedTypeSymbol>.Empty;

    public ImmutableArray<INamedTypeSymbol> GetTypeMembers(string name) => ImmutableArray<INamedTypeSymbol>.Empty;

    public ImmutableArray<INamedTypeSymbol> GetTypeMembers(string name, int arity) => ImmutableArray<INamedTypeSymbol>.Empty;

    #endregion

    #region ITypeSymbol

    public TypeKind TypeKind => TypeKind.Class;

    public SpecialType SpecialType => SpecialType.None;

    public INamedTypeSymbol? BaseType => null;

    public ImmutableArray<INamedTypeSymbol> Interfaces => ImmutableArray<INamedTypeSymbol>.Empty;

    public ImmutableArray<INamedTypeSymbol> AllInterfaces => ImmutableArray<INamedTypeSymbol>.Empty;

    public bool IsReferenceType => true;

    public bool IsValueType => false;

    public bool IsAnonymousType => false;

    public bool IsTupleType => false;

    public bool IsNativeIntegerType => false;

    public bool IsRefLikeType => false;

    public bool IsUnmanagedType => false;

    public bool IsReadOnly => false;

    public bool IsRecord => false;

    public bool IsUnion => false;

    public bool IsClosed => false;

    /// <remarks>Satisfies the re-declaration on <see cref="INamedTypeSymbol"/> as well.</remarks>
    public bool IsExtension => false;

    public IParameterSymbol? ExtensionParameter => null;

    public NullableAnnotation NullableAnnotation => NullableAnnotation.None;

    public ISymbol? FindImplementationForInterfaceMember(ISymbol interfaceMember) => null;

    public ITypeSymbol WithNullableAnnotation(NullableAnnotation nullableAnnotation) => this;

    public string ToDisplayString(NullableFlowState topLevelNullability, SymbolDisplayFormat? format = null) => Name;

    public string ToMinimalDisplayString(SemanticModel semanticModel, NullableFlowState topLevelNullability, int position, SymbolDisplayFormat? format = null) => Name;

    ITypeSymbol ITypeSymbol.OriginalDefinition => this;

    #endregion

    #region INamedTypeSymbol

    public int Arity => 0;

    public bool IsGenericType => false;

    public bool IsUnboundGenericType => false;

    public bool IsScriptClass => false;

    public bool IsImplicitClass => false;

    public bool IsComImport => false;

    public bool IsFileLocal => false;

    public bool IsSerializable => false;

    public bool MightContainExtensionMethods => false;

    public IEnumerable<string> MemberNames => Methods.Select(x => x.Name);

    public ImmutableArray<ITypeParameterSymbol> TypeParameters => ImmutableArray<ITypeParameterSymbol>.Empty;

    public ImmutableArray<ITypeSymbol> TypeArguments => ImmutableArray<ITypeSymbol>.Empty;

    public ImmutableArray<NullableAnnotation> TypeArgumentNullableAnnotations => ImmutableArray<NullableAnnotation>.Empty;

    public ImmutableArray<IMethodSymbol> InstanceConstructors => ImmutableArray<IMethodSymbol>.Empty;

    public ImmutableArray<IMethodSymbol> StaticConstructors => ImmutableArray<IMethodSymbol>.Empty;

    public ImmutableArray<IMethodSymbol> Constructors => ImmutableArray<IMethodSymbol>.Empty;

    public ImmutableArray<IFieldSymbol> TupleElements => ImmutableArray<IFieldSymbol>.Empty;

    public IMethodSymbol? DelegateInvokeMethod => null;

    public INamedTypeSymbol? EnumUnderlyingType => null;

    public INamedTypeSymbol? TupleUnderlyingType => null;

    public INamedTypeSymbol? NativeIntegerUnderlyingType => null;

    public ISymbol? AssociatedSymbol => null;

    public string? ExtensionGroupingName => null;

    public string? ExtensionMarkerName => null;

    public INamedTypeSymbol ConstructedFrom => this;

    INamedTypeSymbol INamedTypeSymbol.OriginalDefinition => this;

    #endregion

    #region Not supported

    public ClosedDerivedTypeInfo GetClosedDerivedTypeInfo(CancellationToken cancellationToken) => throw new NotSupportedException();

    public ImmutableArray<SymbolDisplayPart> ToDisplayParts(NullableFlowState topLevelNullability, SymbolDisplayFormat? format = null) => throw new NotSupportedException();

    public ImmutableArray<SymbolDisplayPart> ToMinimalDisplayParts(SemanticModel semanticModel, NullableFlowState topLevelNullability, int position, SymbolDisplayFormat? format = null) => throw new NotSupportedException();

    public ImmutableArray<CustomModifier> GetTypeArgumentCustomModifiers(int ordinal) => throw new NotSupportedException();

    public INamedTypeSymbol Construct(params ITypeSymbol[] typeArguments) => throw new NotSupportedException();

    public INamedTypeSymbol Construct(ImmutableArray<ITypeSymbol> typeArguments, ImmutableArray<NullableAnnotation> typeArgumentNullableAnnotations) => throw new NotSupportedException();

    public INamedTypeSymbol ConstructUnboundGenericType() => throw new NotSupportedException();

    #endregion
}
