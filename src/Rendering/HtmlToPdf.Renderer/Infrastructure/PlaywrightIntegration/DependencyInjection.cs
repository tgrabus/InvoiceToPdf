namespace HtmlToPdf.Renderer.Infrastructure.PlaywrightIntegration;

public static class DependencyInjection
{
    public static IServiceCollection AddPlaywright(this IServiceCollection services)
    {
        services.AddSingleton<IBrowserLifetime, BrowserLifetime>();
        services.AddSingleton<PdfRenderer>();
        services.AddHostedService<BrowserStartup>();
        services.AddHealthChecks().AddCheck<BrowserReadinessCheck>("browser");
        return services;
    }
}
