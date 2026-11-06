using Microsoft.Playwright;

namespace HtmlToPdf.Renderer.Infrastructure.PlaywrightIntegration;

public interface IBrowserLifetime
{
    Task<IBrowser> GetBrowserAsync(CancellationToken cancellationToken);
}