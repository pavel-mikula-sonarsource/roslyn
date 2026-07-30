// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Syntax.InternalSyntax;
using Roslyn.Utilities;

namespace Sonar.CodeAnalysis.Java.Syntax.InternalSyntax;

/// <summary>
/// Base of the green (internal, immutable, parent-less) tree. Compare with
/// Microsoft.CodeAnalysis.CSharp.Syntax.InternalSyntax.CSharpSyntaxNode, minus all directive, structured-trivia
/// and documentation-comment machinery, which this prototype's grammar cannot produce.
/// </summary>
internal abstract class JavaSyntaxNode : GreenNode
{
    internal JavaSyntaxNode(SyntaxKind kind)
        : base((ushort)kind)
    {
    }

    internal JavaSyntaxNode(SyntaxKind kind, int fullWidth)
        : base((ushort)kind, fullWidth)
    {
    }

    internal JavaSyntaxNode(SyntaxKind kind, DiagnosticInfo[]? diagnostics)
        : base((ushort)kind, diagnostics)
    {
    }

    internal JavaSyntaxNode(SyntaxKind kind, DiagnosticInfo[]? diagnostics, int fullWidth)
        : base((ushort)kind, diagnostics, fullWidth)
    {
    }

    internal JavaSyntaxNode(SyntaxKind kind, DiagnosticInfo[]? diagnostics, SyntaxAnnotation[]? annotations)
        : base((ushort)kind, diagnostics, annotations)
    {
    }

    internal JavaSyntaxNode(SyntaxKind kind, DiagnosticInfo[]? diagnostics, SyntaxAnnotation[]? annotations, int fullWidth)
        : base((ushort)kind, diagnostics, annotations, fullWidth)
    {
    }

    public override string Language => LanguageConstants.Java;

    public SyntaxKind Kind => (SyntaxKind)this.RawKind;

    public override string KindText => this.Kind.ToString();

    public override int RawContextualKind => this.RawKind;

    public SyntaxToken GetFirstToken() =>
        (SyntaxToken)this.GetFirstTerminal()!;

    public SyntaxToken GetLastToken() =>
        (SyntaxToken)this.GetLastTerminal()!;

    public virtual GreenNode? GetLeadingTrivia() => null;

    public override GreenNode? GetLeadingTriviaCore() => this.GetLeadingTrivia();

    public virtual GreenNode? GetTrailingTrivia() => null;

    public override GreenNode? GetTrailingTriviaCore() => this.GetTrailingTrivia();

    public abstract TResult Accept<TResult>(JavaSyntaxVisitor<TResult> visitor);

    public abstract void Accept(JavaSyntaxVisitor visitor);

    /// <summary>
    /// Called from generated contextual green factories. There is no factory context to speak of in this
    /// prototype, so this is a no-op that exists purely to satisfy the generated code.
    /// </summary>
    protected void SetFactoryContext(SyntaxFactoryContext context)
    {
    }

    /// <summary>
    /// The grammar has no separated lists, so no separator token can ever be required.
    /// </summary>
    public sealed override Microsoft.CodeAnalysis.SyntaxToken CreateSeparator(SyntaxNode element) =>
        throw ExceptionUtilities.Unreachable();

    public override bool IsTriviaWithEndOfLine() => this.Kind == SyntaxKind.EndOfLineTrivia;

    /// <summary>
    /// No trivia in this grammar has structure. The base declares a non-nullable return type, but every caller
    /// guards on <see cref="Microsoft.CodeAnalysis.SyntaxTrivia.HasStructure"/>, which is false throughout.
    /// </summary>
    public override SyntaxNode GetStructure(Microsoft.CodeAnalysis.SyntaxTrivia trivia) => null!;
}
