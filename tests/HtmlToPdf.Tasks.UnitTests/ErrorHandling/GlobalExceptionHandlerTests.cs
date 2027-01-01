using HtmlToPdf.ServiceDefaults;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace HtmlToPdf.Tasks.UnitTests.ErrorHandling;

[Trait("Category", "Unit")]
public sealed class GlobalExceptionHandlerTests
{
    [Fact]
    public async Task GivenUnexpectedFailure_WhenHandled_ThenReturnsGenericProblem()
    {
        // Arrange
        using var services = new ServiceCollection().AddOptions().AddProblemDetails().BuildServiceProvider();
        using var responseBody = new MemoryStream();
        var context = new DefaultHttpContext { RequestServices = services };
        context.Response.Body = responseBody;
        var handler = new GlobalExceptionHandler(
            NullLogger<GlobalExceptionHandler>.Instance,
            CreateEnvironment(Environments.Production),
            services.GetRequiredService<IProblemDetailsService>());

        // Act
        var handled = await handler.TryHandleAsync(context, new InvalidOperationException("private document"),
            TestContext.Current.CancellationToken);

        // Assert
        Assert.True(handled);
        Assert.Equal(500, context.Response.StatusCode);
        context.Response.Body.Position = 0;
        using var reader = new StreamReader(context.Response.Body);
        var body = await reader.ReadToEndAsync(TestContext.Current.CancellationToken);
        Assert.DoesNotContain("private document", body);
        Assert.Contains("unexpected error", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task GivenDevelopmentEnvironment_WhenHandled_ThenIncludesExceptionDetail()
    {
        // Arrange
        using var services = new ServiceCollection().AddOptions().AddProblemDetails().BuildServiceProvider();
        using var responseBody = new MemoryStream();
        var context = new DefaultHttpContext { RequestServices = services };
        context.Response.Body = responseBody;
        var handler = new GlobalExceptionHandler(
            NullLogger<GlobalExceptionHandler>.Instance,
            CreateEnvironment(Environments.Development),
            services.GetRequiredService<IProblemDetailsService>());

        // Act
        await handler.TryHandleAsync(context, new InvalidOperationException("diagnostic detail"),
            TestContext.Current.CancellationToken);

        // Assert
        context.Response.Body.Position = 0;
        using var reader = new StreamReader(context.Response.Body);
        var body = await reader.ReadToEndAsync(TestContext.Current.CancellationToken);
        Assert.Contains("diagnostic detail", body);
    }

    private static IHostEnvironment CreateEnvironment(string name)
    {
        var environment = Substitute.For<IHostEnvironment>();
        environment.EnvironmentName.Returns(name);
        return environment;
    }
}
