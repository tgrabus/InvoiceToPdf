using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Azure.Data.Tables;
using HtmlToPdf.Tasks.IntegrationTests.Shared.Fixtures;
using HtmlToPdf.Tasks.Features.SubmitTask;

namespace HtmlToPdf.Tasks.IntegrationTests.Features.SubmitTask;

[Collection(ApiCollection.Name)]
[Trait("Category", "Integration")]
[Trait("Area", "Api")]
public sealed class SubmitTaskCommandTests(ApiFixture fixture)
{
    private readonly HttpClient _client = fixture.CreateHttpsClient();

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

    private async Task AssertInputBlobAsync(string id, byte[] expected, CancellationToken ct)
    {
        var blob = fixture.Storage.HtmlContainer.GetBlobClient(id);
        var content = await blob.DownloadContentAsync(ct);
        Assert.Equal(expected, content.Value.Content.ToArray());
    }

    private async Task AssertTaskStatusAsync(string id, string status, CancellationToken ct)
    {
        var entity = await fixture.Storage.TaskTable
            .GetEntityAsync<TableEntity>(id, "task", cancellationToken: ct);
        Assert.Equal(status, entity.Value.GetString("Status"));
    }

    private async Task AssertQueuedAsync(string id, CancellationToken ct)
    {
        var messages = (await fixture.Storage.TaskQueue.PeekMessagesAsync(maxMessages: 32, cancellationToken: ct)).Value;
        Assert.Contains(messages, m => m.Body.ToString() == id);
    }
}
