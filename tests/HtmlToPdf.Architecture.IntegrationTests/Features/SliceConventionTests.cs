using System.Reflection;
using NetArchTest.Rules;

namespace HtmlToPdf.Architecture.IntegrationTests.Features;

[Trait("Category", "Architecture")]
public sealed class SliceConventionTests
{
    [Theory]
    [InlineData("HtmlToPdf.Tasks")]
    [InlineData("HtmlToPdf.Renderer")]
    public void GivenUseCases_WhenScanned_ThenTheyArePublicSealedClasses(string module)
    {
        //Arrange
        var useCases = Types.InAssembly(Assembly.Load(module))
            .That().ResideInNamespace($"{module}.Features")
            .And().HaveNameEndingWith("UseCase");
        Assert.NotEmpty(useCases.GetTypes());

        //Act
        var result = useCases.Should().BeClasses().And().BePublic().And().BeSealed().GetResult();

        //Assert
        Assert.True(result.IsSuccessful, Format(result));
    }

    [Theory]
    [InlineData("HtmlToPdf.Tasks")]
    [InlineData("HtmlToPdf.Renderer")]
    public void GivenSliceTypes_WhenScanned_ThenNoServiceOrDtoSuffixIsUsed(string module)
    {
        //Act
        var result = Types.InAssembly(Assembly.Load(module))
            .That().ResideInNamespace($"{module}.Features")
            .Should().NotHaveNameEndingWith("Service").And().NotHaveNameEndingWith("Dto")
            .GetResult();

        //Assert
        Assert.True(result.IsSuccessful, Format(result));
    }

    private static string Format(NetArchTest.Rules.TestResult result) =>
        $"Violations: {string.Join(", ", result.FailingTypeNames ?? [])}";
}
