using HtmlToPdf.Tasks.Shared.Http;
using HtmlToPdf.Tasks.Domain;
using HtmlToPdf.Tasks.Shared.Results;
using HtmlToPdf.Tasks.Shared.UseCases;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;

namespace HtmlToPdf.Tasks.Features.GetTaskStatus;

internal static class GetTaskStatusEndpoint
{
    public static void Map(RouteGroupBuilder group)
    {
        group.MapGet("/{taskId}", GetTaskStatusAsync)
            .WithName("GetTaskStatusQuery")
            .WithSummary("Gets the current recorded status of a task")
            .Produces<GetTaskStatusResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);
    }

    private static async Task<Results<Ok<GetTaskStatusResponse>, ProblemHttpResult>> GetTaskStatusAsync(
        Guid taskId,
        IUseCase<GetTaskStatusQuery, GetTaskStatusResponse> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new GetTaskStatusQuery(new TaskId(taskId)), cancellationToken);

        return result.Match<Results<Ok<GetTaskStatusResponse>, ProblemHttpResult>>(
            response => TypedResults.Ok(response),
            error => error.ToProblem());
    }
}
