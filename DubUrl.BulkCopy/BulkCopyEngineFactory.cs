using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using DubUrl.Mapping;

namespace DubUrl.BulkCopy;
public class BulkCopyEngineFactory
{
    private readonly IBulkCopyDependencyResolver dependencies;

    public BulkCopyEngineFactory() : this(BulkCopyDependencyResolver.Default) { }

    public BulkCopyEngineFactory(IBulkCopyDependencyResolver dependencies)
        => this.dependencies = dependencies ?? throw new ArgumentNullException(nameof(dependencies));

    public virtual IBulkCopyEngine Create(ConnectionUrl connectionUrl)
    {
        ArgumentNullException.ThrowIfNull(connectionUrl, nameof(connectionUrl));
        if (!connectionUrl.TryGetCapability<BulkCopyCapability>(out var capability) || capability is null)
            throw new NotSupportedException("Bulk copy is not supported by the selected provider/connector registration.");
        return capability.Provider.Create(connectionUrl, dependencies);
    }

    /// <summary>Creates an engine bound to the session's registered open-destination capability.</summary>
    public virtual IOpenBulkCopyEngine CreateOpen<TDestination>(TDestination destination)
        where TDestination : class, IProviderCapabilitySource
    {
        ArgumentNullException.ThrowIfNull(destination);
        if (!destination.TryGetCapability<OpenBulkCopyCapability<TDestination>>(out var capability) || capability is null)
            throw new NotSupportedException("Bulk copy on an open destination is not supported by this provider registration.");
        return CreateOpen(destination, capability);
    }

    /// <summary>Creates an engine for an explicitly selected typed capability and borrowed destination.</summary>
    public virtual IOpenBulkCopyEngine CreateOpen<TDestination>(TDestination destination, OpenBulkCopyCapability<TDestination> capability)
        where TDestination : class
    {
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(capability);
        return capability.Provider.Create(destination, dependencies);
    }
}
