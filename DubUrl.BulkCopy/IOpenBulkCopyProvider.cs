namespace DubUrl.BulkCopy;

/// <summary>Creates row-copy engines that borrow an existing destination of the registered type.</summary>
public interface IOpenBulkCopyProvider<TDestination> where TDestination : class
{
    /// <summary>Creates an engine bound to the exact supplied instance. The provider does not own it.</summary>
    IOpenBulkCopyEngine Create(TDestination destination, IBulkCopyDependencyResolver dependencies);
}
