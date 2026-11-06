using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;
using Polly;

namespace HtmlToPdf.Tasks.Infrastructure.Renderer;

public static class DependencyInjection
{
    public const string Name = "renderer";

    public static IServiceCollection AddRendererClient(this IServiceCollection services)
    {
        services.AddOptions<RendererOptions>().BindConfiguration(RendererOptions.SectionName);

#pragma warning disable EXTEXP0001
        services.AddHttpClient(Name)
            .ConfigureHttpClient((provider, client) =>
            {
                var options = provider.GetRequiredService<IOptions<RendererOptions>>().Value;
                client.BaseAddress = options.BaseAddress;
                client.Timeout = options.Timeout;
            })
            .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler { AllowAutoRedirect = false })
            // Replaces the host-wide standard handler; its attempt and total timeouts would cut long renders.
            .RemoveAllResilienceHandlers()
            .AddResilienceHandler("renderer-retry", (builder, context) =>
            {
                var options = context.ServiceProvider.GetRequiredService<IOptions<RendererOptions>>().Value;
                builder.AddRetry(new HttpRetryStrategyOptions
                {
                    MaxRetryAttempts = options.RetryMaxAttempts,
                    Delay = options.RetryDelay,
                    BackoffType = DelayBackoffType.Exponential,
                    UseJitter = true,
                    ShouldRetryAfterHeader = true
                });
            });
#pragma warning restore EXTEXP0001

        services.AddSingleton<Features.ProcessTask.IPdfRenderer, HttpPdfRenderer>();
        services.AddHealthChecks()
            .AddCheck<RendererReadinessCheck>("renderer", timeout: TimeSpan.FromSeconds(3));
        return services;
    }
}
