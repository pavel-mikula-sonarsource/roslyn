// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Syntax.InternalSyntax;

namespace Sonar.CodeAnalysis.Java.Syntax.InternalSyntax;

/// <summary>
/// Called from the generated contextual green factories. Compare with
/// Microsoft.CodeAnalysis.CSharp.Syntax.InternalSyntax.CSharpSyntaxNodeCache: the C# version folds the
/// in-async / in-query / in-field-keyword bits of the factory context into the node flags, which is what makes
/// the cache context-sensitive. We have no such contexts, so the default flags are always right.
/// </summary>
internal static class JavaSyntaxNodeCache
{
    internal static GreenNode? TryGetNode(int kind, GreenNode? child1, SyntaxFactoryContext context, out int hash) =>
        SyntaxNodeCache.TryGetNode(kind, child1, GetNodeFlags(context), out hash);

    internal static GreenNode? TryGetNode(int kind, GreenNode? child1, GreenNode? child2, SyntaxFactoryContext context, out int hash) =>
        SyntaxNodeCache.TryGetNode(kind, child1, child2, GetNodeFlags(context), out hash);

    internal static GreenNode? TryGetNode(int kind, GreenNode? child1, GreenNode? child2, GreenNode? child3, SyntaxFactoryContext context, out int hash) =>
        SyntaxNodeCache.TryGetNode(kind, child1, child2, child3, GetNodeFlags(context), out hash);

    private static GreenNode.NodeFlags GetNodeFlags(SyntaxFactoryContext context) =>
        SyntaxNodeCache.GetDefaultNodeFlags();
}
