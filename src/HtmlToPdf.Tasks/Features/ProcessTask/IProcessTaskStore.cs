using HtmlToPdf.Tasks.Domain;

namespace HtmlToPdf.Tasks.Features.ProcessTask;

public interface IProcessTaskStore
{
    Task<HtmlToPdfTask?> FindTaskAsync(TaskId taskId, CancellationToken cancellationToken);

    Task UpdateTaskAsync(HtmlToPdfTask task, CancellationToken cancellationToken);
}
