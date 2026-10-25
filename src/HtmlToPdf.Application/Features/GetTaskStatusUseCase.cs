using HtmlToPdf.Application.Common.Messaging;
using HtmlToPdf.Application.Common.Results;
using HtmlToPdf.Domain;

namespace HtmlToPdf.Application.Features;

public sealed record GetTaskStatus(TaskId TaskId) : IQuery<GetTaskStatusResponse>;

public sealed record GetTaskStatusResponse(Guid TaskId, string Status);

public sealed class GetTaskStatusUseCase(ITaskStore taskStore)
    : IQueryHandler<GetTaskStatus, GetTaskStatusResponse>
{
    public async Task<Result<GetTaskStatusResponse>> HandleAsync(
        GetTaskStatus query,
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
