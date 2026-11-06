using Microsoft.Playwright;

namespace HtmlToPdf.Renderer.Infrastructure.PlaywrightIntegration;

public sealed class PdfRenderer(IBrowserLifetime browserLifetime)
{
    public async Task<byte[]> RenderAsync(string html, CancellationToken cancellationToken)
    {
        var browser = await browserLifetime.GetBrowserAsync(cancellationToken);

        await using var context = await browser.NewContextAsync(new BrowserNewContextOptions
        {
            JavaScriptEnabled = false,
            ServiceWorkers = ServiceWorkerPolicy.Block,
            Offline = true,
            AcceptDownloads = false
        });
        await context.RouteAsync("**/*", route => route.AbortAsync());

        var page = await context.NewPageAsync();

        await page.SetContentAsync(html, new PageSetContentOptions { WaitUntil = WaitUntilState.Load });
        await page.EvaluateAsync("() => document.fonts.ready");

        var pdf = await page.PdfAsync(new PagePdfOptions
        {
            Format = "A4",
            PrintBackground = true,
            PreferCSSPageSize = true
        });
        return pdf;
    }
}
