using System.Data;
using DubUrl.Mapping;
using Moq;
using NUnit.Framework;

namespace DubUrl.BulkCopy.Testing;

public sealed class OpenBulkCopyTests
{
    private static readonly BulkCopyDestination Destination = new("orders", "sales", "warehouse");

    [Test]
    public void FactoryPassesExactSessionAndResolverToItsTypedProvider()
    {
        var first = new Mock<IOpenBulkCopyProvider<Session>>(MockBehavior.Strict);
        var second = new Mock<IOpenBulkCopyProvider<Session>>(MockBehavior.Strict);
        using var otherSession = new Session(new OpenBulkCopyCapability<Session>(first.Object));
        using var session = new Session(new OpenBulkCopyCapability<Session>(second.Object));
        var dependencies = Mock.Of<IBulkCopyDependencyResolver>();
        var engine = Mock.Of<IOpenBulkCopyEngine>();
        second.Setup(x => x.Create(session, dependencies)).Returns(engine);
        var factory = new BulkCopyEngineFactory(dependencies);

        Assert.That(factory.CreateOpen(session), Is.SameAs(engine));
        second.Verify(x => x.Create(session, dependencies), Times.Once);
        first.VerifyNoOtherCalls();
        Assert.That(session.Disposed, Is.False);
    }

    [Test]
    public async Task AsyncDispatchPassesDestinationOptionsAndTokenAndDisposesOnlyEngine()
    {
        var provider = new Mock<IOpenBulkCopyProvider<Session>>(MockBehavior.Strict);
        using var session = new Session(new OpenBulkCopyCapability<Session>(provider.Object));
        var engine = new Mock<IOpenBulkCopyEngine>();
        var reader = new Mock<IDataReader>(MockBehavior.Strict);
        var dependencies = Mock.Of<IBulkCopyDependencyResolver>();
        using var cancellation = new CancellationTokenSource();
        var options = new BulkCopyOptions { TableLock = true };
        provider.Setup(x => x.Create(session, dependencies)).Returns(engine.Object);
        engine.Setup(x => x.WriteAsync(Destination, reader.Object, options, cancellation.Token)).Returns(Task.CompletedTask);

        await session.BulkCopyAsync(Destination, reader.Object, options, cancellation.Token, dependencies);

        engine.Verify(x => x.WriteAsync(Destination, reader.Object, options, cancellation.Token), Times.Once);
        engine.Verify(x => x.Dispose(), Times.Once);
        Assert.That(session.Disposed, Is.False);
        reader.VerifyNoOtherCalls();
    }

    [TestCase(false)]
    [TestCase(true)]
    public async Task FailureOrCancellationPropagatesWithoutRetryOrClosingTheSession(bool cancel)
    {
        var provider = new Mock<IOpenBulkCopyProvider<Session>>();
        using var session = new Session(new OpenBulkCopyCapability<Session>(provider.Object));
        var engine = new Mock<IOpenBulkCopyEngine>();
        var reader = new Mock<IDataReader>(MockBehavior.Strict);
        using var cancellation = new CancellationTokenSource();
        var failure = new InvalidOperationException("source failed");
        provider.Setup(x => x.Create(session, BulkCopyDependencyResolver.Default)).Returns(engine.Object);
        engine.Setup(x => x.WriteAsync(Destination, reader.Object, default, cancellation.Token)).Returns(() =>
        {
            if (!cancel)
                throw failure;
            cancellation.Cancel();
            return Task.FromCanceled(cancellation.Token);
        });

        if (cancel)
            await Assert.CatchAsync<OperationCanceledException>(() => session.BulkCopyAsync(Destination, reader.Object, cancellationToken: cancellation.Token));
        else
            Assert.That(await Assert.ThrowsAsync<InvalidOperationException>(() => session.BulkCopyAsync(Destination, reader.Object, cancellationToken: cancellation.Token)), Is.SameAs(failure));

        engine.Verify(x => x.WriteAsync(Destination, reader.Object, default, cancellation.Token), Times.Once);
        engine.Verify(x => x.Dispose(), Times.Once);
        Assert.That(session.Disposed, Is.False);
        reader.VerifyNoOtherCalls();
    }

    [Test]
    public async Task InvalidRequestsFailBeforeEngineCreationOrReaderConsumption()
    {
        var provider = new Mock<IOpenBulkCopyProvider<Session>>(MockBehavior.Strict);
        using var session = new Session(new OpenBulkCopyCapability<Session>(provider.Object));
        using var missing = new Session(null);
        var reader = new Mock<IDataReader>(MockBehavior.Strict);
        await Assert.ThrowsAsync<ArgumentException>(() => session.BulkCopyAsync(" ", reader.Object));
        await Assert.ThrowsAsync<ArgumentException>(() => session.BulkCopyAsync(Destination with { SchemaName = "" }, reader.Object));
        await Assert.ThrowsAsync<ArgumentException>(() => session.BulkCopyAsync(Destination with { CatalogName = " " }, reader.Object));
        await Assert.ThrowsAsync<ArgumentException>(() => session.BulkCopyAsync(Destination, reader.Object, new BulkCopyOptions { BatchSize = 10 }));
        await Assert.ThrowsAsync<ArgumentNullException>(() => session.BulkCopyAsync(Destination, null!));
        await Assert.CatchAsync<OperationCanceledException>(() => session.BulkCopyAsync(Destination, reader.Object, cancellationToken: new CancellationToken(true)));
        await Assert.ThrowsAsync<NotSupportedException>(() => missing.BulkCopyAsync(Destination, reader.Object));
        provider.VerifyNoOtherCalls();
        reader.VerifyNoOtherCalls();
    }

    [Test]
    public void SyncDispatchUsesTheSameEngineAndLeavesReaderAndSessionOwnedByCaller()
    {
        var provider = new Mock<IOpenBulkCopyProvider<Session>>();
        using var session = new Session(new OpenBulkCopyCapability<Session>(provider.Object));
        var reader = new Mock<IDataReader>(MockBehavior.Strict);
        var engine = new Mock<IOpenBulkCopyEngine>();
        provider.Setup(x => x.Create(session, BulkCopyDependencyResolver.Default)).Returns(engine.Object);
        engine.Setup(x => x.WriteAsync(new BulkCopyDestination("orders", null, null), reader.Object, default, default)).Returns(Task.CompletedTask);
        session.BulkCopyOpen("orders", reader.Object);
        engine.Verify(x => x.WriteAsync(new BulkCopyDestination("orders", null, null), reader.Object, default, default), Times.Once);
        engine.Verify(x => x.Dispose(), Times.Once);
        Assert.That(session.Disposed, Is.False);
        reader.VerifyNoOtherCalls();
    }

    public sealed class Session(OpenBulkCopyCapability<Session>? capability) : IProviderCapabilitySource, IDisposable
    {
        public bool Disposed { get; private set; }
        public bool TryGetCapability<TCapability>(out TCapability? value) where TCapability : class
        {
            ObjectDisposedException.ThrowIf(Disposed, this);
            value = typeof(TCapability) == typeof(OpenBulkCopyCapability<Session>) ? capability as TCapability : null;
            return value is not null;
        }
        public void Dispose() => Disposed = true;
    }
}
