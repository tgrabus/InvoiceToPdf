using HtmlToPdf.Tasks.Features.ProcessTask;

namespace HtmlToPdf.Tasks.UnitTests.Shared.Fakes;

public sealed class StubPdfRenderer(byte[] pdf) : IPdfRenderer
{
    public Task<byte[]> RenderAsync(Stream html, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(pdf);
    }
}
