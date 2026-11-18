using HtmlToPdf.Tasks.Features.SubmitTask;
using HtmlToPdf.Tasks.Shared.UseCases;
using HtmlToPdf.Tasks.Domain;

namespace HtmlToPdf.Tasks.UnitTests.Shared.Fakes;

public sealed class UnavailableTaskQueue : ITaskQueue
{
    public int EnqueueCount { get; private set; }

    public Task EnqueueAsync(TaskId taskId, CancellationToken cancellationToken)
    {
        EnqueueCount++;
        return Task.FromException(new UnavailableException("processing_handover_failed", "The task could not be handed over for processing."));
    }
}
