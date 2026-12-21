# DubUrl.BulkCopy

Provider-neutral bulk data ingestion and file loading through the DubUrl connection URL abstraction. Install with `dotnet add package DubUrl.BulkCopy`. Database-specific engines are distributed with their provider packages.

Run `dotnet test DubUrl.BulkCopy.sln -c Release`. Live database QA is maintained in DubUrl.Providers and exercised against candidate packages by this repository and Core CI.

Publishing is enabled after the Core extraction merges and NuGet trusted publishing is configured, using the repository variable `ENABLE_NUGET_PUBLISHING`.

In addition to the standalone test suite, CI runs the native-provider internals tests against a pinned DubUrl.Providers checkout. To run these tests locally, set `-p:ProviderSourceRoot=<path-to-providers-checkout>` and restore against compatible Core and BulkCopy packages. The standalone tests use the published provider packages; the two native-internals test files require the pinned provider sources until their newer implementations are published.

During the coordinated cutover, CI uses the pinned Core source candidate until the first release of the separated Core/Querying packages is available. Enabling publishing switches ordinary builds to the pinned published dependency version.

## Capability discovery and API migration

BulkCopy owns the row and file-loading contracts. Register row adapters with `ProviderRegistration.WithCapabilities(new BulkCopyCapability(provider))` and discover support using `ConnectionUrl.TryGetCapability<BulkCopyCapability>(out var capability)`. File loaders use `FileLoadCapability`. Existing `BulkCopy()` and `LoadFromFiles()` extensions remain available.

The former Core-owned contracts have moved to the BulkCopy assembly. Recompile applications and provider adapters against compatible Core and BulkCopy releases. Replace the former typed `BulkCopyProvider` property with generic capability discovery. The former Core-specific registry properties and type forwarder are removed.
