using System.Net;
using System.Net.Http.Json;
using HtmlToPdf.Renderer.IntegrationTests.Shared.Fixtures;
using UglyToad.PdfPig;

namespace HtmlToPdf.Renderer.IntegrationTests.Features.RenderPdf;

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
}
