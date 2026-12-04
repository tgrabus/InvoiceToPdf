using System.Reflection;
using NetArchTest.Rules;

namespace HtmlToPdf.Tasks.IntegrationTests.Architecture;

[Trait("Category", "Architecture")]
public sealed class ModuleIsolationTests
{
    private const string OtherModule = "HtmlToPdf.Renderer";

    private static readonly Assembly Module = Assembly.Load("HtmlToPdf.Tasks");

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
            $"HtmlToPdf.Tasks depends on {OtherModule}. Violations: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }
}
