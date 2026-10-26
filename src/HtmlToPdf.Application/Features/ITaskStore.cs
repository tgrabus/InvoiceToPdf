using HtmlToPdf.Domain;

namespace HtmlToPdf.Application.Features;

public interface ITaskStore
{
    Task<HtmlToPdfTask?> FindTaskAsync(TaskId taskId, CancellationToken cancellationToken);

    Task CreateTaskAsync(HtmlToPdfTask task, CancellationToken cancellationToken);
}
