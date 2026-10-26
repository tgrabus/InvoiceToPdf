using HtmlToPdf.Application.Features;
using HtmlToPdf.Domain;

namespace HtmlToPdf.Application.Tests.Fakes;

public sealed class FailingTaskStore : ITaskStore
{
    public HtmlToPdfTask? AttemptedTask { get; private set; }

    public Task<HtmlToPdfTask?> FindTaskAsync(
        TaskId taskId,
        CancellationToken cancellationToken) =>
        Task.FromResult<HtmlToPdfTask?>(null);

    public Task CreateTaskAsync(
        HtmlToPdfTask task,
        CancellationToken cancellationToken)
    {
        AttemptedTask = task;
        throw new SubmissionStorageException("Storage unavailable.");
    }
}
