using HtmlToPdf.Tasks.Features.ProcessTask;
using UglyToad.PdfPig.Writer;

namespace HtmlToPdf.Tasks.IntegrationTests.Shared.Fixtures;

internal sealed class FakePdfRenderer : IPdfRenderer
{
    public Task<byte[]> RenderAsync(Stream html, CancellationToken cancellationToken)
    {
        var builder = new PdfDocumentBuilder();
        builder.AddPage(595, 842);
        return Task.FromResult(builder.Build());
    }
}
