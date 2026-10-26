using HtmlToPdf.Application.Features;
using HtmlToPdf.Domain;

namespace HtmlToPdf.Application.Tests.Fakes;

public sealed class InMemoryTaskStore : ITaskStore
{
    public HtmlToPdfTask? StoredTask { get; private set; }

    public Task<HtmlToPdfTask?> FindTaskAsync(
        TaskId taskId,
        CancellationToken cancellationToken) =>
        Task.FromResult(
            StoredTask?.TaskId == taskId
                ? StoredTask
                : null);

    public Task CreateTaskAsync(
        HtmlToPdfTask task,
        CancellationToken cancellationToken)
    {
        StoredTask = task;
        return Task.CompletedTask;
    }
}
