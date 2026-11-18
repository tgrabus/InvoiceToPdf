using HtmlToPdf.Tasks.Features.ProcessTask;
using HtmlToPdf.Tasks.UnitTests.Shared.Fakes;
using HtmlToPdf.Tasks.Domain;
using HtmlToPdf.Tasks.Shared.Results;
using System.Net;
using HtmlToPdf.Tasks.Infrastructure.Renderer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HtmlToPdf.Tasks.UnitTests.Features.ProcessTask;

[Trait("Category", "Unit")]
[Trait("Category", "Acceptance")]
public sealed class ProcessTaskUseCaseTests
{
    private static readonly DateTimeOffset AcceptedAt = new(2026, 10, 28, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task GivenUnknownTask_WhenProcessed_ThenReturnsTaskNotFound()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var taskId = new TaskId();
        var taskStore = new InMemoryTaskStore();
        var htmlStore = new InMemoryHtmlStore();
        var renderer = new StubPdfRenderer("%PDF-rendered-invoice"u8.ToArray());
        var pdfStore = new InMemoryPdfStore();
        var useCase = new ProcessTaskUseCase(taskStore, htmlStore, renderer, pdfStore);
        var command = new ProcessTaskCommand(taskId.Value, AcceptedAt, AcceptedAt.AddMinutes(1), 1);

        // Act
        var result = await useCase.HandleAsync(command, cancellationToken);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(
            Error.NotFound("task_not_found", $"Task {taskId.Value} does not exist."),
            result.Error);
        Assert.Null(taskStore.StoredTask);
        Assert.Empty(pdfStore.StoredPdfs);
    }

    [Fact]
    public async Task GivenTaskWithoutHtml_WhenProcessed_ThenReturnsHtmlNotFound()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var taskId = new TaskId();
        var taskStore = new InMemoryTaskStore();
        var htmlStore = new InMemoryHtmlStore();
        var renderer = new StubPdfRenderer("%PDF-rendered-invoice"u8.ToArray());
        var pdfStore = new InMemoryPdfStore();
        await taskStore.CreateTaskAsync(HtmlToPdfTask.CreatePending(taskId, AcceptedAt), cancellationToken);
        var useCase = new ProcessTaskUseCase(taskStore, htmlStore, renderer, pdfStore);
        var command = new ProcessTaskCommand(taskId.Value, AcceptedAt, AcceptedAt.AddMinutes(1), 1);

