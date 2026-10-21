using HtmlToPdf.Domain;

namespace HtmlToPdf.Application.Features;

public interface IHtmlStore
{
    Task<Stream?> OpenReadAsync(TaskId taskId, CancellationToken cancellationToken);

    Task StoreHtmlAsync(
        TaskId taskId,
        Stream htmlFileStream,
        CancellationToken cancellationToken);
}
