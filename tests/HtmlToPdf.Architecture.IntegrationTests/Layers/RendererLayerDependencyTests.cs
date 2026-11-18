using System.Reflection;
using NetArchTest.Rules;

namespace HtmlToPdf.Architecture.IntegrationTests.Layers;

[Trait("Category", "Architecture")]
public sealed class RendererLayerDependencyTests
{
    private const string Features = "HtmlToPdf.Renderer.Features";
    private const string Infrastructure = "HtmlToPdf.Renderer.Infrastructure";

    private static readonly Assembly Renderer = Assembly.Load("HtmlToPdf.Renderer");

    [Fact]
    public void GivenFeatures_WhenScanned_ThenDoNotDependOnInfrastructure()
    {
        //Act
        var result = Types.InAssembly(Renderer)
            .That().ResideInNamespace(Features)
            .ShouldNot().HaveDependencyOn(Infrastructure)
            .GetResult();

        //Assert
        Assert.True(result.IsSuccessful, Format(result));
    }

    [Fact]
    public void GivenFeatures_WhenScanned_ThenDoNotUsePlaywright()
    {
        //Act
        var result = Types.InAssembly(Renderer)
            .That().ResideInNamespace(Features)
            .ShouldNot().HaveDependencyOn("Microsoft.Playwright")
            .GetResult();

        //Assert
        Assert.True(result.IsSuccessful, Format(result));
    }

    private static string Format(NetArchTest.Rules.TestResult result) =>
        $"Violations: {string.Join(", ", result.FailingTypeNames ?? [])}";
}
