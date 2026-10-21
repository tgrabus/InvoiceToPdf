using Azure.Data.Tables;
using Azure.Storage.Blobs;
using Azure.Storage.Queues;
using HtmlToPdf.Infrastructure;
using Testcontainers.Azurite;

namespace HtmlToPdf.Api.Tests.Common;

public sealed class AzuriteFixture : IAsyncLifetime
{
    private readonly AzuriteContainer _container = new AzuriteBuilder(
        "mcr.microsoft.com/azure-storage/azurite:latest")
        .WithCommand("--skipApiVersionCheck")
        .Build();

    public string ConnectionString => _container.GetConnectionString();

    public async ValueTask InitializeAsync()
    {
        await _container.StartAsync();

        await new BlobServiceClient(ConnectionString)
            .GetBlobContainerClient(DependencyInjection.AzureBlobHtmlStoreContainerName)
            .CreateIfNotExistsAsync();

        await new QueueServiceClient(ConnectionString)
            .GetQueueClient(DependencyInjection.AzureQueueTaskQueueName)
            .CreateIfNotExistsAsync();

        await new TableServiceClient(ConnectionString)
            .GetTableClient(DependencyInjection.AzureTableTaskTableName)
            .CreateIfNotExistsAsync();
    }

    public ValueTask DisposeAsync() => _container.DisposeAsync();
}
