using HtmlToPdf.Tasks.Features.ProcessTask;
using HtmlToPdf.Tasks.Domain;

namespace HtmlToPdf.Tasks.UnitTests.Shared.Fakes;

public sealed class InMemoryPdfStore : IPdfStore
{
    public Dictionary<string, byte[]> StoredPdfs { get; } = [];

    public Task<string> StoreAsync(TaskId taskId, byte[] pdf, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var blobName = $"{taskId.Value:N}.pdf";
        StoredPdfs.Add(blobName, pdf.ToArray());
        return Task.FromResult(blobName);
    }
}
