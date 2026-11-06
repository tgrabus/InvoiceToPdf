using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace HtmlToPdf.Renderer.Infrastructure.PlaywrightIntegration;

public sealed class BrowserReadinessCheck(IBrowserLifetime browserLifetime) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        var browser = await browserLifetime.GetBrowserAsync(cancellationToken);
        return browser.IsConnected ? HealthCheckResult.Healthy() : HealthCheckResult.Unhealthy();
    }
}
