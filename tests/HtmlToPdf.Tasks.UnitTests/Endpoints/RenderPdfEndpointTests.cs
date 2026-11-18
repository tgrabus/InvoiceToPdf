using HtmlToPdf.Renderer.Endpoints;
using HtmlToPdf.Renderer.Infrastructure.PlaywrightIntegration;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Playwright;
using NSubstitute;

namespace HtmlToPdf.Tasks.UnitTests.Endpoints;

[Trait("Category", "Unit")]
public sealed class RenderPdfEndpointTests
{
    [Fact]
    public async Task GivenMissingHtml_WhenRendered_ThenRequestIsRejected()
    {
        var lifetime = Substitute.For<IBrowserLifetime>();

        var result = await RenderPdfEndpoint.RenderAsync(new RenderPdfRequest(null), new PdfRenderer(lifetime),
            TestContext.Current.CancellationToken);

        var problem = Assert.IsType<ProblemHttpResult>(result.Result);
        Assert.Equal(400, problem.StatusCode);
        await lifetime.DidNotReceive().GetBrowserAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GivenHtml_WhenRendered_ThenPdfUsesFixedRenderingPolicy()
    {
        var page = Substitute.For<IPage>();
        var context = Substitute.For<IBrowserContext>();
        context.NewPageAsync().Returns(page);
        var browser = Substitute.For<IBrowser>();
        browser.NewContextAsync(Arg.Any<BrowserNewContextOptions>()).Returns(context);
        var lifetime = Substitute.For<IBrowserLifetime>();
        lifetime.GetBrowserAsync(Arg.Any<CancellationToken>()).Returns(browser);
        PagePdfOptions? actual = null;
        page.PdfAsync(Arg.Do<PagePdfOptions>(value => actual = value)).Returns("%PDF-example"u8.ToArray());

        var result = await RenderPdfEndpoint.RenderAsync(new RenderPdfRequest("<p>Invoice</p>"),
            new PdfRenderer(lifetime), TestContext.Current.CancellationToken);

        Assert.IsType<FileContentHttpResult>(result.Result);
        Assert.NotNull(actual);
        Assert.Equal("A4", actual.Format);
        Assert.True(actual.PrintBackground);
        Assert.True(actual.PreferCSSPageSize);
    }
}
