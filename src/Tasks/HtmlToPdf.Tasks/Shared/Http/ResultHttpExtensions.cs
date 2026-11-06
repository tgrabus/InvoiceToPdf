using HtmlToPdf.Tasks.Shared.Results;
using Microsoft.AspNetCore.Http.HttpResults;

namespace HtmlToPdf.Tasks.Shared.Http;

internal static class ResultHttpExtensions
{
    public static ProblemHttpResult ToProblem(this Error error) => error.Kind switch
    {
        ErrorKind.Validation => TypedResults.Problem(
            title: "Validation failed",
            detail: error.Message,
            statusCode: StatusCodes.Status400BadRequest,
            extensions: new Dictionary<string, object?> { ["errorCode"] = error.Code }),

        ErrorKind.NotFound => TypedResults.Problem(
            title: "Resource not found",
            detail: error.Message,
            statusCode: StatusCodes.Status404NotFound,
            extensions: new Dictionary<string, object?> { ["errorCode"] = error.Code }),

        ErrorKind.PayloadTooLarge => TypedResults.Problem(
            title: "Invalid request",
            detail: error.Message,
            statusCode: StatusCodes.Status413PayloadTooLarge,
            extensions: new Dictionary<string, object?> { ["errorCode"] = error.Code }),

        ErrorKind.Unavailable => TypedResults.Problem(
            title: "Service unavailable",
            detail: error.Message,
            statusCode: StatusCodes.Status503ServiceUnavailable,
            extensions: new Dictionary<string, object?> { ["errorCode"] = error.Code }),

        _ => TypedResults.Problem(
            title: "An error occurred",
            detail: error.Message,
            statusCode: StatusCodes.Status500InternalServerError,
            extensions: new Dictionary<string, object?> { ["errorCode"] = error.Code })
    };
}
