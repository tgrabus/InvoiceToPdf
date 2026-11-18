using System.Reflection;
using NetArchTest.Rules;

namespace HtmlToPdf.Architecture.IntegrationTests.Modules;

[Trait("Category", "Architecture")]
public sealed class ModuleIsolationTests
{
    private static readonly string[] Modules =
    [
        "HtmlToPdf.Tasks",
        "HtmlToPdf.Renderer"
    ];

    [Theory]
    [InlineData("HtmlToPdf.Tasks")]
    [InlineData("HtmlToPdf.Renderer")]
    public void GivenModule_WhenScanned_ThenDoesNotDependOnOtherModules(string module)
    {
        //Arrange
        var otherModules = Modules.Where(other => other != module).ToArray();

        //Act
        var result = Types.InAssembly(Assembly.Load(module))
            .ShouldNot().HaveDependencyOnAny(otherModules)
            .GetResult();

        //Assert
        Assert.True(
            result.IsSuccessful,
            $"{module} depends on {string.Join(", ", otherModules)}. Violations: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }
}
