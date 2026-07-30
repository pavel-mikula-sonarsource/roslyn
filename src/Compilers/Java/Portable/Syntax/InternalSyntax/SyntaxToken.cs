// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.IO;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Syntax.InternalSyntax;
using Roslyn.Utilities;

namespace Sonar.CodeAnalysis.Java.Syntax.InternalSyntax;

/// <summary>
/// The green token. The C# implementation splits this across nine subclasses (with/without trivia, with/without
/// a value, identifier, missing, ...) purely to shave allocations off the hot path; a prototype gains nothing
/// from that, so this is one sealed class carrying every field.
/// </summary>
internal sealed class SyntaxToken : JavaSyntaxNode
{
    private readonly string _text;
    private readonly string _valueText;
    private readonly GreenNode? _leading;
    private readonly GreenNode? _trailing;

    internal SyntaxToken(
        SyntaxKind kind,
        string text,
        string valueText,
        GreenNode? leading,
        GreenNode? trailing,
        DiagnosticInfo[]? diagnostics = null,
        SyntaxAnnotation[]? annotations = null)
        // The base takes the bare token width; AdjustFlagsAndWidth below adds the trivia on top of it, and also
        // inherits their ContainsDiagnostics/ContainsAnnotations flags. Passing the full width here would
        // double-count the trivia.
        : base(kind, diagnostics, annotations, text.Length)
    {
        _text = text;
        _valueText = valueText;
        _leading = leading;
        _trailing = trailing;
        if (leading is not null)
        {
            AdjustFlagsAndWidth(leading);
        }
        if (trailing is not null)
        {
            AdjustFlagsAndWidth(trailing);
        }
        SetFlags(NodeFlags.IsNotMissing);
    }

    /// <summary>
    /// A fixed-text token (keyword or punctuation), whose text comes from <see cref="SyntaxFacts.GetText"/>.
    /// </summary>
    internal static SyntaxToken Create(SyntaxKind kind, GreenNode? leading = null, GreenNode? trailing = null)
    {
        var text = SyntaxFacts.GetText(kind) ?? throw ExceptionUtilities.UnexpectedValue(kind);
        return new SyntaxToken(kind, text, text, leading, trailing);
    }

    internal static SyntaxToken Identifier(string text, GreenNode? leading = null, GreenNode? trailing = null) =>
        new(SyntaxKind.IdentifierToken, text, text, leading, trailing);

    public override bool IsToken => true;

    public string Text => _text;

    public string ValueText => _valueText;

    public override string GetValueText() => _valueText;

    public override object GetValue() => _text;

    public override string ToString() => _text;

    public override int Width => _text.Length;

    internal override GreenNode? GetSlot(int index) => throw ExceptionUtilities.Unreachable();

    public override GreenNode? GetLeadingTrivia() => _leading;

    public override GreenNode? GetTrailingTrivia() => _trailing;

    public override int GetLeadingTriviaWidth() => _leading?.FullWidth ?? 0;

    public override int GetTrailingTriviaWidth() => _trailing?.FullWidth ?? 0;

    public override GreenNode WithLeadingTrivia(GreenNode? trivia) =>
        new SyntaxToken(this.Kind, _text, _valueText, trivia, _trailing, GetDiagnostics(), GetAnnotations());

    public override GreenNode WithTrailingTrivia(GreenNode? trivia) =>
        new SyntaxToken(this.Kind, _text, _valueText, _leading, trivia, GetDiagnostics(), GetAnnotations());

    internal override GreenNode SetDiagnostics(DiagnosticInfo[]? diagnostics) =>
        new SyntaxToken(this.Kind, _text, _valueText, _leading, _trailing, diagnostics, GetAnnotations());

    internal override GreenNode SetAnnotations(SyntaxAnnotation[]? annotations) =>
        new SyntaxToken(this.Kind, _text, _valueText, _leading, _trailing, GetDiagnostics(), annotations);

    public override TResult Accept<TResult>(JavaSyntaxVisitor<TResult> visitor) => visitor.VisitToken(this);

    public override void Accept(JavaSyntaxVisitor visitor) => visitor.VisitToken(this);

    protected override void WriteTokenTo(TextWriter writer, bool leading, bool trailing)
    {
        if (leading)
        {
            _leading?.WriteTo(writer, leading: true, trailing: true);
        }
        writer.Write(_text);
        if (trailing)
        {
            _trailing?.WriteTo(writer, leading: true, trailing: true);
        }
    }

    public override bool IsEquivalentTo(GreenNode? other) =>
        base.IsEquivalentTo(other)
        && _text == ((SyntaxToken)other)._text
        && IsEquivalentTrivia(_leading, ((SyntaxToken)other)._leading)
        && IsEquivalentTrivia(_trailing, ((SyntaxToken)other)._trailing);

    private static bool IsEquivalentTrivia(GreenNode? left, GreenNode? right) =>
        ReferenceEquals(left, right) || (left is not null && right is not null && left.IsEquivalentTo(right));

    internal override SyntaxNode CreateRed(SyntaxNode? parent, int position) => throw ExceptionUtilities.Unreachable();
}
