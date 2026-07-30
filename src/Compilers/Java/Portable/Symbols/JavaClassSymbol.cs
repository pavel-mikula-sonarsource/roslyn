// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Sonar.CodeAnalysis.Java.Syntax;

namespace Sonar.CodeAnalysis.Java;

internal sealed class JavaClassSymbol : JavaSymbol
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
}
