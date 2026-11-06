using HtmlToPdf.Tasks.Shared.Results;

namespace HtmlToPdf.Tasks.Features.ProcessTask;

public interface ITaskConsumer
{
    Task ConsumeAsync(Func<QueueMessage, CancellationToken, Task<Result<Unit>>> handler, CancellationToken cancellationToken);
}
