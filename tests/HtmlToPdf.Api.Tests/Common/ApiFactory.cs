using HtmlToPdf.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;

namespace HtmlToPdf.Api.Tests.Common;

public sealed class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly AzuriteFixture _azurite = new();

    public string StorageConnectionString => _azurite.ConnectionString;

    public async ValueTask InitializeAsync() => await _azurite.InitializeAsync();

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await _azurite.DisposeAsync();
    }

    public HttpClient CreateHttpsClient() =>
        CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost")
        });

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting($"ConnectionStrings:{DependencyInjection.AzureBlobHtmlStoreContainerName}", StorageConnectionString);
        builder.UseSetting($"ConnectionStrings:{DependencyInjection.AzureTableTaskTableName}", StorageConnectionString);
        builder.UseSetting($"ConnectionStrings:{DependencyInjection.AzureQueueTaskQueueName}", StorageConnectionString);

        builder.ConfigureTestServices(TestAuthentication.Register);
    }
}
