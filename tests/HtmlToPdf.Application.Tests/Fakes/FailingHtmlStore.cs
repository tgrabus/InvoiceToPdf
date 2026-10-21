using HtmlToPdf.Application.Features;
using HtmlToPdf.Domain;

namespace HtmlToPdf.Application.Tests.Fakes;

public sealed class FailingHtmlStore : IHtmlStore
{
    public Task<Stream?> OpenReadAsync(
        TaskId taskId,
        CancellationToken cancellationToken) =>
        Task.FromResult<Stream?>(null);

    public Task StoreHtmlAsync(
        TaskId taskId,
        Stream htmlFileStream,
        CancellationToken cancellationToken) =>
        throw new SubmissionStorageException("Storage unavailable.");
}
