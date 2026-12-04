using System.Net;
using System.Text;
using System.Text.Json;
using HtmlToPdf.Tasks.Infrastructure.Renderer;
using NSubstitute;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;

namespace HtmlToPdf.Tasks.IntegrationTests.Infrastructure.Renderer;

[Trait("Category", "Integration")]
[Trait("Area", "Worker")]
public sealed class HttpPdfRendererTests : IDisposable
{
    private const string RenderPath = "/internal/render";
    private static readonly byte[] Pdf = "%PDF-example"u8.ToArray();

    private readonly WireMockServer _server = WireMockServer.Start();
    private readonly HttpPdfRenderer _renderer;

    public HttpPdfRendererTests()
    {
        var clientFactory = Substitute.For<IHttpClientFactory>();
        clientFactory.CreateClient(Arg.Any<string>()).Returns(_ => new HttpClient { BaseAddress = new Uri(_server.Url!) });
        _renderer = new HttpPdfRenderer(clientFactory);
    }

    public void Dispose() => _server.Stop();

    [Fact]
    public async Task GivenHtml_WhenRendered_ThenPostsHtmlOnlyBodyAndReturnsPdf()
    {
        //Arrange
        Respond(PdfResponse());

        //Act
        var pdf = await Render("<p>Invoice</p>");

        //Assert
        Assert.Equal(Pdf, pdf);
        var request = Assert.Single(_server.LogEntries).RequestMessage!;
        Assert.Equal("POST", request.Method);
        Assert.Equal(RenderPath, request.Path);
    }

    [Fact]
    public async Task GivenBomUtf8Html_WhenRendered_ThenBomIsNotSentAndStreamStaysOpen()
    {
        //Arrange
        Respond(PdfResponse());
        using var stream = new MemoryStream([.. Encoding.UTF8.GetPreamble(), .. "<p>zażółć</p>"u8.ToArray()]);

        //Act
        await _renderer.RenderAsync(stream, TestContext.Current.CancellationToken);

        //Assert
        using var body = JsonDocument.Parse(Assert.Single(_server.LogEntries).RequestMessage!.Body!);
        Assert.Equal("<p>zażółć</p>", body.RootElement.GetProperty("html").GetString());
        Assert.True(stream.CanRead);
    }

    [Theory]
    [InlineData(HttpStatusCode.BadRequest)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    public async Task GivenUnsuccessfulStatus_WhenRendered_ThenFails(HttpStatusCode status)
    {
        //Arrange
        Respond(Response.Create().WithStatusCode(status));

        //Act
        var exception = await Record.ExceptionAsync(() => Render("<p>Invoice</p>"));

        //Assert
        Assert.IsType<HttpRequestException>(exception);
    }

    [Theory]
    [InlineData("text/html", "%PDF-example")]
    [InlineData("application/pdf", "")]
    public async Task GivenInvalidPdfResponse_WhenRendered_ThenFails(string contentType, string content)
    {
        //Arrange
        Respond(Response.Create().WithStatusCode(HttpStatusCode.OK)
            .WithHeader("Content-Type", contentType).WithBody(content));

        //Act
        var exception = await Record.ExceptionAsync(() => Render("<p>Invoice</p>"));

        //Assert
        Assert.IsType<InvalidOperationException>(exception);
    }

    [Fact]
    public async Task GivenCancelledRequest_WhenRendered_ThenCancellationPropagates()
    {
        //Arrange
        Respond(PdfResponse().WithDelay(TimeSpan.FromMilliseconds(500)));
        using var cancellation = new CancellationTokenSource(TimeSpan.FromMilliseconds(100));
        using var html = new MemoryStream("<p>Invoice</p>"u8.ToArray());

        //Act
        var exception = await Record.ExceptionAsync(() => _renderer.RenderAsync(html, cancellation.Token));

        //Assert
        Assert.IsAssignableFrom<OperationCanceledException>(exception);
    }

    private static IResponseBuilder PdfResponse() => Response.Create()
        .WithStatusCode(HttpStatusCode.OK)
        .WithHeader("Content-Type", "application/pdf")
        .WithBody(Pdf);

    private void Respond(IResponseBuilder response) =>
        _server.Given(Request.Create().WithPath(RenderPath).UsingPost()).RespondWith(response);

    private Task<byte[]> Render(string html) =>
        _renderer.RenderAsync(new MemoryStream(Encoding.UTF8.GetBytes(html)), TestContext.Current.CancellationToken);
}
