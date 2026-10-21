using HtmlToPdf.Domain;

namespace HtmlToPdf.Application.Features;

public interface ITaskStore
{
    Task<HtmlToPdfTask?> FindTaskAsync(TaskId taskId, CancellationToken cancellationToken);

    Task StoreTaskAsync(HtmlToPdfTask task, CancellationToken cancellationToken);
}
