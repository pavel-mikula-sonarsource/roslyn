// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using Microsoft.CodeAnalysis;

namespace Sonar.CodeAnalysis.Java.Syntax.InternalSyntax;

/// <summary>
/// A plain index-over-string scanner. No sliding window, no token cache, no directives — the whole point is to be
/// obvious rather than fast.
/// </summary>
internal sealed class Lexer
{
    private readonly string _text;
    private int _position;

    internal Lexer(string text) =>
        _text = text;

    internal SyntaxToken Lex()
    {
        var leading = LexTrivia(stopAfterLineBreak: false);
        var kind = ScanTokenKind(out var text);
        var trailing = LexTrivia(stopAfterLineBreak: true);
        return new SyntaxToken(kind, text, text, leading, trailing);
    }

    private SyntaxKind ScanTokenKind(out string text)
    {
        if (_position >= _text.Length)
        {
            text = string.Empty;
            return SyntaxKind.EndOfFileToken;
        }
        var c = _text[_position];
        switch (c)
        {
            case '{': return Punctuation(SyntaxKind.OpenBraceToken, out text);
            case '}': return Punctuation(SyntaxKind.CloseBraceToken, out text);
            case '(': return Punctuation(SyntaxKind.OpenParenToken, out text);
            case ')': return Punctuation(SyntaxKind.CloseParenToken, out text);
            case ';': return Punctuation(SyntaxKind.SemicolonToken, out text);
            default:
                if (IsIdentifierStart(c))
                {
                    var start = _position;
                    while (_position < _text.Length && IsIdentifierPart(_text[_position]))
                    {
                        _position++;
                    }
                    text = _text.Substring(start, _position - start);
                    var keyword = SyntaxFacts.GetKeywordKind(text);
                    return keyword == SyntaxKind.None ? SyntaxKind.IdentifierToken : keyword;
                }
                throw new NotSupportedException($"Unsupported character '{c}' at position {_position}.");
        }
    }

    private SyntaxKind Punctuation(SyntaxKind kind, out string text)
    {
        _position++;
        text = SyntaxFacts.GetText(kind)!;
        return kind;
    }

    /// <summary>
    /// Trailing trivia ends with the first line break, so the break belongs to the token that precedes it — the
    /// convention the rest of Roslyn assumes.
    /// </summary>
    private GreenNode? LexTrivia(bool stopAfterLineBreak)
    {
        List<GreenNode>? list = null;
        SyntaxTrivia? single = null;
        while (_position < _text.Length)
        {
            var start = _position;
            SyntaxKind kind;
            var c = _text[_position];
            if (c is ' ' or '\t')
            {
                while (_position < _text.Length && _text[_position] is ' ' or '\t')
                {
                    _position++;
                }
                kind = SyntaxKind.WhitespaceTrivia;
            }
            else if (c is '\r' or '\n')
            {
                _position += c == '\r' && _position + 1 < _text.Length && _text[_position + 1] == '\n' ? 2 : 1;
                kind = SyntaxKind.EndOfLineTrivia;
            }
            else
            {
                break;
            }

            var trivia = SyntaxTrivia.Create(kind, _text.Substring(start, _position - start));
            if (single is null)
            {
                single = trivia;
            }
            else
            {
                (list ??= new List<GreenNode> { single }).Add(trivia);
            }

            if (stopAfterLineBreak && kind == SyntaxKind.EndOfLineTrivia)
            {
                break;
            }
        }
        return list is not null
            ? Microsoft.CodeAnalysis.Syntax.InternalSyntax.SyntaxList.List(list.ToArray())
            : single;
    }

    private static bool IsIdentifierStart(char c) => char.IsLetter(c) || c is '_' or '$';

    private static bool IsIdentifierPart(char c) => char.IsLetterOrDigit(c) || c is '_' or '$';
}
