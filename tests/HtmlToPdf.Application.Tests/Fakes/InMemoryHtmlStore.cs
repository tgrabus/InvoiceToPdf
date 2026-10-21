using HtmlToPdf.Application.Features;
using HtmlToPdf.Domain;

namespace HtmlToPdf.Application.Tests.Fakes;

public sealed class InMemoryHtmlStore : IHtmlStore
{
    private readonly Dictionary<TaskId, byte[]> _documents = [];

    public Task<Stream?> OpenReadAsync(
        TaskId taskId,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Stream? document = _documents.TryGetValue(taskId, out var content)
            ? new MemoryStream(content, writable: false)
            : null;

        return Task.FromResult(document);
    }

    public async Task StoreHtmlAsync(
        TaskId taskId,
        Stream htmlFileStream,
        CancellationToken cancellationToken)
    {
        using var content = new MemoryStream();
        await htmlFileStream.CopyToAsync(content, cancellationToken);
        _documents.Add(taskId, content.ToArray());
    }
}
