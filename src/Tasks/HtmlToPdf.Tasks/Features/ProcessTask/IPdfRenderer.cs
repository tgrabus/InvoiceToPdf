namespace HtmlToPdf.Tasks.Features.ProcessTask;

public interface IPdfRenderer
{
    Task<byte[]> RenderAsync(Stream html, CancellationToken cancellationToken);
}
