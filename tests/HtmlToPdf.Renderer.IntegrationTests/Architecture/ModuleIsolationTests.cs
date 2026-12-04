using System.Reflection;
using NetArchTest.Rules;

namespace HtmlToPdf.Renderer.IntegrationTests.Architecture;

[Trait("Category", "Architecture")]
public sealed class ModuleIsolationTests
{
    private const string OtherModule = "HtmlToPdf.Tasks";

    private static readonly Assembly Module = Assembly.Load("HtmlToPdf.Renderer");

    [Fact]
    public void GivenModule_WhenScanned_ThenDoesNotDependOnOtherModules()
    {
        //Act
        var result = Types.InAssembly(Module)
            .ShouldNot().HaveDependencyOn(OtherModule)
            .GetResult();

        //Assert
        Assert.True(
            result.IsSuccessful,
            $"HtmlToPdf.Renderer depends on {OtherModule}. Violations: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }
}
