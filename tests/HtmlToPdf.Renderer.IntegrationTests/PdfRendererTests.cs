using HtmlToPdf.Renderer.IntegrationTests.Shared.Fixtures;
using Microsoft.Extensions.DependencyInjection;
using UglyToad.PdfPig;

namespace HtmlToPdf.Renderer.IntegrationTests;

[Trait("Category", "Integration")]
[Trait("Area", "Renderer")]
public sealed class PdfRendererTests : IClassFixture<RendererFixture>
{
    private const double Tolerance = 1;

    private readonly RendererFixture _fixture;

    public PdfRendererTests(RendererFixture fixture) => _fixture = fixture;

    [Fact]
    public async Task GivenHtmlWithoutPageSize_WhenRendered_ThenPageIsA4()
    {
        //Arrange
        var renderer = _fixture.Services.GetRequiredService<PdfRenderer>();

        //Act
        var pdf = await renderer.RenderAsync("<p>Invoice</p>", TestContext.Current.CancellationToken);

        //Assert
        var (width, height) = SinglePageSize(pdf);
        Assert.Equal(595.28, width, Tolerance);
        Assert.Equal(841.89, height, Tolerance);
    }

    [Fact]
    public async Task GivenHtmlWithCssPageSize_WhenRendered_ThenCssPageSizeIsUsed()
    {
        //Arrange
        var renderer = _fixture.Services.GetRequiredService<PdfRenderer>();
        const string html = "<style>@page { size: A5; }</style><p>Invoice</p>";

        //Act
        var pdf = await renderer.RenderAsync(html, TestContext.Current.CancellationToken);

        //Assert
        var (width, height) = SinglePageSize(pdf);
        Assert.Equal(419.53, width, Tolerance);
        Assert.Equal(595.28, height, Tolerance);
    }

    private static (double Width, double Height) SinglePageSize(byte[] pdf)
    {
        using var document = PdfDocument.Open(pdf);
        var page = Assert.Single(document.GetPages());
        return (page.Width, page.Height);
    }
}
