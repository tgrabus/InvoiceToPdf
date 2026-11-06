using HtmlToPdf.ServiceDefaults;
using HtmlToPdf.Tasks.Features.ProcessTask;
using HtmlToPdf.Tasks.Infrastructure.Renderer;
using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using HtmlToPdf.Tasks.Infrastructure;

namespace HtmlToPdf.Tasks.IntegrationTests.Shared.Fixtures;

public class ApiFixture : WebApplicationFactory<Program>, IAsyncLifetime
{
    public AzuriteFixture Storage { get; } = new();

    // Background worker stays off so HTTP assertions on pending state and queue content are deterministic.
    protected virtual bool RunWorker => false;

    public async ValueTask InitializeAsync() => await Storage.InitializeAsync();

    internal async ValueTask InitializeAsync(CancellationToken cancellationToken) =>
        await Storage.InitializeAsync(cancellationToken);

    public void StartHost() => _ = Services;

    public override async ValueTask DisposeAsync()
    {
        try
        {
            await base.DisposeAsync();
        }
        finally
        {
            await Storage.DisposeAsync();
        }
    }

    public HttpClient CreateHttpsClient() =>
        CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost")
        });

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var connectionString = Storage.ConnectionString.TrimEnd(';');
        builder.UseSetting($"ConnectionStrings:{StorageConnectionNames.HtmlContainer}", $"{connectionString};ContainerName={Storage.HtmlContainer.Name}");
        builder.UseSetting($"ConnectionStrings:{StorageConnectionNames.PdfContainer}", $"{connectionString};ContainerName={Storage.PdfContainer.Name}");
        builder.UseSetting($"ConnectionStrings:{StorageConnectionNames.TaskTable}", connectionString);
        builder.UseSetting("TaskStorage:TableName", Storage.TaskTable.Name);
        builder.UseSetting($"ConnectionStrings:{StorageConnectionNames.TaskQueue}", $"{connectionString};QueueName={Storage.TaskQueue.Name}");

        builder.UseSetting("Renderer:BaseAddress", "http://renderer.test");

        builder.ConfigureTestServices(services =>
        {
            if (!RunWorker)
            {
                services.Remove(services.Single(descriptor => descriptor.ServiceType == typeof(IHostedService) &&
                    descriptor.ImplementationType?.Assembly == typeof(DependencyInjection).Assembly));
            }

            services.RemoveAll<IPdfRenderer>();
            services.AddSingleton<IPdfRenderer, FakePdfRenderer>();
            TestAuthentication.Register(services);
        });
    }
}
