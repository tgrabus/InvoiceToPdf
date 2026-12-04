using HtmlToPdf.Tasks.Domain;

namespace HtmlToPdf.Tasks.Features.SubmitTask;

public interface ISubmitHtmlStore
{
    Task StoreHtmlAsync(
        TaskId taskId,
        Stream htmlFileStream,
        CancellationToken cancellationToken);
}
