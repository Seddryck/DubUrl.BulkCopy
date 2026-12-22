using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
}
