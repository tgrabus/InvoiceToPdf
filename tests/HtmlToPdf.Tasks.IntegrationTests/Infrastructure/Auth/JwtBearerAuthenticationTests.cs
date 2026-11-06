using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using HtmlToPdf.Tasks.Features.SubmitTask;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using NSubstitute;
using HtmlToPdf.Tasks.Infrastructure.Auth;

namespace HtmlToPdf.Tasks.IntegrationTests.Infrastructure.Auth;

[Trait("Category", "Integration")]
[Trait("Area", "Api")]
public sealed class JwtBearerAuthenticationTests : IDisposable
{
    private readonly ISubmitHtmlStore _htmlStore = Substitute.For<ISubmitHtmlStore>();
    private readonly ISubmitTaskStore _taskStore = Substitute.For<ISubmitTaskStore>();
    private readonly ITaskQueue _taskQueue = Substitute.For<ITaskQueue>();
    private readonly HttpClient _client;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly JwtOptions _jwtOptions;

    public JwtBearerAuthenticationTests()
    {
        _factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services =>
                {
                    services.Remove(services.Single(descriptor => descriptor.ServiceType == typeof(IHostedService) &&
                        descriptor.ImplementationType?.Assembly == typeof(Program).Assembly));
                    services.RemoveAll<ISubmitHtmlStore>();
                    services.RemoveAll<ISubmitTaskStore>();
                    services.RemoveAll<ITaskQueue>();
                    services.AddSingleton(_htmlStore);
                    services.AddSingleton(_taskStore);
                    services.AddSingleton(_taskQueue);
                });
            });

        _client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost")
        });

        var jwtConfig = _factory.Services.GetRequiredService<IOptions<JwtOptions>>();
        _jwtOptions = jwtConfig.Value;
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task GivenMissingOrInvalidBearerToken_WhenSubmittingTask_ThenRejectsWithoutCallingTaskHandler(
        bool includeToken)
    {
        // Arrange 
        using var request = CreateSubmitRequest();
        var invalidToken = "not-a-valid-jwt";

        if (includeToken)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", invalidToken);
        }

        // Act 
        using var response = await _client.SendAsync(request, TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Empty(_htmlStore.ReceivedCalls());
        Assert.Empty(_taskStore.ReceivedCalls());
        Assert.Empty(_taskQueue.ReceivedCalls());
    }

    [Theory]
    [InlineData(RejectedTokenKind.Expired)]
    [InlineData(RejectedTokenKind.WrongIssuer)]
    [InlineData(RejectedTokenKind.WrongAudience)]
    [InlineData(RejectedTokenKind.WrongSigningKey)]
    [InlineData(RejectedTokenKind.MissingExpiration)]
    [InlineData(RejectedTokenKind.DisallowedAlgorithm)]
    [InlineData(RejectedTokenKind.Unsigned)]
    public async Task GivenWellFormedButRejectedBearerToken_WhenSubmittingTask_ThenRejectsWithoutCallingTaskHandler(
        RejectedTokenKind kind)
    {
        // Arrange
        using var request = CreateSubmitRequest(CreateRejectedToken(kind));

        // Act
        using var response = await _client.SendAsync(request, TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Empty(_htmlStore.ReceivedCalls());
        Assert.Empty(_taskStore.ReceivedCalls());
        Assert.Empty(_taskQueue.ReceivedCalls());
    }

    [Fact]
    public async Task GivenValidBearerToken_WhenSubmittingTaskOverHttps_ThenReturnsAcceptedWithoutExposingToken()
    {
        // Arrange 
        var token = CreateToken(ValidTokenSpec());
        using var request = CreateSubmitRequest(token);

        // Act 
        using var response = await _client.SendAsync(request, TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
        Assert.Single(_taskQueue.ReceivedCalls());

        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var headerValues = response.Headers.Concat(response.Content.Headers).SelectMany(header => header.Value);
        Assert.DoesNotContain(token, body, StringComparison.Ordinal);
        Assert.DoesNotContain(headerValues, value => value.Contains(token, StringComparison.Ordinal));
    }

    public enum RejectedTokenKind
    {
        Expired,
        WrongIssuer,
        WrongAudience,
        WrongSigningKey,
        MissingExpiration,
        DisallowedAlgorithm,
        Unsigned
    }

    private static HttpRequestMessage CreateSubmitRequest(string? token = null)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/tasks")
        {
            Content = new ByteArrayContent(
                Encoding.UTF8.GetBytes("<html><body>Invoice</body></html>"))
        };
        request.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");

        if (token is not null)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        return request;
    }

    private TokenSpec ValidTokenSpec() => new(
        _jwtOptions.Issuer,
        _jwtOptions.Audience,
        DateTime.UtcNow.AddMinutes(5),
        _jwtOptions.SigningKey,
        SecurityAlgorithms.HmacSha256);

    private string CreateRejectedToken(RejectedTokenKind kind)
    {
        var valid = ValidTokenSpec();

        return CreateToken(kind switch
        {
            // Beyond the default 5-minute clock skew.
            RejectedTokenKind.Expired => valid with { Expires = DateTime.UtcNow.AddMinutes(-10) },
            RejectedTokenKind.WrongIssuer => valid with { Issuer = "untrusted-issuer" },
            RejectedTokenKind.WrongAudience => valid with { Audience = "untrusted-audience" },
            RejectedTokenKind.WrongSigningKey => valid with { SigningKey = "untrusted-signing-key-with-at-least-32-utf8-bytes" },
            RejectedTokenKind.MissingExpiration => valid with { Expires = null },
            RejectedTokenKind.DisallowedAlgorithm => valid with { Algorithm = SecurityAlgorithms.HmacSha512 },
            RejectedTokenKind.Unsigned => valid with { SigningKey = null },
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, null)
        });
    }

    private static string CreateToken(TokenSpec spec)
    {
        var signingCredentials = spec.SigningKey is null
            ? null
            : new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(spec.SigningKey)),
                spec.Algorithm);
        var token = new JwtSecurityToken(
            issuer: spec.Issuer,
            audience: spec.Audience,
            expires: spec.Expires,
            signingCredentials: signingCredentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private sealed record TokenSpec(
        string Issuer,
        string Audience,
        DateTime? Expires,
        string? SigningKey,
        string Algorithm);
}
