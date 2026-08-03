// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using CoreSyntax = Microsoft.CodeAnalysis.Syntax.InternalSyntax;

namespace Sonar.CodeAnalysis.Java.Syntax.InternalSyntax;

/// <summary>
/// Recursive descent with one token of lookahead.
/// <code>
/// CompilationUnit  : ClassDeclaration* EOF
/// ClassDeclaration : 'class' IDENT '{' MethodDeclaration* '}'
/// MethodDeclaration: 'void' IDENT '(' ')' Block
/// Block            : '{' '}'
/// </code>
/// </summary>
/// <remarks>
/// There is no error recovery: no missing tokens, no skipped-token trivia, no diagnostics. Anything off-grammar
/// throws. That is the entire point of the spike — the interesting question is whether the tree and the analyzer
/// driver work, not how gracefully we fail.
/// </remarks>
internal sealed class LanguageParser
{
    private readonly Lexer _lexer;
    private SyntaxToken _current;

    internal LanguageParser(string text)
    {
        _lexer = new Lexer(text);
        _current = _lexer.Lex();
    }

    internal CompilationUnitSyntax ParseCompilationUnit()
    {
        var members = CoreSyntax.SyntaxListBuilder<ClassDeclarationSyntax>.Create();
        while (_current.Kind == SyntaxKind.ClassKeyword)
        {
            members.Add(ParseClassDeclaration());
        }
        return SyntaxFactory.CompilationUnit(members.ToList(), EatToken(SyntaxKind.EndOfFileToken));
    }

    private ClassDeclarationSyntax ParseClassDeclaration()
    {
        var classKeyword = EatToken(SyntaxKind.ClassKeyword);
        var identifier = EatToken(SyntaxKind.IdentifierToken);
        var openBrace = EatToken(SyntaxKind.OpenBraceToken);
        var members = CoreSyntax.SyntaxListBuilder<MethodDeclarationSyntax>.Create();
        while (_current.Kind == SyntaxKind.VoidKeyword)
        {
            members.Add(ParseMethodDeclaration());
        }
        return SyntaxFactory.ClassDeclaration(
            classKeyword, identifier, openBrace, members.ToList(), EatToken(SyntaxKind.CloseBraceToken));
    }

    private MethodDeclarationSyntax ParseMethodDeclaration() =>
        SyntaxFactory.MethodDeclaration(
            EatToken(SyntaxKind.VoidKeyword),
            EatToken(SyntaxKind.IdentifierToken),
            EatToken(SyntaxKind.OpenParenToken),
            EatToken(SyntaxKind.CloseParenToken),
            ParseBlock());

    /// <summary>
    /// An always-empty body: the grammar has no statements, so the closing brace has to follow the opening one.
    /// </summary>
    private BlockSyntax ParseBlock() =>
        SyntaxFactory.Block(EatToken(SyntaxKind.OpenBraceToken), EatToken(SyntaxKind.CloseBraceToken));

    private SyntaxToken EatToken(SyntaxKind expected)
    {
        if (_current.Kind != expected)
        {
            throw new NotSupportedException($"Expected {expected} but found {_current.Kind} ('{_current.Text}').");
        }
        var token = _current;
        if (expected != SyntaxKind.EndOfFileToken)
        {
            _current = _lexer.Lex();
        }
        return token;
    }
}
