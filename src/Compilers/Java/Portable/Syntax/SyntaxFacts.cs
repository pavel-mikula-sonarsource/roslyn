// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

namespace Sonar.CodeAnalysis.Java;

public static class SyntaxFacts
{
    /// <summary>
    /// The canonical text of a fixed-text kind, or <see langword="null"/> for kinds whose text is variable
    /// (identifiers, trivia) or empty (end-of-file).
    /// </summary>
    public static string? GetText(SyntaxKind kind) =>
        kind switch
        {
            SyntaxKind.ClassKeyword => "class",
            SyntaxKind.VoidKeyword => "void",
            SyntaxKind.OpenBraceToken => "{",
            SyntaxKind.CloseBraceToken => "}",
            SyntaxKind.OpenParenToken => "(",
            SyntaxKind.CloseParenToken => ")",
            SyntaxKind.SemicolonToken => ";",
            SyntaxKind.EndOfFileToken => string.Empty,
            _ => null,
        };

    /// <summary>
    /// The keyword kind for <paramref name="text"/>, or <see cref="SyntaxKind.None"/> if it is not a keyword.
    /// </summary>
    public static SyntaxKind GetKeywordKind(string text) =>
        text switch
        {
            "class" => SyntaxKind.ClassKeyword,
            "void" => SyntaxKind.VoidKeyword,
            _ => SyntaxKind.None,
        };
}
