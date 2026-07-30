// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace Sonar.CodeAnalysis.Java;

/// <summary>
/// Holds the node outright. C# stores a span and re-finds the node so trees can be garbage-collected; nothing here
/// is long-lived enough for that to matter.
/// </summary>
internal sealed class JavaSyntaxReference : SyntaxReference
{
    private readonly SyntaxNode _node;

    internal JavaSyntaxReference(SyntaxTree tree, SyntaxNode node)
    {
        SyntaxTree = tree;
        _node = node;
    }

    public override SyntaxTree SyntaxTree { get; }

    public override TextSpan Span => _node.Span;

    public override SyntaxNode GetSyntax(CancellationToken cancellationToken = default) => _node;
}
