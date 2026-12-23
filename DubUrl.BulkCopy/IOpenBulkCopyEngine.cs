using System.Data;

namespace DubUrl.BulkCopy;

/// <summary>Copies rows into an existing caller-owned destination.</summary>
/// <remarks>Disposing the engine releases engine resources only; the destination and reader remain caller-owned.</remarks>
public interface IOpenBulkCopyEngine : IBulkCopyEngine
{
    /// <summary>Appends rows asynchronously to the specified existing table.</summary>
    /// <remarks>
    /// Validate unsupported options before consuming the reader where possible. Observe cancellation and
    /// propagate source and destination errors; do not retry consumed input. Commit and partial-write
    /// behavior depend on the provider and requested options. Never close or reopen the borrowed destination.
    /// </remarks>
    Task WriteAsync(BulkCopyDestination destination, IDataReader dataReader, BulkCopyOptions options,
        CancellationToken cancellationToken);
}
