using System.Text.Json.Serialization;

namespace HtmlToPdf.Renderer.Endpoints;

public sealed record RenderPdfRequest([property: JsonRequired] string? Html);
