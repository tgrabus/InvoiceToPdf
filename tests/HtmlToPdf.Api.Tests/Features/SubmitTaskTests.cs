using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Azure.Data.Tables;
using Azure.Storage.Blobs;
using Azure.Storage.Queues;
using HtmlToPdf.Api.Tests.Common;
using HtmlToPdf.Application.Features;
using HtmlToPdf.Infrastructure;

namespace HtmlToPdf.Api.Tests.Features;

[Collection(ApiCollection.Name)]
public sealed class SubmitTaskTests(ApiFactory factory)
{
    private readonly HttpClient _client = factory.CreateHttpsClient();
    private readonly string _connectionString = factory.StorageConnectionString;

    [Fact]
    public async Task GivenValidInvoiceHtml_WhenSubmitted_ThenReturnPendingTask()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;

        var expectedDocumentBytes = File.ReadAllBytes(
            Path.Combine(AppContext.BaseDirectory, "TestData", "invoice.html"));
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/tasks")
        {
            Content = new ByteArrayContent(expectedDocumentBytes)
        };
        request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");

        // Act
        using var response = await _client.SendAsync(request, cancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
        var accepted = await response.Content.ReadFromJsonAsync<SubmitTaskResponse>(cancellationToken);
        Assert.NotNull(accepted);
        Assert.Equal("Pending", accepted.Status);
        Assert.Equal($"/api/tasks/{accepted.TaskId}", response.Headers.Location?.ToString());

        await AssertInputBlobAsync(accepted.TaskId.ToString("N"), expectedDocumentBytes, cancellationToken);
        await AssertTaskStatusAsync(accepted.TaskId.ToString("N"), "Pending", cancellationToken);
        await AssertQueuedAsync(accepted.TaskId.ToString("N"), cancellationToken);
    }

    public async Task AssertInputBlobAsync(string id, byte[] expected, CancellationToken ct)
    {
        var blob = new BlobServiceClient(_connectionString)
            .GetBlobContainerClient("inputs").GetBlobClient(id);
        var content = await blob.DownloadContentAsync(ct);
        Assert.Equal(expected, content.Value.Content.ToArray());
    }

    public async Task AssertTaskStatusAsync(string id, string status, CancellationToken ct)
    {
        var entity = await new TableServiceClient(_connectionString)
            .GetTableClient("tasks")
            .GetEntityAsync<TableEntity>(id, "task", cancellationToken: ct);
        Assert.Equal(status, entity.Value.GetString("Status"));
    }

    public async Task AssertQueuedAsync(string id, CancellationToken ct)
    {
        var queue = new QueueClient(_connectionString, DependencyInjection.AzureQueueTaskQueueName);
        var messages = (await queue.PeekMessagesAsync(maxMessages: 32, cancellationToken: ct)).Value;
        Assert.Contains(messages, m => m.Body.ToString() == id);
    }
}
