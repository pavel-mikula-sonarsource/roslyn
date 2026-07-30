// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

namespace Sonar.CodeAnalysis.Java;

public static class LanguageConstants
{
    /// <summary>
    /// The language name. This single value has to be used by the green nodes, the red nodes, the compilation,
    /// the parse options and by <c>[DiagnosticAnalyzer]</c> on any analyzer, or <c>AnalyzerManager</c> silently
    /// filters the analyzer out.
    /// </summary>
    public const string Java = "Java";
}
