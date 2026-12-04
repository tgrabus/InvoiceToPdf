using System.Reflection;
using NetArchTest.Rules;

namespace HtmlToPdf.Tasks.IntegrationTests.Architecture;

[Trait("Category", "Architecture")]
public sealed class SliceConventionTests
{
    private const string Features = "HtmlToPdf.Tasks.Features";

    private static readonly Assembly Module = Assembly.Load("HtmlToPdf.Tasks");

    [Fact]
    public void GivenUseCases_WhenScanned_ThenTheyArePublicSealedClasses()
    {
        //Arrange
        var useCases = Types.InAssembly(Module)
            .That().ResideInNamespace(Features)
            .And().HaveNameEndingWith("UseCase");
        Assert.NotEmpty(useCases.GetTypes());

        //Act
        var result = useCases.Should().BeClasses().And().BePublic().And().BeSealed().GetResult();

        //Assert
        Assert.True(result.IsSuccessful, Format(result));
    }

    [Fact]
    public void GivenSliceTypes_WhenScanned_ThenNoServiceOrDtoSuffixIsUsed()
    {
        //Act
        var result = Types.InAssembly(Module)
            .That().ResideInNamespace(Features)
            .Should().NotHaveNameEndingWith("Service").And().NotHaveNameEndingWith("Dto")
            .GetResult();

        //Assert
        Assert.True(result.IsSuccessful, Format(result));
    }

    private static string Format(NetArchTest.Rules.TestResult result) =>
        $"Violations: {string.Join(", ", result.FailingTypeNames ?? [])}";
}
