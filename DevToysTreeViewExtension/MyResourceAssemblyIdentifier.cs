using System.ComponentModel.Composition;
using DevToys.Api;

namespace DevToysTreeViewExtension;

[Export(typeof(IResourceAssemblyIdentifier))]
[Name(nameof(MyResourceAssemblyIdentifier))]
public sealed class MyResourceAssemblyIdentifier : IResourceAssemblyIdentifier
{
    public ValueTask<FontDefinition[]> GetFontDefinitionsAsync()
    {
        return ValueTask.FromResult(Array.Empty<FontDefinition>());
    }
}
