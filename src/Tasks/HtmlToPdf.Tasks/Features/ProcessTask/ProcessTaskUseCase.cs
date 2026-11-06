using HtmlToPdf.Tasks.Shared.Results;
using HtmlToPdf.Tasks.Shared.UseCases;
using HtmlToPdf.Tasks.Domain;

namespace HtmlToPdf.Tasks.Features.ProcessTask;

public record ProcessTaskCommand(
    Guid TaskId,
    DateTimeOffset AcceptedAt,
    DateTimeOffset ReceivedAt,
    int AttemptCount);

public sealed class ProcessTaskUseCase(
    IProcessTaskStore taskStore,
    IProcessHtmlStore htmlStore,
    IPdfRenderer renderer,
    IPdfStore pdfStore) : IUseCase<ProcessTaskCommand>
{
    public async Task<Result<Unit>> HandleAsync(ProcessTaskCommand command, CancellationToken cancellationToken)
    {
        var taskId = new TaskId(command.TaskId);

        var task = await taskStore.FindTaskAsync(taskId, cancellationToken);

        if (task is null)
        {
            return Error.NotFound("task_not_found", $"Task {taskId.Value} does not exist.");
        }

        task.MarkProcessing();

        await taskStore.UpdateTaskAsync(task, cancellationToken);

        await using var html = await htmlStore.OpenReadAsync(taskId, cancellationToken);

        if (html is null)
        {
            return Error.NotFound("html_not_found", "Accepted HTML does not exist.");
        }

        var pdf = await renderer.RenderAsync(html, cancellationToken);

        var pdfBlobName = await pdfStore.StoreAsync(taskId, pdf, cancellationToken);

        task.MarkSucceeded(pdfBlobName);

        await taskStore.UpdateTaskAsync(task, cancellationToken);

        return Unit.Value;
    }
}
