using System.Data;
using DubUrl.Mapping;

namespace DubUrl.BulkCopy;

/// <summary>Row-copy operations for existing destinations exposing registered capabilities.</summary>
public static class OpenBulkCopyExtensions
{
    /// <summary>Appends rows on the borrowed destination without closing it or the reader.</summary>
    public static void BulkCopyOpen<TDestination>(this TDestination session, string tableName, IDataReader dataReader,
        BulkCopyOptions options = default, IBulkCopyDependencyResolver? dependencies = null)
        where TDestination : class, IProviderCapabilitySource
        => BulkCopyOpen(session, new BulkCopyDestination(tableName), dataReader, options, dependencies);

    /// <summary>Appends rows on the borrowed destination with explicit schema or catalog names.</summary>
    public static void BulkCopyOpen<TDestination>(this TDestination session, BulkCopyDestination destination,
        IDataReader dataReader, BulkCopyOptions options = default, IBulkCopyDependencyResolver? dependencies = null)
        where TDestination : class, IProviderCapabilitySource
        => BulkCopyAsync(session, destination, dataReader, options, default, dependencies).GetAwaiter().GetResult();

    /// <summary>Appends rows asynchronously on the borrowed destination.</summary>
    public static Task BulkCopyAsync<TDestination>(this TDestination session, string tableName, IDataReader dataReader,
        BulkCopyOptions options = default, CancellationToken cancellationToken = default,
        IBulkCopyDependencyResolver? dependencies = null)
        where TDestination : class, IProviderCapabilitySource
        => BulkCopyAsync(session, new BulkCopyDestination(tableName), dataReader, options, cancellationToken, dependencies);

    /// <summary>Appends rows asynchronously with explicit destination names and cancellation.</summary>
    /// <remarks>The session and reader remain caller-owned. Use the same destination type as its registered capability.</remarks>
    public static async Task BulkCopyAsync<TDestination>(this TDestination session, BulkCopyDestination destination,
        IDataReader dataReader, BulkCopyOptions options = default, CancellationToken cancellationToken = default,
        IBulkCopyDependencyResolver? dependencies = null)
        where TDestination : class, IProviderCapabilitySource
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(dataReader);
        destination.Validate();
        options.Validate();
        cancellationToken.ThrowIfCancellationRequested();

        var factory = new BulkCopyEngineFactory(dependencies ?? BulkCopyDependencyResolver.Default);
        using var engine = factory.CreateOpen(session);
        cancellationToken.ThrowIfCancellationRequested();
        await engine.WriteAsync(destination, dataReader, options, cancellationToken).ConfigureAwait(false);
    }
}
