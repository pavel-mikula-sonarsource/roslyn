// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace Sonar.CodeAnalysis.Java;

internal sealed class JavaAssemblySymbol : JavaSymbol, IAssemblySymbol
{
    public JavaAssemblySymbol(JavaCompilation compilation, string assemblyName)
        : base(compilation)
    {
        Name = assemblyName;
    }

    public override SymbolKind Kind => SymbolKind.Assembly;

    public override string Name { get; }

    public override ImmutableArray<Location> Locations => ImmutableArray<Location>.Empty;

    public override ImmutableArray<SyntaxReference> DeclaringSyntaxReferences => ImmutableArray<SyntaxReference>.Empty;

    public AssemblyIdentity Identity => new(Name);

    /// <remarks>
    /// Required to be real: <c>SuppressMessageAttributeState</c> enumerates
    /// <c>compilation.Assembly.Modules</c> - and each module's attributes - for every reported diagnostic.
    /// Returning an empty sequence makes that loop a no-op instead of a crash.
    /// </remarks>
    public IEnumerable<IModuleSymbol> Modules => Enumerable.Empty<IModuleSymbol>();

    public bool IsInteractive => false;

    public bool MightContainExtensionMethods => false;

    public INamedTypeSymbol? GetTypeByMetadataName(string fullyQualifiedMetadataName) => null;

    public INamedTypeSymbol? ResolveForwardedType(string fullyQualifiedMetadataName) => null;

    public ImmutableArray<INamedTypeSymbol> GetForwardedTypes() => ImmutableArray<INamedTypeSymbol>.Empty;

    public AssemblyMetadata? GetMetadata() => null;

    public bool GivesAccessTo(IAssemblySymbol toAssembly) => false;

    public INamespaceSymbol GlobalNamespace => throw new NotSupportedException();

    public ICollection<string> TypeNames => throw new NotSupportedException();

    public ICollection<string> NamespaceNames => throw new NotSupportedException();
}
