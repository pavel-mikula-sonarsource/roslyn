// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Linq;
using Sonar.CodeAnalysis.Java.Syntax;
using Xunit;

namespace Sonar.CodeAnalysis.Java.UnitTests;

public class ParsingTests
{
    [Fact]
    public void ParseClassWithTwoVoidMethods()
    {
        const string source = "class Foo {\n  void a();\n  void b();\n}\n";

        var root = SyntaxFactory.ParseCompilationUnit(source);

        Assert.Equal(SyntaxKind.CompilationUnit, root.Kind());
        var @class = Assert.Single(root.Members);
        Assert.Equal(SyntaxKind.ClassDeclaration, @class.Kind());
        Assert.Equal("Foo", @class.Identifier.ValueText);
        Assert.Equal(new[] { "a", "b" }, @class.Members.Select(x => x.Identifier.ValueText));
        Assert.All(@class.Members, x => Assert.Equal(SyntaxKind.MethodDeclaration, x.Kind()));
        Assert.All(@class.Members, x => Assert.Equal(SyntaxKind.VoidKeyword, x.ReturnType.Kind()));
        // The strongest single assertion available: every character, including trivia, survived the round-trip.
        Assert.Equal(source, root.ToFullString());
    }

    [Fact]
    public void ParseEmptyClass()
    {
        var root = SyntaxFactory.ParseCompilationUnit("class Empty {}");

        var @class = Assert.Single(root.Members);
        Assert.Equal("Empty", @class.Identifier.ValueText);
        Assert.Empty(@class.Members);
    }

    [Theory]
    [InlineData("interface Foo {}")]      // unsupported keyword lands as an identifier where 'class' is expected
    [InlineData("class Foo { int a(); }")]
    [InlineData("class Foo { void a() {} }")]
    [InlineData("class Foo { void a(int x); }")]
    [InlineData("class Foo #")]
    public void OffGrammarSourceThrows(string source) =>
        Assert.ThrowsAny<System.NotSupportedException>(() => SyntaxFactory.ParseCompilationUnit(source));
}
