using Microsoft.Playwright;

namespace HtmlToPdf.Renderer.Infrastructure.PlaywrightIntegration;

public sealed class BrowserLifetime(IHostEnvironment environment) : IAsyncDisposable, IBrowserLifetime
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private IPlaywright? _playwright;
    private IBrowser? _browser;

    public async Task<IBrowser> GetBrowserAsync(CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);
        try
        {
            if (_browser is not null)
            {
                return _browser.IsConnected
                    ? _browser
                    : throw new InvalidOperationException("Chromium disconnected.");
            }

            _playwright = await Microsoft.Playwright.Playwright.CreateAsync();
            _browser = environment.IsDevelopment() || environment.IsEnvironment("Testing")
                ? await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
                {
                    Headless = true,
                    ChromiumSandbox = false
                })
                : await _playwright.Chromium.ConnectOverCDPAsync("http://127.0.0.1:9222");
            return _browser;
        }
        finally
        {
            _gate.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        await _gate.WaitAsync();
        try
        {
            if (_browser is not null)
            {
                await _browser.DisposeAsync();
            }

            _playwright?.Dispose();
        }
        finally
        {
            _gate.Release();
            _gate.Dispose();
        }
    }
}
