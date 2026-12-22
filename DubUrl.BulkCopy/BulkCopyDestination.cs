namespace DubUrl.BulkCopy;

/// <summary>Identifies an existing row-ingestion destination within an open database session.</summary>
public sealed record BulkCopyDestination(string TableName, string? SchemaName = null, string? CatalogName = null)
{
    internal void Validate()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(TableName);
        if (SchemaName is not null)
            ArgumentException.ThrowIfNullOrWhiteSpace(SchemaName);
        if (CatalogName is not null)
            ArgumentException.ThrowIfNullOrWhiteSpace(CatalogName);
    }
}
