using System.Net;
using System.Net.Http.Json;
using HtmlToPdf.Renderer.IntegrationTests.Shared.Fixtures;
using UglyToad.PdfPig;

namespace HtmlToPdf.Renderer.IntegrationTests;

[Trait("Category", "Integration")]
[Trait("Area", "Renderer")]
public sealed class RenderPdfContractTests : IClassFixture<RendererFixture>
{
    private readonly RendererFixture _fixture;

    public RenderPdfContractTests(RendererFixture fixture) => _fixture = fixture;

    [Fact]
    public async Task GivenInvoice_WhenPosted_ThenReturnsSinglePagePdf()
    {
        //Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        var html = await File.ReadAllTextAsync(
            Path.Combine(AppContext.BaseDirectory, "TestData", "invoice.html"), cancellationToken);
        using var client = _fixture.CreateRendererClient();

        //Act
        using var response = await client.PostAsJsonAsync("/internal/render", new
        {
            html
        }, cancellationToken);


        //Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/pdf", response.Content.Headers.ContentType?.MediaType);
        var pdf = await response.Content.ReadAsByteArrayAsync(cancellationToken);
        Assert.NotEmpty(pdf);
        using var document = PdfDocument.Open(pdf);
        Assert.Single(document.GetPages());
    }

    [Fact]
    public async Task GivenNullHtml_WhenPosted_ThenReturnsBadRequest()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        using var client = _fixture.CreateRendererClient();
        using var content = new StringContent("""{"html": null}""", System.Text.Encoding.UTF8, "application/json");

        // Act
        using var response = await client.PostAsync("/internal/render", content, cancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("")]
    [InlineData("null")]
    public async Task GivenNoBody_WhenPosted_ThenReturnsBadRequest(string body)
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        using var client = _fixture.CreateRendererClient();
        using var content = new StringContent(body, System.Text.Encoding.UTF8, "application/json");

        // Act
        using var response = await client.PostAsync("/internal/render", content, cancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GivenMissingHtml_WhenPosted_ThenReturnsBadRequest()
    {
        // Arrange
        var cancellationToken = TestContext.Current.CancellationToken;
        using var client = _fixture.CreateRendererClient();
        using var content = new StringContent("{}", System.Text.Encoding.UTF8, "application/json");

        // Act
        using var response = await client.PostAsync("/internal/render", content, cancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
