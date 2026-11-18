using HtmlToPdf.Tasks.Shared.Results;
using HtmlToPdf.Tasks.Shared.UseCases;
using HtmlToPdf.Tasks.Features.SubmitTask;
using HtmlToPdf.Tasks.UnitTests.Shared.Fakes;

namespace HtmlToPdf.Tasks.UnitTests.Features.SubmitTask;

[Trait("Category", "Unit")]
[Trait("Category", "Acceptance")]
public sealed partial class SubmitTaskAcceptanceTests
{
    private static readonly DateTimeOffset AcceptedAt =
        new(2026, 10, 19, 0, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task GivenTypicalInvoice_WhenSubmitted_ThenReturnsTaskReferenceAndPendingTask()
    {
        // Arrange
        var documentBytes = SubmitTaskTestData.TypicalInvoiceDocument();
        await using var document = new MemoryStream(documentBytes);
        var htmlStore = new InMemoryHtmlStore();
        var taskStore = new InMemoryTaskStore();
        var taskQueue = new InMemoryTaskQueue();
        var useCase = CreateUseCase(htmlStore, taskStore, taskQueue);

        // Act
        var result = await useCase.HandleAsync(
            new SubmitTaskCommand(document),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("Pending", result.Value.Status);
    }

    [Fact]
    public async Task GivenMaximumSizeDocument_WhenSubmitted_ThenReturnsPendingTask()
    {
        // Arrange
        var documentBytes = SubmitTaskTestData.DocumentOfSize(SubmitTaskUseCase.MaximumHtmlSizeBytes);
        using var document = new MemoryStream(documentBytes);
        var htmlStore = new InMemoryHtmlStore();
        var taskStore = new InMemoryTaskStore();
        var taskQueue = new InMemoryTaskQueue();
        var useCase = CreateUseCase(htmlStore, taskStore, taskQueue);

        // Act
        var result = await useCase.HandleAsync(
            new SubmitTaskCommand(document),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("Pending", result.Value.Status);
    }

    [Theory]
    [InlineData(new byte[0])]
    public async Task GivenEmptyDocument_WhenSubmitted_ThenIsRejected(byte[] documentBytes)
    {
        // Arrange
        using var document = new MemoryStream(documentBytes);
        var htmlStore = new InMemoryHtmlStore();
        var taskStore = new InMemoryTaskStore();
        var taskQueue = new InMemoryTaskQueue();
        var useCase = CreateUseCase(htmlStore, taskStore, taskQueue);

        // Act
        var result = await useCase.HandleAsync(
            new SubmitTaskCommand(document),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("empty_document", result.Error.Code);
        Assert.Equal(ErrorKind.Validation, result.Error.Kind);
    }

    [Fact]
    public async Task GivenDocumentOneByteOverMaximum_WhenSubmitted_ThenIsRejected()
    {
        // Arrange
        var documentBytes = SubmitTaskTestData.DocumentOfSize(
            SubmitTaskUseCase.MaximumHtmlSizeBytes + 1);
        using var document = new MemoryStream(documentBytes);
        var htmlStore = new InMemoryHtmlStore();
        var taskStore = new InMemoryTaskStore();
        var taskQueue = new InMemoryTaskQueue();
        var useCase = CreateUseCase(htmlStore, taskStore, taskQueue);

        // Act
        var result = await useCase.HandleAsync(
            new SubmitTaskCommand(document),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("document_too_large", result.Error.Code);
        Assert.Equal(ErrorKind.PayloadTooLarge, result.Error.Kind);
    }

    [Fact]
    public async Task GivenHtmlStorageFails_WhenDocumentIsSubmitted_ThenIsNotAccepted()
    {
        // Arrange
        using var document = new MemoryStream(SubmitTaskTestData.TypicalInvoiceDocument());
        var htmlStore = new FailingHtmlStore();
        var taskStore = new InMemoryTaskStore();
        var taskQueue = new InMemoryTaskQueue();
        var useCase = CreateUseCase(htmlStore, taskStore, taskQueue);

        // Act
        var result = await useCase.HandleAsync(
            new SubmitTaskCommand(document),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("submission_storage_unavailable", result.Error.Code);
        Assert.Equal("The submitted HTML document could not be retained.", result.Error.Message);
    }

    [Fact]
    public async Task GivenTaskStorageFails_WhenDocumentIsSubmitted_ThenIsNotAccepted()
    {
        // Arrange
        var documentBytes = SubmitTaskTestData.TypicalInvoiceDocument();
        using var document = new MemoryStream(documentBytes);
        var htmlStore = new InMemoryHtmlStore();
        var taskStore = new FailingTaskStore();
        var taskQueue = new InMemoryTaskQueue();
        var useCase = CreateUseCase(htmlStore, taskStore, taskQueue);

        // Act
        var result = await useCase.HandleAsync(
            new SubmitTaskCommand(document),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("submission_storage_unavailable", result.Error.Code);
        Assert.Equal("The pending task could not be retained.", result.Error.Message);
    }

    [Fact]
    public async Task GivenQueueHandoverFails_WhenDocumentIsSubmitted_ThenIsNotAccepted()
    {
        // Arrange
        var documentBytes = SubmitTaskTestData.TypicalInvoiceDocument();
        using var document = new MemoryStream(documentBytes);
        var htmlStore = new InMemoryHtmlStore();
        var taskStore = new InMemoryTaskStore();
        var taskQueue = new UnavailableTaskQueue();
        var useCase = CreateUseCase(htmlStore, taskStore, taskQueue);

        // Act
        var result = await useCase.HandleAsync(
            new SubmitTaskCommand(document),
            CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("processing_handover_failed", result.Error.Code);
        Assert.Equal("The task could not be handed over for processing.", result.Error.Message);
    }

    private static IUseCase<SubmitTaskCommand, SubmitTaskResponse> CreateUseCase(
        ISubmitHtmlStore htmlStore,
        ISubmitTaskStore taskStore,
        ITaskQueue taskQueue) =>
        new ExceptionHandlingUseCaseDecorator<SubmitTaskCommand, SubmitTaskResponse>(
            new SubmitTaskUseCase(htmlStore, taskStore, taskQueue, new FixedTimeProvider(AcceptedAt)));
}

internal static class SubmitTaskTestData
{
    public static byte[] TypicalInvoiceDocument() =>
        File.ReadAllBytes(
            Path.Combine(AppContext.BaseDirectory, "TestData", "invoice.html"));

    public static byte[] DocumentOfSize(int size) => new byte[size];
}
