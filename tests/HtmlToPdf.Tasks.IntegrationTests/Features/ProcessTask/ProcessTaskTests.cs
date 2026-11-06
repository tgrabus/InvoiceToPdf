using Azure.Data.Tables;
using HtmlToPdf.Tasks.Domain;
using HtmlToPdf.Tasks.Infrastructure.TaskStorage;
using HtmlToPdf.Tasks.IntegrationTests.Shared.Fixtures;
using UglyToad.PdfPig;

namespace HtmlToPdf.Tasks.IntegrationTests.Features.ProcessTask;

[Trait("Category", "Integration")]
[Trait("Area", "Worker")]
public sealed class ProcessTaskTests(WorkerFixture fixture) : IClassFixture<WorkerFixture>
{
    [Fact]
    public async Task GivenQueuedInvoice_WhenWorkerProcessesTask_ThenStoresPdfAndAcknowledgesMessage()
    {
        // Arrange
        var cancellationToken = CancellationToken();
        var taskId = await SeedQueuedInvoiceAsync("invoice.html", cancellationToken);

        // Act
        fixture.StartHost();
        TaskEntity result = await WaitForTaskCompletionAsync(taskId, cancellationToken);

        // Assert
        Assert.Equal(HtmlToPdfTaskStatus.Succeeded, result.Status);
        Assert.Equal($"{taskId}.pdf", result.PdfBlobName);

        var storedPdf = await fixture.Storage.PdfContainer
            .GetBlobClient(result.PdfBlobName!)
            .DownloadContentAsync(cancellationToken);
        Assert.Equal("application/pdf", storedPdf.Value.Details.ContentType);
        using var document = PdfDocument.Open(storedPdf.Value.Content.ToArray());
        Assert.Single(document.GetPages());
    }

    private static CancellationToken CancellationToken()
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(60));
        var cancellationToken = timeout.Token;
        return cancellationToken;
    }

    private async Task<string> SeedQueuedInvoiceAsync(string htmlFile, CancellationToken cancellationToken)
    {
        var taskId = Guid.NewGuid().ToString("N");
        var acceptedAt = new DateTimeOffset(2026, 10, 28, 12, 0, 0, TimeSpan.Zero);

        await using var html = File.OpenRead(Path.Combine(AppContext.BaseDirectory, "TestData", htmlFile));
        await fixture.Storage.HtmlContainer.GetBlobClient(taskId).UploadAsync(html, cancellationToken);
        await fixture.Storage.TaskTable.AddEntityAsync(new TableEntity(taskId, "task")
        {
            ["AcceptedAt"] = acceptedAt,
            ["Status"] = "Pending"
        }, cancellationToken);
        await fixture.Storage.TaskQueue.SendMessageAsync(taskId, cancellationToken);

        return taskId;
    }

    private async Task<TaskEntity> WaitForTaskCompletionAsync(
        string taskId,
        CancellationToken cancellationToken)
    {
        while (true)
        {
            TaskEntity task = (await fixture.Storage.TaskTable.GetEntityAsync<TaskEntity>(
                taskId, "task", cancellationToken: cancellationToken)).Value;

            if (task.Status == HtmlToPdfTaskStatus.Succeeded)
            {
                return task;
            }

            await Task.Delay(TimeSpan.FromMilliseconds(100), cancellationToken);
        }
    }
}
