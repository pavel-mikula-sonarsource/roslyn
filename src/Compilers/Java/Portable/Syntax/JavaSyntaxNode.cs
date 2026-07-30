// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.CodeAnalysis;

namespace Sonar.CodeAnalysis.Java;

/// <summary>
/// Base of the red (public, parented, positioned) tree.
/// </summary>
/// <remarks>
/// Every tree-mutation member throws. They form the bulk of <see cref="SyntaxNode"/>'s abstract surface, but
/// nothing on the parse-then-analyze path touches them: the analyzer driver only ever reads.
/// </remarks>
public abstract partial class JavaSyntaxNode : SyntaxNode
{
    internal JavaSyntaxNode(GreenNode green, SyntaxNode? parent, int position)
        : base(green, parent, position)
    {
    }

    internal JavaSyntaxNode(GreenNode green, int position, SyntaxTree syntaxTree)
        : base(green, position, syntaxTree)
    {
    }

    public override string Language => LanguageConstants.Java;

    public SyntaxKind Kind() => (SyntaxKind)this.RawKind;

    internal new SyntaxTree SyntaxTree => ComputeSyntaxTree(this);

    protected override SyntaxTree SyntaxTreeCore => this.SyntaxTree;

    private static SyntaxTree ComputeSyntaxTree(JavaSyntaxNode node)
    {
        // Walk up to the nearest ancestor that knows its tree, then push the answer back down so the walk is
        // paid for once. The root is always created by JavaSyntaxTree with an explicit tree, so the loop
        // terminates without the CreateWithoutClone fallback C# needs for detached nodes.
        List<JavaSyntaxNode>? unknown = null;
        var current = node;
        SyntaxTree? tree;
        while ((tree = current._syntaxTree) is null)
        {
            (unknown ??= new List<JavaSyntaxNode>()).Add(current);
            current = (JavaSyntaxNode?)current.Parent
                ?? throw new InvalidOperationException("A JavaSyntaxNode must be rooted in a JavaSyntaxTree.");
        }

        if (unknown is not null)
        {
            foreach (var n in unknown)
            {
                Interlocked.CompareExchange(ref n._syntaxTree, tree, null);
            }
        }

        return tree;
    }

    public abstract TResult? Accept<TResult>(JavaSyntaxVisitor<TResult> visitor);

    public abstract void Accept(JavaSyntaxVisitor visitor);

    #region Not supported — tree mutation

    protected internal override SyntaxNode ReplaceCore<TNode>(
        IEnumerable<TNode>? nodes = null,
        Func<TNode, TNode, SyntaxNode>? computeReplacementNode = null,
        IEnumerable<SyntaxToken>? tokens = null,
        Func<SyntaxToken, SyntaxToken, SyntaxToken>? computeReplacementToken = null,
        IEnumerable<SyntaxTrivia>? trivia = null,
        Func<SyntaxTrivia, SyntaxTrivia, SyntaxTrivia>? computeReplacementTrivia = null) =>
        throw new NotSupportedException();

    protected internal override SyntaxNode ReplaceNodeInListCore(SyntaxNode originalNode, IEnumerable<SyntaxNode> replacementNodes) =>
        throw new NotSupportedException();

    protected internal override SyntaxNode InsertNodesInListCore(SyntaxNode nodeInList, IEnumerable<SyntaxNode> nodesToInsert, bool insertBefore) =>
        throw new NotSupportedException();

    protected internal override SyntaxNode ReplaceTokenInListCore(SyntaxToken originalToken, IEnumerable<SyntaxToken> newTokens) =>
        throw new NotSupportedException();

    protected internal override SyntaxNode InsertTokensInListCore(SyntaxToken originalToken, IEnumerable<SyntaxToken> newTokens, bool insertBefore) =>
        throw new NotSupportedException();

    protected internal override SyntaxNode ReplaceTriviaInListCore(SyntaxTrivia originalTrivia, IEnumerable<SyntaxTrivia> newTrivia) =>
        throw new NotSupportedException();

    protected internal override SyntaxNode InsertTriviaInListCore(SyntaxTrivia originalTrivia, IEnumerable<SyntaxTrivia> newTrivia, bool insertBefore) =>
        throw new NotSupportedException();

    protected internal override SyntaxNode? RemoveNodesCore(IEnumerable<SyntaxNode> nodes, SyntaxRemoveOptions options) =>
        throw new NotSupportedException();

    protected internal override SyntaxNode NormalizeWhitespaceCore(string indentation, string eol, bool elasticTrivia) =>
        throw new NotSupportedException();

    protected override bool IsEquivalentToCore(SyntaxNode node, bool topLevel = false) =>
        throw new NotSupportedException();

    #endregion
}
