using HtmlToPdf.Tasks.Features.GetTaskStatus;
using HtmlToPdf.Tasks.Features.ProcessTask;
using HtmlToPdf.Tasks.Features.SubmitTask;
using HtmlToPdf.Tasks.Domain;

namespace HtmlToPdf.Tasks.UnitTests.Shared.Fakes;

public sealed class InMemoryTaskStore : ITaskStatusStore, ISubmitTaskStore, IProcessTaskStore
{
    public HtmlToPdfTask? StoredTask { get; private set; }

    public Task<HtmlToPdfTask?> FindTaskAsync(
        TaskId taskId,
        CancellationToken cancellationToken) =>
        Task.FromResult(
            StoredTask is { } task && task.TaskId == taskId
                ? Copy(task)
                : null);

    public Task UpdateTaskAsync(HtmlToPdfTask task, CancellationToken cancellationToken)
    {
        StoredTask = Copy(task);
        return Task.CompletedTask;
    }

    public Task CreateTaskAsync(
        HtmlToPdfTask task,
        CancellationToken cancellationToken)
    {
        StoredTask = Copy(task);
        return Task.CompletedTask;
    }

    // Copy on read and write so unsaved changes cannot alter the stored record.
    private static HtmlToPdfTask Copy(HtmlToPdfTask task) =>
        new(task.TaskId, task.AcceptedAt, task.Status, task.PdfBlobName);
}
