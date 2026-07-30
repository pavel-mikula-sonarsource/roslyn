// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.CodeAnalysis;

namespace Sonar.CodeAnalysis.Java;

/// <summary>
/// Hand-written half of the red visitor; the generator emits the <c>VisitXxx</c> half.
/// </summary>
public abstract partial class JavaSyntaxVisitor<TResult>
{
    public virtual TResult? Visit(SyntaxNode? node) =>
        node is null ? default : ((JavaSyntaxNode)node).Accept(this);

    public virtual TResult? DefaultVisit(SyntaxNode node) => default;
}

public abstract partial class JavaSyntaxVisitor
{
    public virtual void Visit(SyntaxNode? node)
    {
        if (node is not null)
        {
            ((JavaSyntaxNode)node).Accept(this);
        }
    }

    public virtual void DefaultVisit(SyntaxNode node)
    {
    }
}
