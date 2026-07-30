// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Immutable;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Sonar.CodeAnalysis.Java.Syntax;
using Xunit;

namespace Sonar.CodeAnalysis.Java.UnitTests;

/// <summary>
/// The point of the whole prototype: an ordinary Roslyn <see cref="DiagnosticAnalyzer"/>, registered the
/// ordinary way, driven by <c>CompilationWithAnalyzers</c> over a language Roslyn has never heard of.
/// </summary>
public class AnalyzerTests
{
    [Fact]
    public async Task TooManyMethods_ReportsOnClassWithSixMethods()
    {
        var diagnostics = await Analyze("""
            class Big {
              void a();
              void b();
              void c();
              void d();
              void e();
              void f();
            }
            """);

        var diagnostic = Assert.Single(diagnostics);
        Assert.Equal(TooManyMethodsAnalyzer.Rule.Id, diagnostic.Id);
        Assert.Equal("Class 'Big' has 6 methods", diagnostic.GetMessage());
        Assert.Equal(1, diagnostic.Location.GetLineSpan().StartLinePosition.Line + 1);
    }

    [Fact]
    public async Task TooManyMethods_DoesNotReportOnClassWithFiveMethods()
    {
        var diagnostics = await Analyze("""
            class Small {
              void a();
              void b();
              void c();
              void d();
              void e();
            }
            """);

        Assert.Empty(diagnostics);
    }

    private static async Task<ImmutableArray<Diagnostic>> Analyze(string source)
    {
        var tree = SyntaxFactory.ParseSyntaxTree(source);
        var compilation = JavaCompilation.Create("Test", new[] { tree });
        var withAnalyzers = compilation.WithAnalyzers(ImmutableArray.Create<DiagnosticAnalyzer>(new TooManyMethodsAnalyzer()));
        return await withAnalyzers.GetAnalyzerDiagnosticsAsync();
    }
}

/// <remarks>
/// The language string has to match <c>JavaCompilation.Language</c> and <c>JavaSyntaxNode.Language</c> exactly.
/// If it does not, <c>AnalyzerManager</c> filters the analyzer out and the test passes zero diagnostics silently.
/// </remarks>
[DiagnosticAnalyzer(LanguageConstants.Java)]
public sealed class TooManyMethodsAnalyzer : DiagnosticAnalyzer
{
    public static readonly DiagnosticDescriptor Rule = new(
        "JAVA0001",
        "Too many methods",
        "Class '{0}' has {1} methods",
        "Design",
        DiagnosticSeverity.Warning,
        isEnabledByDefault: true);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(Rule);

    public override void Initialize(AnalysisContext context)
    {

        context.RegisterSyntaxNodeAction(
            c =>
            {
                var declaration = (ClassDeclarationSyntax)c.Node;
                if (declaration.Members.Count > 5)
                {
                    c.ReportDiagnostic(Diagnostic.Create(
                        Rule,
                        declaration.Identifier.GetLocation(),
                        declaration.Identifier.ValueText,
                        declaration.Members.Count));
                }
            },
            SyntaxKind.ClassDeclaration);
        context.RegisterSyntaxNodeAction(c =>
        {
            var input = c.ContainingSymbol;
            var resolved = c.SemanticModel.GetDeclaredSymbol(c.Node);

            Debugger.Break();
        },
        SyntaxKind.MethodDeclaration);
    }
}
