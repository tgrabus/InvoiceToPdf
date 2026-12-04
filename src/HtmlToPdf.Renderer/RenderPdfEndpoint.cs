using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http.HttpResults;

namespace HtmlToPdf.Renderer;

public sealed record RenderPdfRequest([property: JsonRequired] string? Html);

public static class RenderPdfEndpoint
{
    public static void Map(RouteGroupBuilder group)
    {
        group.MapPost("/render", RenderAsync);
    }

    public static async Task<Results<FileContentHttpResult, ProblemHttpResult>> RenderAsync(
        RenderPdfRequest request, PdfRenderer renderer, CancellationToken cancellationToken)
    {
        if (request.Html is null)
        {
            return TypedResults.Problem(statusCode: StatusCodes.Status400BadRequest, title: "Invalid render request");
        }

        var pdf = await renderer.RenderAsync(request.Html, cancellationToken);
        return TypedResults.File(pdf, "application/pdf");
    }
}
