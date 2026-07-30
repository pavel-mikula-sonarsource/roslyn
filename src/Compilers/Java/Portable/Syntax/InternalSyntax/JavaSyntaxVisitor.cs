// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

#nullable disable

namespace Sonar.CodeAnalysis.Java.Syntax.InternalSyntax;

/// <summary>
/// Hand-written half of the green visitor; the generator emits the <c>VisitXxx</c> half.
/// </summary>
internal abstract partial class JavaSyntaxVisitor<TResult>
{
    public virtual TResult Visit(JavaSyntaxNode node) =>
        node == null ? default : node.Accept(this);

    public virtual TResult VisitToken(SyntaxToken token) => this.DefaultVisit(token);

    public virtual TResult VisitTrivia(SyntaxTrivia trivia) => this.DefaultVisit(trivia);

    protected virtual TResult DefaultVisit(JavaSyntaxNode node) => default;
}

internal abstract partial class JavaSyntaxVisitor
{
    public virtual void Visit(JavaSyntaxNode node)
    {
        node?.Accept(this);
    }

    public virtual void VisitToken(SyntaxToken token) => this.DefaultVisit(token);

    public virtual void VisitTrivia(SyntaxTrivia trivia) => this.DefaultVisit(trivia);

    public virtual void DefaultVisit(JavaSyntaxNode node)
    {
    }
}
