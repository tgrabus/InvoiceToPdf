using HtmlToPdf.Tasks.Shared.Results;
using HtmlToPdf.Tasks.Shared.UseCases;
using HtmlToPdf.Tasks.Domain;

namespace HtmlToPdf.Tasks.Features.GetTaskStatus;

public sealed record GetTaskStatusQuery(TaskId TaskId);

public sealed record GetTaskStatusResponse(Guid TaskId, string Status);

public sealed class GetTaskStatusUseCase(ITaskStatusStore taskStore)
    : IUseCase<GetTaskStatusQuery, GetTaskStatusResponse>
{
    public async Task<Result<GetTaskStatusResponse>> HandleAsync(
        GetTaskStatusQuery query,
        CancellationToken cancellationToken)
    {
        var task = await taskStore.FindTaskAsync(query.TaskId, cancellationToken);

        if (task is null)
        {
            return Error.NotFound("task_not_found", "No task exists with the requested ID.");
        }

        return new GetTaskStatusResponse(task.TaskId.Value, task.Status.Name);
    }
}
