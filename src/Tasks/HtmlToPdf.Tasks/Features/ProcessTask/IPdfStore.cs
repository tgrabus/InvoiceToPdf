using HtmlToPdf.Tasks.Domain;

namespace HtmlToPdf.Tasks.Features.ProcessTask;

public interface IPdfStore
{
    Task<string> StoreAsync(TaskId taskId, byte[] pdf, CancellationToken cancellationToken);
}
