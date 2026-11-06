using System.Net;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace HtmlToPdf.Tasks.Infrastructure.Renderer;

internal sealed class RendererReadinessCheck(IHttpClientFactory clients) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken)
    {
        using var client = clients.CreateClient(DependencyInjection.Name);
        using var response = await client.GetAsync("/ready", HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        return response.StatusCode == HttpStatusCode.OK
            ? HealthCheckResult.Healthy()
            : HealthCheckResult.Unhealthy("Renderer is not ready.");
    }
}
