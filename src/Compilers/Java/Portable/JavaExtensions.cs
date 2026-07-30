// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.CodeAnalysis;

namespace Sonar.CodeAnalysis.Java;

/// <summary>
/// The <c>Kind()</c> accessors for the core structs. <see cref="SyntaxToken"/> and <see cref="SyntaxTrivia"/> are
/// language-agnostic structs holding a <c>RawKind</c>, so every language projects them back to its own enum through
/// extension methods. The generated red factories call <c>Kind()</c> on tokens to validate their arguments, so this
/// has to live in the <c>Sonar.CodeAnalysis.Java</c> namespace where the generated code can see it.
/// </summary>
public static class JavaExtensions
{
    public static SyntaxKind Kind(this SyntaxToken token) =>
        IsJavaKind(token.RawKind) ? (SyntaxKind)token.RawKind : SyntaxKind.None;

    public static SyntaxKind Kind(this SyntaxTrivia trivia) =>
        IsJavaKind(trivia.RawKind) ? (SyntaxKind)trivia.RawKind : SyntaxKind.None;

    public static SyntaxKind Kind(this SyntaxNode node) =>
        IsJavaKind(node.RawKind) ? (SyntaxKind)node.RawKind : SyntaxKind.None;

    // A raw kind belongs to another language when its node is not ours. Every kind this grammar defines fits in
    // ushort and is non-negative, so the range check alone is enough to keep foreign tokens from aliasing onto ours.
    private static bool IsJavaKind(int rawKind) =>
        rawKind > (int)SyntaxKind.None && rawKind <= (int)SyntaxKind.MethodDeclaration;
}

/// <summary>
/// Lives in <c>Sonar.CodeAnalysis.Java</c> rather than <c>...Java.Syntax</c> on purpose: the generated
/// <c>Update</c> methods in the nested <c>Syntax</c> namespace find it by enclosing-namespace lookup, exactly as
/// the C# equivalent does from <c>Microsoft.CodeAnalysis.CSharp</c>.
/// </summary>
internal static class SyntaxNodeExtensions
{
    public static TNode WithAnnotations<TNode>(this TNode node, params SyntaxAnnotation[] annotations)
        where TNode : JavaSyntaxNode =>
        (TNode)node.Green.SetAnnotations(annotations).CreateRed();
}
