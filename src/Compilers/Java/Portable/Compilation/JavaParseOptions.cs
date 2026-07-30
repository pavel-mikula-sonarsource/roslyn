// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.PooledObjects;
using Roslyn.Utilities;

namespace Sonar.CodeAnalysis.Java;

/// <summary>
/// There is nothing to configure, but <see cref="SyntaxTree.OptionsCore"/> and
/// <see cref="Compilation.CommonSyntaxTrees"/> both demand a non-null instance.
/// </summary>
public sealed class JavaParseOptions : ParseOptions, IEquatable<JavaParseOptions>
{
    public static JavaParseOptions Default { get; } = new();

    public JavaParseOptions()
        : base(SourceCodeKind.Regular, DocumentationMode.None)
    {
    }

    public override string Language => LanguageConstants.Java;

    public override IEnumerable<string> PreprocessorSymbolNames => Array.Empty<string>();

    public override IReadOnlyDictionary<string, string> Features => ImmutableDictionary<string, string>.Empty;

    internal override void ValidateOptions(ArrayBuilder<Diagnostic> builder)
    {
    }

    // The options are immutable and featureless, so every "with" is the identity.
    public override ParseOptions CommonWithKind(SourceCodeKind kind) => this;

    protected override ParseOptions CommonWithDocumentationMode(DocumentationMode documentationMode) => this;

    protected override ParseOptions CommonWithFeatures(IEnumerable<KeyValuePair<string, string>> features) => this;

    public bool Equals(JavaParseOptions? other) => other is not null;

    public override bool Equals(object? obj) => Equals(obj as JavaParseOptions);

    public override int GetHashCode() => LanguageConstants.Java.GetHashCode();
}
