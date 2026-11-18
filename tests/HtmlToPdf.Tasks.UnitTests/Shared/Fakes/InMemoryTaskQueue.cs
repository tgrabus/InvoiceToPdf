using HtmlToPdf.Tasks.Features.SubmitTask;
using HtmlToPdf.Tasks.Domain;

namespace HtmlToPdf.Tasks.UnitTests.Shared.Fakes;

public sealed class InMemoryTaskQueue : ITaskQueue
{
    public int EnqueueCount { get; private set; }

    public Task EnqueueAsync(TaskId taskId, CancellationToken cancellationToken)
    {
        EnqueueCount++;
        return Task.CompletedTask;
    }
}
