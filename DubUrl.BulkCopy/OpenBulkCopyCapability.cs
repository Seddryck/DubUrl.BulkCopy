using DubUrl.Mapping;

namespace DubUrl.BulkCopy;

/// <summary>Registers a typed row-copy provider for an existing destination.</summary>
public sealed record OpenBulkCopyCapability<TDestination>(IOpenBulkCopyProvider<TDestination> Provider)
    where TDestination : class;

/// <summary>Registers an open-destination row-copy provider on a provider mapper.</summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class OpenBulkCopyProviderAttribute<TDestination, TProvider> : ProviderCapabilityAttribute
    where TDestination : class
    where TProvider : IOpenBulkCopyProvider<TDestination>, new()
{
    public override object CreateCapability() => new OpenBulkCopyCapability<TDestination>(new TProvider());
}
