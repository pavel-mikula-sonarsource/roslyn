// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

namespace Sonar.CodeAnalysis.Java.Syntax.InternalSyntax;

/// <summary>
/// Empty marker. The generated <c>ContextAwareSyntax</c> factory takes one of these; in C# it carries the
/// in-async/in-query bits that feed the green node cache. This grammar has no such contexts.
/// </summary>
internal sealed class SyntaxFactoryContext
{
}
