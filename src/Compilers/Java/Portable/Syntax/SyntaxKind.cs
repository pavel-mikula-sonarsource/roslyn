// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

namespace Sonar.CodeAnalysis.Java;

/// <summary>
/// Every kind understood by this prototype. Hand-written; the source generator only consumes the
/// <c>&lt;Kind Name="..."/&gt;</c> values from Syntax.xml, it never emits this enum, and there is no cross-check
/// between the two. A typo in Syntax.xml surfaces as a compile error in the generated code.
/// </summary>
public enum SyntaxKind : ushort
{
    None = 0,

    /// <summary>
    /// Must be 1 to match <see cref="Microsoft.CodeAnalysis.GreenNode.ListKind"/>.
    /// </summary>
    List = 1,

    // Trivia
    WhitespaceTrivia = 100,
    EndOfLineTrivia = 101,

    // Tokens
    EndOfFileToken = 200,
    IdentifierToken = 201,
    ClassKeyword = 202,
    VoidKeyword = 203,
    OpenBraceToken = 204,
    CloseBraceToken = 205,
    OpenParenToken = 206,
    CloseParenToken = 207,
    SemicolonToken = 208,

    // Nodes
    CompilationUnit = 300,
    ClassDeclaration = 301,
    MethodDeclaration = 302,

    /// <summary>
    /// Must stay the highest value: <c>JavaExtensions.IsJavaKind</c> uses it as the upper bound of the range that
    /// tells our kinds apart from another language's.
    /// </summary>
    Block = 303,
}
