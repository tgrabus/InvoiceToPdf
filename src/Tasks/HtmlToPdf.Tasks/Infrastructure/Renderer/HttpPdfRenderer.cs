using System.Text;
using System.Text.Json;
using HtmlToPdf.Tasks.Features.ProcessTask;

namespace HtmlToPdf.Tasks.Infrastructure.Renderer;

public sealed class HttpPdfRenderer(IHttpClientFactory clientFactory) : IPdfRenderer
{
    private const string PdfMediaType = "application/pdf";

    public async Task<byte[]> RenderAsync(Stream html, CancellationToken cancellationToken)
    {
        using var reader = new StreamReader(html, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, leaveOpen: true);
        var content = await reader.ReadToEndAsync(cancellationToken);

        // Serialized once so every retry sends identical bytes.
        var body = JsonSerializer.SerializeToUtf8Bytes(new RenderRequest(content), JsonSerializerOptions.Web);
        using var request = new HttpRequestMessage(HttpMethod.Post, "/internal/render")
        {
            Content = new ByteArrayContent(body) { Headers = { ContentType = new("application/json") } }
        };

        using var client = clientFactory.CreateClient(DependencyInjection.Name);
        using var response = await client.SendAsync(request, cancellationToken);

        response.EnsureSuccessStatusCode();

        if (response.Content.Headers.ContentType?.MediaType != PdfMediaType)
        {
            throw new InvalidOperationException("Renderer response is not a PDF.");
        }

        var pdf = await response.Content.ReadAsByteArrayAsync(cancellationToken);

        if (pdf.Length <= 0)
        {
            throw new InvalidOperationException("Renderer returned an empty PDF.");
        }

        return pdf;
    }

    private sealed record RenderRequest(string Html);
}
