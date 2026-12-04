using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace HtmlToPdf.Renderer;

public sealed class BrowserReadinessCheck(BrowserLifetime browserLifetime) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        var browser = await browserLifetime.GetBrowserAsync(cancellationToken);
        return browser.IsConnected ? HealthCheckResult.Healthy() : HealthCheckResult.Unhealthy();
    }
}
