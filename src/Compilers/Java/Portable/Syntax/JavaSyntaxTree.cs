// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using Roslyn.Utilities;
using Sonar.CodeAnalysis.Java.Syntax;

namespace Sonar.CodeAnalysis.Java;

/// <summary>
/// A fully-parsed tree. Unlike C#'s, this is never lazy and never incremental: the root is materialized in the
/// factory and held.
/// </summary>
public sealed class JavaSyntaxTree : SyntaxTree
{
    private readonly SourceText _text;
    private readonly JavaSyntaxNode _root;

    internal JavaSyntaxTree(SourceText text, Syntax.InternalSyntax.JavaSyntaxNode green, string path, JavaParseOptions options)
    {
        _text = text;
        FilePath = path;
        Options = options;
        // The root is the one node created with an explicit tree; every other red node discovers the tree by
        // walking parents up to here.
        _root = SyntaxNode.CloneNodeAsRoot((JavaSyntaxNode)green.CreateRed(parent: null, position: 0), this);
    }

    public override string FilePath { get; }

    public new JavaParseOptions Options { get; }

    protected override ParseOptions OptionsCore => Options;

    public override bool HasCompilationUnitRoot => true;

    public override Encoding? Encoding => _text.Encoding;

    public override int Length => _text.Length;

    public override SourceText GetText(CancellationToken cancellationToken = default) => _text;

    public override bool TryGetText([NotNullWhen(true)] out SourceText? text)
    {
        text = _text;
        return true;
    }

    protected override SyntaxNode GetRootCore(CancellationToken cancellationToken) => _root;

    protected override bool TryGetRootCore([NotNullWhen(true)] out SyntaxNode? root)
    {
        root = _root;
        return true;
    }

    protected override Task<SyntaxNode> GetRootAsyncCore(CancellationToken cancellationToken) =>
        Task.FromResult<SyntaxNode>(_root);

    public new CompilationUnitSyntax GetRoot(CancellationToken cancellationToken = default) =>
        (CompilationUnitSyntax)_root;

    public override FileLinePositionSpan GetLineSpan(TextSpan span, CancellationToken cancellationToken = default) =>
        new(FilePath, _text.Lines.GetLinePosition(span.Start), _text.Lines.GetLinePosition(span.End));

    // No #line directives in this grammar, so mapped == unmapped.
    public override FileLinePositionSpan GetMappedLineSpan(TextSpan span, CancellationToken cancellationToken = default) =>
        GetLineSpan(span, cancellationToken);

    public override IEnumerable<LineMapping> GetLineMappings(CancellationToken cancellationToken = default) =>
        Array.Empty<LineMapping>();

    /// <remarks>
    /// False short-circuits <c>AnalyzerDriver.IsHiddenSourceLocation</c>, which would otherwise ask for the
    /// directive machinery this tree does not have.
    /// </remarks>
    public override bool HasHiddenRegions() => false;

    public override Location GetLocation(TextSpan span) => new SourceLocation(this, span);

    public override SyntaxReference GetReference(SyntaxNode node) => new JavaSyntaxReference(this, node);

    // The parser throws instead of producing diagnostics, so a parsed tree is by construction diagnostic-free.
    public override IEnumerable<Diagnostic> GetDiagnostics(CancellationToken cancellationToken = default) =>
        Array.Empty<Diagnostic>();

    public override IEnumerable<Diagnostic> GetDiagnostics(SyntaxNode node) =>
        Array.Empty<Diagnostic>();

    public override IEnumerable<Diagnostic> GetDiagnostics(SyntaxToken token) =>
        Array.Empty<Diagnostic>();

    public override IEnumerable<Diagnostic> GetDiagnostics(SyntaxTrivia trivia) =>
        Array.Empty<Diagnostic>();

    public override IEnumerable<Diagnostic> GetDiagnostics(SyntaxNodeOrToken nodeOrToken) =>
        Array.Empty<Diagnostic>();

    #region Not supported — incremental parsing and tree mutation

    public override SyntaxTree WithChangedText(SourceText newText) => throw new NotSupportedException();

    public override SyntaxTree WithRootAndOptions(SyntaxNode root, ParseOptions options) => throw new NotSupportedException();

    public override SyntaxTree WithFilePath(string path) => throw new NotSupportedException();

    public override IList<TextSpan> GetChangedSpans(SyntaxTree syntaxTree) => throw new NotSupportedException();

    public override IList<TextChange> GetChanges(SyntaxTree oldTree) => throw new NotSupportedException();

    public override bool IsEquivalentTo(SyntaxTree tree, bool topLevel = false) => throw new NotSupportedException();

    #endregion
}
