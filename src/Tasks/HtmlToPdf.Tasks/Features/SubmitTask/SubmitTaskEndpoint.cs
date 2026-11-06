using HtmlToPdf.Tasks.Shared.Http;
using HtmlToPdf.Tasks.Shared.UseCases;
using Microsoft.AspNetCore.Http.HttpResults;

namespace HtmlToPdf.Tasks.Features.SubmitTask;

internal static class SubmitTaskEndpoint
{
    public static void Map(RouteGroupBuilder group)
    {
        group.MapPost("/", SubmitTaskAsync)
            .WithName("SubmitTaskCommand")
            .WithSummary("Submits a new task for processing")
            .Accepts<Stream>("application/octet-stream")
            .Produces<SubmitTaskResponse>(StatusCodes.Status202Accepted)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status413PayloadTooLarge)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);
    }

    private static async Task<Results<Accepted<SubmitTaskResponse>, ProblemHttpResult>> SubmitTaskAsync(
        HttpRequest request,
        IUseCase<SubmitTaskCommand, SubmitTaskResponse> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.HandleAsync(new SubmitTaskCommand(request.Body), cancellationToken);

        return result.Match<Results<Accepted<SubmitTaskResponse>, ProblemHttpResult>>(
            accepted => TypedResults.Accepted(uri: $"/api/tasks/{accepted.TaskId}", value: accepted),
            error => error.ToProblem());
    }
}
