using HtmlToPdf.Tasks.Domain;

namespace HtmlToPdf.Tasks.Features.ProcessTask;

public interface IProcessHtmlStore
{
    Task<Stream?> OpenReadAsync(TaskId taskId, CancellationToken cancellationToken);
}
