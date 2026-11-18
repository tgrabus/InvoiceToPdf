using HtmlToPdf.Tasks.Features.GetTaskStatus;
using HtmlToPdf.Tasks.Features.ProcessTask;
using HtmlToPdf.Tasks.Features.SubmitTask;
using HtmlToPdf.Tasks.Shared.UseCases;
using HtmlToPdf.Tasks.Domain;

namespace HtmlToPdf.Tasks.UnitTests.Shared.Fakes;

public sealed class FailingTaskStore : ITaskStatusStore, ISubmitTaskStore, IProcessTaskStore
{
    public HtmlToPdfTask? AttemptedTask { get; private set; }

    public Task UpdateTaskAsync(HtmlToPdfTask task, CancellationToken cancellationToken) =>
        throw new UnavailableException("submission_storage_unavailable", "Storage unavailable.");

    public Task<HtmlToPdfTask?> FindTaskAsync(
        TaskId taskId,
        CancellationToken cancellationToken) =>
        Task.FromResult<HtmlToPdfTask?>(null);

    public Task CreateTaskAsync(
        HtmlToPdfTask task,
        CancellationToken cancellationToken)
    {
        AttemptedTask = task;
        throw new UnavailableException("submission_storage_unavailable", "The pending task could not be retained.");
    }
}
