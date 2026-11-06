using HtmlToPdf.Renderer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace HtmlToPdf.Renderer.IntegrationTests.Shared.Fixtures;

public sealed class RendererFixture : WebApplicationFactory<IRendererMarker>, IAsyncLifetime
{
    public ValueTask InitializeAsync() => ValueTask.CompletedTask;

    public HttpClient CreateRendererClient() => CreateClient();

    protected override void ConfigureWebHost(IWebHostBuilder builder) => builder.UseEnvironment("Development");
}
