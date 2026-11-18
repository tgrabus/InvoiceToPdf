using HtmlToPdf.Tasks.Features.ProcessTask;
using HtmlToPdf.Tasks.Features.SubmitTask;
using HtmlToPdf.Tasks.Shared.UseCases;
using HtmlToPdf.Tasks.Domain;

namespace HtmlToPdf.Tasks.UnitTests.Shared.Fakes;

public sealed class FailingHtmlStore : ISubmitHtmlStore, IProcessHtmlStore
{
    public Task<Stream?> OpenReadAsync(
        TaskId taskId,
        CancellationToken cancellationToken) =>
        Task.FromResult<Stream?>(null);

    public Task StoreHtmlAsync(
        TaskId taskId,
        Stream htmlFileStream,
        CancellationToken cancellationToken) =>
        throw new UnavailableException("submission_storage_unavailable", "The submitted HTML document could not be retained.");
}
