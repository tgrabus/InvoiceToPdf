using HtmlToPdf.Application.Features;
using HtmlToPdf.Domain;

namespace HtmlToPdf.Application.Tests.Fakes;

public sealed class UnavailableTaskQueue : ITaskQueue
{
    public int EnqueueCount { get; private set; }

    public Task EnqueueAsync(HtmlToPdfTask task, CancellationToken cancellationToken)
    {
        EnqueueCount++;
        return Task.FromException(new TaskQueueException("The queue is unavailable."));
    }
}
