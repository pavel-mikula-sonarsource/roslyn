// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Immutable;
using System.Globalization;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Symbols;
using Microsoft.CodeAnalysis.Text;

namespace Sonar.CodeAnalysis.Java;

/// <summary>
/// One object implementing both the public <see cref="ISymbol"/> and the internal
/// <see cref="ISymbolInternal"/>. C# keeps these apart (internal symbols wrapped by public adapters) and VB folds
/// them together; folding is far less code, and <c>SymbolDeclaredCompilationEvent</c> only needs
/// <see cref="ISymbolInternal.GetISymbol"/> to close the loop, which becomes <c>this</c>.
/// </summary>
/// <remarks>
/// The five members whose signatures differ between the two interfaces (<c>ContainingSymbol</c>,
/// <c>ContainingAssembly</c>, <c>ContainingModule</c>, <c>ContainingType</c>, <c>ContainingNamespace</c>) plus
/// <c>Equals</c> are implemented explicitly for the internal side.
/// </remarks>
internal abstract class JavaSymbol : ISymbol, ISymbolInternal
{
    protected JavaSymbol(JavaCompilation compilation)
    {
        DeclaringCompilation = compilation;
    }

    public Compilation DeclaringCompilation { get; }

    public abstract SymbolKind Kind { get; }

    public abstract string Name { get; }

    public abstract ImmutableArray<Location> Locations { get; }

    public abstract ImmutableArray<SyntaxReference> DeclaringSyntaxReferences { get; }

    public string Language => LanguageConstants.Java;

    public string MetadataName => Name;

    public bool IsDefinition => true;

    public bool IsImplicitlyDeclared => false;

    public bool CanBeReferencedByName => true;

    public bool HasUnsupportedMetadata => false;

    public Accessibility DeclaredAccessibility => Accessibility.Public;

    public bool IsStatic => false;

    public bool IsVirtual => false;

    public bool IsOverride => false;

    public bool IsAbstract => false;

    public bool IsSealed => false;

    public bool IsExtern => false;

    /// <remarks>
    /// Required to be real, not a throw: <c>SuppressMessageAttributeState</c> reads the attributes of the
    /// reported symbol - and of the containing assembly - for every diagnostic the driver produces.
    /// </remarks>
    public ImmutableArray<AttributeData> GetAttributes() => ImmutableArray<AttributeData>.Empty;

    public Location GetFirstLocation() =>
        Locations is [var first, ..] ? first : throw new InvalidOperationException("Symbol has no locations.");

    public Location GetFirstLocationOrNone() => Locations is [var first, ..] ? first : Location.None;

    public bool IsDefinedInSourceTree(SyntaxTree tree, TextSpan? definedWithinSpan, CancellationToken cancellationToken = default) =>
        GetFirstLocationOrNone() is { SourceTree: { } sourceTree } location
        && sourceTree == tree
        && (definedWithinSpan is null || definedWithinSpan.Value.OverlapsWith(location.SourceSpan));

    public ISymbol GetISymbol() => this;

    public bool Equals(ISymbol? other) => ReferenceEquals(this, other);

    public bool Equals(ISymbol? other, SymbolEqualityComparer equalityComparer) => ReferenceEquals(this, other);

    public override bool Equals(object? obj) => ReferenceEquals(this, obj);

    public override int GetHashCode() => System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(this);

    public override string ToString() => Name;

    public string ToDisplayString(SymbolDisplayFormat? format = null) => Name;

    public string ToMinimalDisplayString(SemanticModel semanticModel, int position, SymbolDisplayFormat? format = null) => Name;

    bool ISymbolInternal.Equals(ISymbolInternal? other, TypeCompareKind compareKind) => ReferenceEquals(this, other);

    #region Not supported

    // Nothing in this prototype has a containing symbol other than the assembly, which JavaClassSymbol overrides.
    public virtual ISymbol ContainingSymbol => throw new NotSupportedException();

    public virtual IAssemblySymbol ContainingAssembly => throw new NotSupportedException();

    public IModuleSymbol ContainingModule => throw new NotSupportedException();

    public virtual INamedTypeSymbol ContainingType => throw new NotSupportedException();

    public INamespaceSymbol ContainingNamespace => throw new NotSupportedException();

    // Both concrete symbols are their own original definition; nothing here is ever constructed or reduced.
    public virtual ISymbol OriginalDefinition => throw new NotSupportedException();

    public int MetadataToken => throw new NotSupportedException();

    ISymbolInternal ISymbolInternal.ContainingSymbol => throw new NotSupportedException();

    IAssemblySymbolInternal ISymbolInternal.ContainingAssembly => throw new NotSupportedException();

    IModuleSymbolInternal ISymbolInternal.ContainingModule => throw new NotSupportedException();

    INamedTypeSymbolInternal ISymbolInternal.ContainingType => throw new NotSupportedException();

    INamespaceSymbolInternal ISymbolInternal.ContainingNamespace => throw new NotSupportedException();

    Microsoft.Cci.TypeMemberVisibility ISymbolInternal.MetadataVisibility => throw new NotSupportedException();

    Microsoft.Cci.IReference ISymbolInternal.GetCciAdapter() => throw new NotSupportedException();

    public void Accept(SymbolVisitor visitor) => throw new NotSupportedException();

    public TResult? Accept<TResult>(SymbolVisitor<TResult> visitor) => throw new NotSupportedException();

    public TResult Accept<TArgument, TResult>(SymbolVisitor<TArgument, TResult> visitor, TArgument argument) => throw new NotSupportedException();

    public string? GetDocumentationCommentId() => throw new NotSupportedException();

    public string? GetDocumentationCommentXml(CultureInfo? preferredCulture = null, bool expandIncludes = false, CancellationToken cancellationToken = default) =>
        throw new NotSupportedException();

    public ImmutableArray<SymbolDisplayPart> ToDisplayParts(SymbolDisplayFormat? format = null) => throw new NotSupportedException();

    public ImmutableArray<SymbolDisplayPart> ToMinimalDisplayParts(SemanticModel semanticModel, int position, SymbolDisplayFormat? format = null) =>
        throw new NotSupportedException();

    #endregion
}
