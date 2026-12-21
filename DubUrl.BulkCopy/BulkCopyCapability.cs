using DubUrl.Mapping;

[assembly: SharedProviderDependency(typeof(DubUrl.BulkCopy.BulkCopyCapability))]

namespace DubUrl.BulkCopy;

/// <summary>Registers a row bulk-copy provider with the generic provider capability registry.</summary>
public sealed record BulkCopyCapability(IBulkCopyProvider Provider);
