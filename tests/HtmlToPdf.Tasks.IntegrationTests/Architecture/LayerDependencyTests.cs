using System.Reflection;
using NetArchTest.Rules;

namespace HtmlToPdf.Tasks.IntegrationTests.Architecture;

[Trait("Category", "Architecture")]
public sealed class LayerDependencyTests
{
    private const string Features = "HtmlToPdf.Tasks.Features";
    private const string Infrastructure = "HtmlToPdf.Tasks.Infrastructure";

    private static readonly Assembly Module = Assembly.Load("HtmlToPdf.Tasks");

    [Fact]
    public void GivenFeatures_WhenScanned_ThenDoNotDependOnInfrastructure()
    {
        //Act
        var result = Types.InAssembly(Module)
            .That().ResideInNamespace(Features)
            .ShouldNot().HaveDependencyOn(Infrastructure)
            .GetResult();

        //Assert
        Assert.True(result.IsSuccessful, Format(result));
    }

    private static string Format(NetArchTest.Rules.TestResult result) =>
        $"Violations: {string.Join(", ", result.FailingTypeNames ?? [])}";
}
