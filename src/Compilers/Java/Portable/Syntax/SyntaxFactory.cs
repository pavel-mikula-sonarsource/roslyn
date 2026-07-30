// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using Sonar.CodeAnalysis.Java.Syntax;

namespace Sonar.CodeAnalysis.Java;

/// <summary>
/// Hand-written half of the public factory. The generator emits one method per node type; the token factories
/// below are what those methods call to fill in auto-creatable tokens.
/// </summary>
public static partial class SyntaxFactory
{
    /// <summary>
    /// Creates a fixed-text token (keyword or punctuation). Unlike C#, no elastic trivia is attached: this
    /// prototype has no formatter, so elastic markers would only ever be noise.
    /// </summary>
    public static SyntaxToken Token(SyntaxKind kind) =>
        new(Syntax.InternalSyntax.SyntaxToken.Create(kind));

    public static SyntaxToken Identifier(string text) =>
        new(Syntax.InternalSyntax.SyntaxToken.Identifier(text));

    public static JavaSyntaxTree ParseSyntaxTree(
        string text,
        JavaParseOptions? options = null,
        string path = "")
    {
        var sourceText = SourceText.From(text, Encoding.UTF8);
        var green = new Syntax.InternalSyntax.LanguageParser(text).ParseCompilationUnit();
        return new JavaSyntaxTree(sourceText, green, path, options ?? JavaParseOptions.Default);
    }

    public static CompilationUnitSyntax ParseCompilationUnit(string text) =>
        ParseSyntaxTree(text).GetRoot();
}
