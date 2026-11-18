using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Text;
using System.Text.Json;
using HtmlToPdf.Tasks.Features.ProcessTask;
using HtmlToPdf.Tasks.Infrastructure.Renderer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HtmlToPdf.Tasks.UnitTests.Infrastructure.Renderer;

[Trait("Category", "Unit")]
public sealed class HttpPdfRendererTests
{
    private static readonly byte[] Pdf = "%PDF-example"u8.ToArray();

    [Fact]
    public async Task GivenHtml_WhenRendered_ThenPostsHtmlOnlyBodyAndReturnsPdf()
    {
        var handler = new SequenceHandler(PdfResponse);
        await using var provider = CreateProvider(handler);

        var pdf = await Render(provider, "<p>Invoice</p>");

        Assert.Equal(Pdf, pdf);
        var request = Assert.Single(handler.Requests);
        Assert.Equal(HttpMethod.Post, request.Method);
        Assert.Equal("/internal/render", request.Uri.AbsolutePath);
        Assert.Null(request.Authorization);
        using var body = JsonDocument.Parse(request.Body);
        var property = Assert.Single(body.RootElement.EnumerateObject());
        Assert.Equal("html", property.Name);
        Assert.Equal("<p>Invoice</p>", property.Value.GetString());
    }

    [Fact]
    public async Task GivenBomUtf8Html_WhenRendered_ThenBomIsNotSentAndStreamStaysOpen()
    {
        var handler = new SequenceHandler(PdfResponse);
        await using var provider = CreateProvider(handler);
        using var stream = new MemoryStream([.. Encoding.UTF8.GetPreamble(), .. "<p>zażółć</p>"u8.ToArray()]);

        await provider.GetRequiredService<IPdfRenderer>().RenderAsync(stream, TestContext.Current.CancellationToken);

        using var body = JsonDocument.Parse(handler.Requests[0].Body);
        Assert.Equal("<p>zażółć</p>", body.RootElement.GetProperty("html").GetString());
        Assert.True(stream.CanRead);
    }

    [Theory]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    [InlineData(HttpStatusCode.RequestTimeout)]
    [InlineData(HttpStatusCode.TooManyRequests)]
    public async Task GivenTransientStatus_WhenRendered_ThenRetriesWithSameBody(HttpStatusCode status)
    {
        var handler = new SequenceHandler(() => new HttpResponseMessage(status), PdfResponse);
        await using var provider = CreateProvider(handler);

        var pdf = await Render(provider, "<p>Invoice</p>");

        Assert.Equal(Pdf, pdf);
        Assert.Equal(2, handler.SendCount);
        Assert.Equal(handler.Requests[0].Body, handler.Requests[1].Body);
    }

    [Fact]
    public async Task GivenPersistentServiceUnavailable_WhenRendered_ThenStopsAfterThreeSends()
    {
        var handler = new SequenceHandler(() => new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));
        await using var provider = CreateProvider(handler);

        await Assert.ThrowsAsync<HttpRequestException>(() => Render(provider, "<p>Invoice</p>"));

        Assert.Equal(3, handler.SendCount);
    }

    [Fact]
    public async Task GivenTransportFailure_WhenRendered_ThenRetries()
    {
        var handler = new SequenceHandler(() => throw new HttpRequestException("connection refused"), PdfResponse);
        await using var provider = CreateProvider(handler);

        var pdf = await Render(provider, "<p>Invoice</p>");

        Assert.Equal(Pdf, pdf);
        Assert.Equal(2, handler.SendCount);
    }

    [Theory]
    [InlineData(HttpStatusCode.BadRequest)]
    [InlineData(HttpStatusCode.Found)]
    public async Task GivenPermanentOutcome_WhenRendered_ThenDoesNotRetry(HttpStatusCode status)
    {
        var handler = new SequenceHandler(() => new HttpResponseMessage(status));
        await using var provider = CreateProvider(handler);

        await Assert.ThrowsAnyAsync<Exception>(() => Render(provider, "<p>Invoice</p>"));

        Assert.Equal(1, handler.SendCount);
    }

    [Theory]
    [InlineData("text/html", "%PDF-example")]
    [InlineData("application/pdf", "")]
    public async Task GivenInvalidPdfResponse_WhenRendered_ThenFailsWithoutRetry(string contentType, string content)
    {
        var handler = new SequenceHandler(() => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(content, Encoding.UTF8, contentType)
        });
        await using var provider = CreateProvider(handler);

        await Assert.ThrowsAsync<InvalidOperationException>(() => Render(provider, "<p>Invoice</p>"));

        Assert.Equal(1, handler.SendCount);
    }

    [Fact]
    public async Task GivenCancelledRequest_WhenRendered_ThenCancellationPropagatesWithoutRetry()
    {
        using var cancellation = new CancellationTokenSource();
        var handler = new SequenceHandler(() =>
        {
            cancellation.Cancel();
            throw new OperationCanceledException(cancellation.Token);
        });
        await using var provider = CreateProvider(handler);
        using var html = new MemoryStream("<p>Invoice</p>"u8.ToArray());

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            provider.GetRequiredService<IPdfRenderer>().RenderAsync(html, cancellation.Token));

        Assert.Equal(1, handler.SendCount);
    }

    private static HttpResponseMessage PdfResponse() => new(HttpStatusCode.OK)
    {
        Content = new ByteArrayContent(Pdf) { Headers = { ContentType = new("application/pdf") } }
    };

    private static Task<byte[]> Render(ServiceProvider provider, string html)
    {
        var stream = new MemoryStream(Encoding.UTF8.GetBytes(html));
        return provider.GetRequiredService<IPdfRenderer>().RenderAsync(stream, TestContext.Current.CancellationToken);
    }

    private static ServiceProvider CreateProvider(SequenceHandler handler)
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Renderer:BaseAddress"] = "http://renderer.test",
            ["Renderer:RetryDelay"] = "00:00:00"
        }).Build();
        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services.ConfigureHttpClientDefaults(http => http.AddStandardResilienceHandler());
        services.AddRendererClient();
        services.AddHttpClient(Tasks.Infrastructure.Renderer.DependencyInjection.Name).ConfigurePrimaryHttpMessageHandler(() => handler);
        return services.BuildServiceProvider();
    }

    private sealed record RecordedRequest(HttpMethod Method, Uri Uri, string? Authorization, string Body);

    private sealed class SequenceHandler(params Func<HttpResponseMessage>[] responses) : HttpMessageHandler
    {
        public List<RecordedRequest> Requests { get; } = [];

        public int SendCount => Requests.Count;

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Requests.Add(new RecordedRequest(request.Method, request.RequestUri!,
                request.Headers.Authorization?.ToString(),
                request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken)));
            var index = Math.Min(Requests.Count, responses.Length) - 1;
            return responses[index]();
        }
    }
}
