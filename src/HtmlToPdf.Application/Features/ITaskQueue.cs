using HtmlToPdf.Domain;

namespace HtmlToPdf.Application.Features;

public interface ITaskQueue
{
    Task EnqueueAsync(HtmlToPdfTask task, CancellationToken cancellationToken);
}
