using Microsoft.Playwright;

namespace HtmlToPdf.Renderer;

public sealed class BrowserStartup(
    BrowserLifetime browserLifetime,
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

    private void OnDisconnected(object? sender, IBrowser browser)
    {
        // A browser crash must stop the container with a failure exit code.
        Environment.ExitCode = 1;
        applicationLifetime.StopApplication();
    }
}
