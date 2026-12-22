using System.Reflection;
using DubUrl.Mapping;

namespace DubUrl.BulkCopy;

/// <summary>Loads optional managed DLLs lazily using the driver's context and explicit search directories.</summary>
public sealed class BulkCopyDependencyResolver : IBulkCopyDependencyResolver
{
    public static BulkCopyDependencyResolver Default { get; } = new();
    private readonly ProviderDependencyResolver resolver;

    public BulkCopyDependencyResolver(IEnumerable<string>? searchDirectories = null)
        => resolver = new ProviderDependencyResolver(searchDirectories);

    public IDisposable EnterScope(Assembly driverAssembly)
        => resolver.EnterScope(driverAssembly);

    public Type ResolveType(Assembly driverAssembly, string assemblyName, string typeName)
    {
        ArgumentNullException.ThrowIfNull(driverAssembly);
        ArgumentException.ThrowIfNullOrWhiteSpace(assemblyName);
        ArgumentException.ThrowIfNullOrWhiteSpace(typeName);
        Type? type = null;
        this.Execute(driverAssembly, () => type = resolver.ResolveType(driverAssembly, assemblyName, typeName));
        return type!;
    }
}

