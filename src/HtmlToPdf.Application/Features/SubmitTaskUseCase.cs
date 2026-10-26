using HtmlToPdf.Application.Common.Messaging;
using HtmlToPdf.Application.Common.Results;
using HtmlToPdf.Domain;

namespace HtmlToPdf.Application.Features;

public sealed record SubmitTask(Stream HtmlFileStream) : ICommand<SubmitTaskResponse>;

public sealed record SubmitTaskResponse(Guid TaskId, string Status);

public sealed class SubmitTaskUseCase : ICommandHandler<SubmitTask, SubmitTaskResponse>
{
    public const int MaximumHtmlSizeBytes = 1_000_000;

    private readonly IHtmlStore _htmlStore;
    private readonly ITaskStore _taskStore;
    private readonly ITaskQueue _taskQueue;
    private readonly TimeProvider _timeProvider;

    public SubmitTaskUseCase(
        IHtmlStore htmlStore,
        ITaskStore taskStore,
        ITaskQueue taskQueue,
        TimeProvider timeProvider)
    {
        _htmlStore = htmlStore;
        _taskStore = taskStore;
        _taskQueue = taskQueue;
        _timeProvider = timeProvider;
    }

    public async Task<Result<SubmitTaskResponse>> HandleAsync(
        SubmitTask command,
        CancellationToken cancellationToken)
    {
        var taskId = new TaskId();
        using var validatedStream = new ValidatingHtmlStream(
            command.HtmlFileStream,
            MaximumHtmlSizeBytes);

        try
        {
            await _htmlStore.StoreHtmlAsync(taskId, validatedStream, cancellationToken);
        }
        catch (EmptyHtmlDocumentException)
        {
            return Error.Validation(
                "empty_document",
                "The submitted HTML document must not be empty.");
        }
        catch (HtmlDocumentTooLargeException)
        {
            return Error.PayloadTooLarge(
                "document_too_large",
                "The submitted HTML document exceeds the maximum allowed size of 1 MB.");
        }
        catch (SubmissionStorageException)
        {
            return Error.Unavailable(
                "submission_storage_unavailable",
                "The submitted HTML document could not be retained.");
        }

        var task = HtmlToPdfTask.CreatePending(taskId, _timeProvider.GetUtcNow());

        try
        {
            await _taskStore.CreateTaskAsync(task, cancellationToken);
        }
        catch (SubmissionStorageException)
        {
            return Error.Unavailable(
                "submission_storage_unavailable",
                "The pending task could not be retained.");
        }

        try
        {
            await _taskQueue.EnqueueAsync(task, cancellationToken);
        }
        catch (TaskQueueException)
        {
            return Error.Unavailable(
                "processing_handover_failed",
                "The task could not be handed over for processing.");
        }

        return new SubmitTaskResponse(taskId.Value, task.Status.Name);
    }
}
