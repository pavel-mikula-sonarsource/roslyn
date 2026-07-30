// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Sonar.CodeAnalysis.Java.Syntax;

namespace Sonar.CodeAnalysis.Java;

internal sealed class JavaMethodSymbol : JavaSymbol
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

    public override ImmutableArray<Location> Locations =>
        ImmutableArray.Create(Declaration.Identifier.GetLocation());

    public override ImmutableArray<SyntaxReference> DeclaringSyntaxReferences =>
        ImmutableArray.Create(Declaration.SyntaxTree.GetReference(Declaration));
}
