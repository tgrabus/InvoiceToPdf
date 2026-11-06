using HtmlToPdf.Tasks.Domain;

namespace HtmlToPdf.Tasks.Features.SubmitTask;

public interface ISubmitTaskStore
{
    Task CreateTaskAsync(HtmlToPdfTask task, CancellationToken cancellationToken);
}
