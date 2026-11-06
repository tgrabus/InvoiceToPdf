using Azure.Data.Tables;
using Azure.Storage.Blobs;
using Azure.Storage.Queues;
using HtmlToPdf.ServiceDefaults;
using Testcontainers.Azurite;

namespace HtmlToPdf.Tasks.IntegrationTests.Shared.Fixtures;

public sealed class AzuriteFixture : IAsyncLifetime
{
    private readonly AzuriteContainer _container = new AzuriteBuilder(
        "mcr.microsoft.com/azure-storage/azurite:latest")
        .WithCommand("--skipApiVersionCheck")
        .Build();

    public string ConnectionString => _container.GetConnectionString();

    public BlobContainerClient HtmlContainer { get; private set; } = default!;

    public BlobContainerClient PdfContainer { get; private set; } = default!;

    public QueueClient TaskQueue { get; private set; } = default!;

    public TableClient TaskTable { get; private set; } = default!;

    public ValueTask InitializeAsync() => InitializeAsync(CancellationToken.None);

    internal async ValueTask InitializeAsync(CancellationToken cancellationToken)
    {
        await _container.StartAsync(cancellationToken);

        var blobs = new BlobServiceClient(ConnectionString);
        HtmlContainer = blobs.GetBlobContainerClient(StorageConnectionNames.HtmlContainer);
        PdfContainer = blobs.GetBlobContainerClient(StorageConnectionNames.PdfContainer);
        TaskQueue = new QueueServiceClient(ConnectionString)
            .GetQueueClient(StorageConnectionNames.TaskQueue);
        TaskTable = new TableServiceClient(ConnectionString)
            .GetTableClient(StorageConnectionNames.TaskTable);

        await HtmlContainer.CreateIfNotExistsAsync(cancellationToken: cancellationToken);
        await PdfContainer.CreateIfNotExistsAsync(cancellationToken: cancellationToken);
        await TaskQueue.CreateIfNotExistsAsync(cancellationToken: cancellationToken);
        await TaskTable.CreateIfNotExistsAsync(cancellationToken);
    }

    public ValueTask DisposeAsync() => _container.DisposeAsync();
}
