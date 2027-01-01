using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Hosting;

namespace HtmlToPdf.Tasks.IntegrationTests.Infrastructure.OpenApi;

[Trait("Category", "Integration")]
[Trait("Area", "Api")]
public sealed class GlobalErrorResponsesTests
{
    [Fact]
    public async Task GivenDevelopmentHost_WhenFetchingOpenApi_ThenDocumentsGlobalProblemResponses()
    {
        // Arrange
        await using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment(Environments.Development);
                builder.ConfigureTestServices(services =>
                {
                    services.Remove(services.Single(descriptor => descriptor.ServiceType == typeof(IHostedService) &&
                        descriptor.ImplementationType?.Assembly == typeof(Program).Assembly));
                });
            });
        using var client = factory.CreateClient();
        var cancellationToken = TestContext.Current.CancellationToken;

        // Act
        using var response = await client.GetAsync("/openapi/v1.json", cancellationToken);

        // Assert
        response.EnsureSuccessStatusCode();
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
        var responses = document.RootElement.GetProperty("paths").GetProperty("/api/tasks/{taskId}")
            .GetProperty("get").GetProperty("responses");

        foreach (var statusCode in new[] { "401", "500" })
        {
            var schema = responses.GetProperty(statusCode).GetProperty("content")
                .GetProperty("application/problem+json").GetProperty("schema");
            Assert.Equal(JsonValueKind.Object, schema.ValueKind);
        }
    }
}