        // Act
        var result = await useCase.HandleAsync(command, cancellationToken);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(Error.NotFound("html_not_found", "Accepted HTML does not exist."), result.Error);
        var savedTask = Assert.IsType<HtmlToPdfTask>(taskStore.StoredTask);
        Assert.Equal(HtmlToPdfTaskStatus.Processing, savedTask.Status);
        Assert.Null(savedTask.PdfBlobName);
        Assert.Empty(pdfStore.StoredPdfs);
    }

    [Fact]
    public async Task GivenPendingTask_WhenProcessed_ThenSavesSucceededTaskWithUploadedPdfReference()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var taskId = new TaskId();
        var task = HtmlToPdfTask.CreatePending(taskId, AcceptedAt);
        await using var html = new MemoryStream("<html><body>Invoice</body></html>"u8.ToArray());
        var taskStore = new InMemoryTaskStore();
        var htmlStore = new InMemoryHtmlStore();
        var renderer = new StubPdfRenderer("%PDF-rendered-invoice"u8.ToArray());
        var pdfStore = new InMemoryPdfStore();
        await taskStore.CreateTaskAsync(task, cancellationToken);
        await htmlStore.StoreHtmlAsync(taskId, html, cancellationToken);

        var useCase = new ProcessTaskUseCase(taskStore, htmlStore, renderer, pdfStore);
        var command = new ProcessTaskCommand(taskId.Value, AcceptedAt, AcceptedAt.AddMinutes(1), 1);

        // Act
        var result = await useCase.HandleAsync(command, cancellationToken);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(Unit.Value, result.Value);
        var savedTask = Assert.IsType<HtmlToPdfTask>(taskStore.StoredTask);
        Assert.Equal(HtmlToPdfTaskStatus.Succeeded, savedTask.Status);
        Assert.Equal(Assert.Single(pdfStore.StoredPdfs).Key, savedTask.PdfBlobName);
    }

    [Fact]
    public async Task GivenRendererRetriesExhausted_WhenProcessed_ThenNoPdfIsStoredAndTaskIsNotSucceeded()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var handler = new CountingHandler(_ => new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));
        await using var provider = CreateRendererProvider(handler);
        var (useCase, taskStore, pdfStore) = await CreateUseCaseAsync(
            provider.GetRequiredService<IPdfRenderer>(), cancellationToken);

        await Assert.ThrowsAsync<HttpRequestException>(() =>
            useCase.HandleAsync(CreateCommand(taskStore), cancellationToken));

        Assert.Equal(3, handler.SendCount);
        Assert.Empty(pdfStore.StoredPdfs);
        Assert.Equal(HtmlToPdfTaskStatus.Processing, taskStore.StoredTask!.Status);
    }

    [Fact]
    public async Task GivenRendererSucceedsAfterRetry_WhenProcessed_ThenStoresOnePdfAndSucceedsOnce()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var handler = new CountingHandler(count => count == 1
            ? new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
            : new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new ByteArrayContent("%PDF-rendered"u8.ToArray())
                {
                    Headers = { ContentType = new("application/pdf") }
                }
            });
        await using var provider = CreateRendererProvider(handler);
        var (useCase, taskStore, pdfStore) = await CreateUseCaseAsync(
            provider.GetRequiredService<IPdfRenderer>(), cancellationToken);

        var result = await useCase.HandleAsync(CreateCommand(taskStore), cancellationToken);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, handler.SendCount);
        var savedTask = Assert.IsType<HtmlToPdfTask>(taskStore.StoredTask);
        Assert.Equal(HtmlToPdfTaskStatus.Succeeded, savedTask.Status);
        Assert.Equal(Assert.Single(pdfStore.StoredPdfs).Key, savedTask.PdfBlobName);
    }

    private static ProcessTaskCommand CreateCommand(InMemoryTaskStore taskStore) =>
        new(taskStore.StoredTask!.TaskId.Value, AcceptedAt, AcceptedAt.AddMinutes(1), 1);

    private static async Task<(ProcessTaskUseCase UseCase, InMemoryTaskStore TaskStore, InMemoryPdfStore PdfStore)>
        CreateUseCaseAsync(IPdfRenderer renderer, CancellationToken cancellationToken)
    {
        var taskId = new TaskId();
        var taskStore = new InMemoryTaskStore();
        var htmlStore = new InMemoryHtmlStore();
        var pdfStore = new InMemoryPdfStore();
        await taskStore.CreateTaskAsync(HtmlToPdfTask.CreatePending(taskId, AcceptedAt), cancellationToken);
        await htmlStore.StoreHtmlAsync(taskId, new MemoryStream("<p>Invoice</p>"u8.ToArray()), cancellationToken);
        return (new ProcessTaskUseCase(taskStore, htmlStore, renderer, pdfStore), taskStore, pdfStore);
    }

    private static ServiceProvider CreateRendererProvider(CountingHandler handler)
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Renderer:BaseAddress"] = "http://renderer.test",
            ["Renderer:RetryDelay"] = "00:00:00"
        }).Build();
        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddRendererClient();
        services.AddHttpClient(Tasks.Infrastructure.Renderer.DependencyInjection.Name).ConfigurePrimaryHttpMessageHandler(() => handler);
        return services.BuildServiceProvider();
    }

    private sealed class CountingHandler(Func<int, HttpResponseMessage> respond) : HttpMessageHandler
    {
        public int SendCount { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(respond(++SendCount));
    }
}
