// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.IO;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Syntax.InternalSyntax;
using Roslyn.Utilities;

namespace Sonar.CodeAnalysis.Java.Syntax.InternalSyntax;

internal sealed class SyntaxTrivia : JavaSyntaxNode
{
    public readonly string Text;

    internal SyntaxTrivia(SyntaxKind kind, string text, DiagnosticInfo[]? diagnostics = null, SyntaxAnnotation[]? annotations = null)
        : base(kind, diagnostics, annotations, text.Length) =>
        this.Text = text;

    public override bool IsTrivia => true;

    internal static SyntaxTrivia Create(SyntaxKind kind, string text) => new(kind, text);

    public override string ToFullString() => this.Text;

    public override string ToString() => this.Text;

    internal override GreenNode? GetSlot(int index) => throw ExceptionUtilities.Unreachable();

    public override int Width => this.FullWidth;

    public override int GetLeadingTriviaWidth() => 0;

    public override int GetTrailingTriviaWidth() => 0;

    internal override GreenNode SetDiagnostics(DiagnosticInfo[]? diagnostics) =>
        new SyntaxTrivia(this.Kind, this.Text, diagnostics, GetAnnotations());

    internal override GreenNode SetAnnotations(SyntaxAnnotation[]? annotations) =>
        new SyntaxTrivia(this.Kind, this.Text, GetDiagnostics(), annotations);

    public override TResult Accept<TResult>(JavaSyntaxVisitor<TResult> visitor) => visitor.VisitTrivia(this);

    public override void Accept(JavaSyntaxVisitor visitor) => visitor.VisitTrivia(this);

    protected override void WriteTriviaTo(TextWriter writer) => writer.Write(Text);

    public static implicit operator Microsoft.CodeAnalysis.SyntaxTrivia(SyntaxTrivia trivia) =>
        new(token: default, trivia, position: 0, index: 0);

    public override bool IsEquivalentTo(GreenNode? other) =>
        base.IsEquivalentTo(other) && this.Text == ((SyntaxTrivia)other).Text;

    internal override SyntaxNode CreateRed(SyntaxNode? parent, int position) => throw ExceptionUtilities.Unreachable();
}
