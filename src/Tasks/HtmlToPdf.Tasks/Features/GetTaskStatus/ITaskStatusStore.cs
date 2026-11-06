using HtmlToPdf.Tasks.Domain;

namespace HtmlToPdf.Tasks.Features.GetTaskStatus;

public interface ITaskStatusStore
{
    Task<HtmlToPdfTask?> FindTaskAsync(TaskId taskId, CancellationToken cancellationToken);
}
