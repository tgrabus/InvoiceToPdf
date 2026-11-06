using Microsoft.Playwright;

namespace HtmlToPdf.Renderer.Infrastructure.PlaywrightIntegration;

public sealed class BrowserStartup(
    IBrowserLifetime browserLifetime,
    IHostApplicationLifetime applicationLifetime) : IHostedService
{
    private IBrowser? _browser;

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        _browser = await browserLifetime.GetBrowserAsync(cancellationToken);
        _browser.Disconnected += OnDisconnected;
        if (!_browser.IsConnected)
        {
            applicationLifetime.StopApplication();
        }
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        if (_browser is not null)
        {
            _browser.Disconnected -= OnDisconnected;
        }

        return Task.CompletedTask;
    }

    private void OnDisconnected(object? sender, IBrowser browser) => applicationLifetime.StopApplication();
}
