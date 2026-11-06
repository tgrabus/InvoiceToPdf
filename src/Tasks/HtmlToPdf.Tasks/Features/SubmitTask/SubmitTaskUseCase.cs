using HtmlToPdf.Tasks.Shared.Results;
using HtmlToPdf.Tasks.Shared.UseCases;
using HtmlToPdf.Tasks.Domain;

namespace HtmlToPdf.Tasks.Features.SubmitTask;

public sealed record SubmitTaskCommand(Stream HtmlFileStream);

public sealed record SubmitTaskResponse(Guid TaskId, string Status);

public sealed class SubmitTaskUseCase : IUseCase<SubmitTaskCommand, SubmitTaskResponse>
{
    public const int MaximumHtmlSizeBytes = 1_000_000;

    private readonly ISubmitHtmlStore _htmlStore;
    private readonly ISubmitTaskStore _taskStore;
    private readonly ITaskQueue _taskQueue;
    private readonly TimeProvider _timeProvider;

    public SubmitTaskUseCase(
        ISubmitHtmlStore htmlStore,
        ISubmitTaskStore taskStore,
        ITaskQueue taskQueue,
        TimeProvider timeProvider)
    {
        _htmlStore = htmlStore;
        _taskStore = taskStore;
        _taskQueue = taskQueue;
        _timeProvider = timeProvider;
    }

    public async Task<Result<SubmitTaskResponse>> HandleAsync(
        SubmitTaskCommand command,
        CancellationToken cancellationToken)
    {
        var taskId = new TaskId();
        using var validatedStream = new ValidatingHtmlStream(
            command.HtmlFileStream,
            MaximumHtmlSizeBytes);

        await _htmlStore.StoreHtmlAsync(taskId, validatedStream, cancellationToken);

        var task = HtmlToPdfTask.CreatePending(taskId, _timeProvider.GetUtcNow());

        await _taskStore.CreateTaskAsync(task, cancellationToken);
        await _taskQueue.EnqueueAsync(taskId, cancellationToken);

        return new SubmitTaskResponse(taskId.Value, task.Status.Name);
    }
}
