using HtmlToPdf.Application.Features;
using HtmlToPdf.Domain;

namespace HtmlToPdf.Application.Tests.Fakes;

public sealed class UnavailableTaskQueue : ITaskQueue
{
    public int EnqueueCount { get; private set; }

    public Task EnqueueAsync(HtmlToPdfTask task, CancellationToken cancellationToken)
    {
        return Task.FromException(new InvalidOperationException("The queue is unavailable."));
    }
}
