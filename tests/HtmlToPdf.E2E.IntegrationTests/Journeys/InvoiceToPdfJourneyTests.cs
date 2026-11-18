using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Testing;

namespace HtmlToPdf.E2E.IntegrationTests.Journeys;

[Trait("Category", "E2E")]
public sealed class InvoiceToPdfJourneyTests
{
    private static readonly TimeSpan StartupTimeout = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan JourneyTimeout = TimeSpan.FromMinutes(2);

    [Fact]
    public async Task GivenRunningSystem_WhenInvoiceSubmitted_ThenTaskSucceeds()
    {
        // Arrange (Given)
        var cancellationToken = TestContext.Current.CancellationToken;
        var appHost = await DistributedApplicationTestingBuilder.CreateAsync<Projects.HtmlToPdf_AppHost>(cancellationToken);
        await using var app = await appHost.BuildAsync(cancellationToken);
        await app.StartAsync(cancellationToken);
        await app.ResourceNotifications
            .WaitForResourceHealthyAsync("tasks-service", cancellationToken)
            .WaitAsync(StartupTimeout, cancellationToken);

        using var handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        };
        using var client = new HttpClient(handler) { BaseAddress = app.GetEndpoint("tasks-service", "https") };
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", CreateToken());
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(JourneyTimeout);

        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/tasks")
        {
            Content = new ByteArrayContent(await File.ReadAllBytesAsync(
                Path.Combine(AppContext.BaseDirectory, "TestData", "invoice.html"), timeout.Token))
        };
        request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");

        // Act (When)
        using var accepted = await client.SendAsync(request, timeout.Token);
        Assert.Equal(HttpStatusCode.Accepted, accepted.StatusCode);
        Assert.NotNull(accepted.Headers.Location);

        JsonElement status;
        do
        {
            await Task.Delay(TimeSpan.FromMilliseconds(500), timeout.Token);
            status = await client.GetFromJsonAsync<JsonElement>(accepted.Headers.Location, timeout.Token);
        } while (status.GetProperty("status").GetString() is "Pending" or "Processing");

        // Assert (Then)
        Assert.Equal("Succeeded", status.GetProperty("status").GetString());
    }

    private static string CreateToken()
    {
        static string Base64Url(byte[] bytes) =>
            Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');

        var header = Base64Url(Encoding.UTF8.GetBytes("""{"alg":"HS256","typ":"JWT"}"""));
        var expires = DateTimeOffset.UtcNow.AddMinutes(5).ToUnixTimeSeconds();
        var payload = Base64Url(Encoding.UTF8.GetBytes(
            $$"""{"iss":"InvoiceToPdf","aud":"InvoiceToPdf.Api","exp":{{expires}}}"""));
        var key = Encoding.UTF8.GetBytes("invoice-to-pdf-development-only-jwt-signing-key-not-for-production");
        var signature = Base64Url(HMACSHA256.HashData(key, Encoding.ASCII.GetBytes($"{header}.{payload}")));
        return $"{header}.{payload}.{signature}";
    }
}
