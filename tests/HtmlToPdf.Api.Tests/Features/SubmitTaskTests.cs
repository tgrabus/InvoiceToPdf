using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Azure.Data.Tables;
using Azure.Storage.Blobs;
using HtmlToPdf.Api.Tests.Common;
using HtmlToPdf.Application.Features;
using HtmlToPdf.Infrastructure;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;

namespace HtmlToPdf.Api.Tests.Features;

public sealed class SubmitTaskTests : IClassFixture<AzuriteFixture>, IDisposable
{
    private readonly HttpClient _client;
    private readonly string _connectionString;
    private readonly WebApplicationFactory<Program> _factory;

    public SubmitTaskTests(AzuriteFixture azurite)
    {
        _connectionString = azurite.ConnectionString;
        _factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseSetting(
                    $"ConnectionStrings:{DependencyInjection.AzureBlobHtmlStoreContainerName}",
                    azurite.ConnectionString);
                builder.UseSetting(
                    $"ConnectionStrings:{DependencyInjection.AzureTableTaskTableName}",
                    azurite.ConnectionString);

                builder.ConfigureTestServices(services =>
                {
                    TestAuthentication.Register(services);
                });
            });

        _client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost")
        });
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    [Fact]
    public async Task SubmitTaskEndpoint_PersistsHtmlAndPendingTaskToAzureStorage()
    {
        var cancellationToken = TestContext.Current.CancellationToken;

        var documentBytes = File.ReadAllBytes(
            Path.Combine(AppContext.BaseDirectory, "TestData", "invoice.html"));
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/tasks")
        {
            Content = new ByteArrayContent(documentBytes)
        };
        request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");

        using var response = await _client.SendAsync(request, cancellationToken);

        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
        var accepted = await response.Content.ReadFromJsonAsync<SubmitTaskResponse>(cancellationToken);
        Assert.NotNull(accepted);
        Assert.NotEqual(Guid.Empty, accepted.TaskId);
        Assert.Equal("Pending", accepted.Status);
        Assert.Equal($"/api/tasks/{accepted.TaskId}", response.Headers.Location?.ToString());

        var freshBlobService = new BlobServiceClient(_connectionString);
        var blob = freshBlobService
            .GetBlobContainerClient("inputs")
            .GetBlobClient(accepted.TaskId.ToString("N"));
        var retainedDocument = await blob.DownloadContentAsync(cancellationToken);
        Assert.Equal(documentBytes, retainedDocument.Value.Content.ToArray());

        var freshTableService = new TableServiceClient(_connectionString);
        var taskEntity = await freshTableService
            .GetTableClient("tasks")
            .GetEntityAsync<TableEntity>(
                accepted.TaskId.ToString("N"),
                "task",
                cancellationToken: cancellationToken);
        Assert.Equal("Pending", (string)taskEntity.Value["Status"]);
    }
}
