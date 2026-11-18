using HtmlToPdf.ServiceDefaults;
using Microsoft.AspNetCore.Http;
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
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        var handler = new GlobalExceptionHandler(
            NullLogger<GlobalExceptionHandler>.Instance,
            CreateEnvironment(Environments.Production));

        var handled = await handler.TryHandleAsync(context, new InvalidOperationException("private document"),
            TestContext.Current.CancellationToken);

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
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        var handler = new GlobalExceptionHandler(
            NullLogger<GlobalExceptionHandler>.Instance,
            CreateEnvironment(Environments.Development));

        await handler.TryHandleAsync(context, new InvalidOperationException("diagnostic detail"),
            TestContext.Current.CancellationToken);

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
