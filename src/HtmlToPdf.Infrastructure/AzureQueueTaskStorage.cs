using HtmlToPdf.Application.Features;
using HtmlToPdf.Domain;

namespace HtmlToPdf.Infrastructure;

public sealed class AzureQueueTaskStorage : ITaskQueue
{
    public Task EnqueueAsync(HtmlToPdfTask task, CancellationToken cancellationToken) => throw new NotImplementedException();
}
