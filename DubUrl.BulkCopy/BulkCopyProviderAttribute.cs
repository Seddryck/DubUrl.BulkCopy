using DubUrl.Mapping;

namespace DubUrl.BulkCopy;

/// <summary>Declares an optional connector adapter without linking its driver into a provider family.</summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class BulkCopyProviderAttribute(string assemblyName, string typeName) : ProviderCapabilityAttribute
{
    public IBulkCopyProvider Create() => new LazyBulkCopyProvider(assemblyName, typeName);
    public override object CreateCapability() => new BulkCopyCapability(Create());
}
