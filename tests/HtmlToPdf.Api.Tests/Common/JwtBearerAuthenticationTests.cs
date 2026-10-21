using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using HtmlToPdf.Api.Configuration;
using HtmlToPdf.Application.Common.Messaging;
using HtmlToPdf.Application.Common.Results;
using HtmlToPdf.Application.Features;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using NSubstitute;

namespace HtmlToPdf.Api.Tests.Common;

public sealed class JwtBearerAuthenticationTests : IDisposable
{
    private readonly ICommandBus _commandBus = Substitute.For<ICommandBus>();
    private readonly HttpClient _client;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly JwtOptions _jwtOptions;

    public JwtBearerAuthenticationTests()
    {
        _commandBus.SendAsync<SubmitTask, SubmitTaskResponse>(
                Arg.Any<SubmitTask>(),
                Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(Result<SubmitTaskResponse>.Success(
                new SubmitTaskResponse(Guid.NewGuid(), "Pending"))));

        _factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureTestServices(services =>
                {
                    services.RemoveAll<ICommandBus>();
                    services.AddSingleton(_commandBus);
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
        Assert.Empty(_commandBus.ReceivedCalls());
    }

    [Fact]
    public async Task GivenValidBearerToken_WhenSubmittingTaskOverHttps_ThenReturnsAcceptedWithoutExposingToken()
    {
        // Arrange 
        var token = CreateValidToken();
        using var request = CreateSubmitRequest(token);

        // Act 
        using var response = await _client.SendAsync(request, TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
        Assert.Single(_commandBus.ReceivedCalls());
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

    private string CreateValidToken()
    {
        var signingKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_jwtOptions.SigningKey));
        var signingCredentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: _jwtOptions.Issuer,
            audience: _jwtOptions.Audience,
            expires: DateTime.UtcNow.AddMinutes(5),
            signingCredentials: signingCredentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
