using HtmlToPdf.Tasks.Domain;

namespace HtmlToPdf.Tasks.Features.SubmitTask;

public interface ITaskQueue
{
    Task EnqueueAsync(TaskId taskId, CancellationToken cancellationToken);
}
