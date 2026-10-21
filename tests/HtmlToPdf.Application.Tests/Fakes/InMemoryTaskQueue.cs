using HtmlToPdf.Application.Features;
using HtmlToPdf.Domain;

namespace HtmlToPdf.Application.Tests.Fakes;

public sealed class InMemoryTaskQueue : ITaskQueue
{
    public int EnqueueCount { get; private set; }

    public Task EnqueueAsync(HtmlToPdfTask task, CancellationToken cancellationToken)
    {
        EnqueueCount++;
        return Task.CompletedTask;
    }
}
