using HtmlToPdf.Api.Common;
using HtmlToPdf.Application.Common.Messaging;
using HtmlToPdf.Application.Features;
using Microsoft.AspNetCore.Http.HttpResults;

namespace HtmlToPdf.Api.Endpoints;

public sealed class TasksEndpoints() : IEndpoint
{
    public void Map(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/tasks").WithTags("tasks");

        group.MapPost("/", SubmitTaskAsync)
            .WithName("SubmitTask")
            .WithSummary("Submits a new task for processing")
            .Accepts<Stream>("application/octet-stream")
            .Produces<SubmitTaskResponse>(StatusCodes.Status202Accepted)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status413PayloadTooLarge)
            .ProducesProblem(StatusCodes.Status503ServiceUnavailable);
    }

    private static async Task<Results<Accepted<SubmitTaskResponse>, ProblemHttpResult>> SubmitTaskAsync(
        HttpRequest request,
        ICommandBus commandBus,
        CancellationToken cancellationToken)
    {
        var command = new SubmitTask(request.Body);

        var result = await commandBus.SendAsync<SubmitTask, SubmitTaskResponse>(
            command,
            cancellationToken);

        return result.Match<Results<Accepted<SubmitTaskResponse>, ProblemHttpResult>>(
            accepted => TypedResults.Accepted(uri: $"/api/tasks/{accepted.TaskId}", value: accepted),
            error => error.ToProblem());
    }
}
