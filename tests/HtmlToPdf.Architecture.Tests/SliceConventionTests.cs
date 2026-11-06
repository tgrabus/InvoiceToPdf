using HtmlToPdf.Tasks.Infrastructure.Renderer;
using NetArchTest.Rules;

namespace HtmlToPdf.Architecture.Tests;

[Trait("Category", "Architecture")]
public sealed class SliceConventionTests
{
    private const string FeaturesNamespace = "HtmlToPdf.Tasks.Features";

    [Fact]
    public void GivenTaskFeatures_WhenCheckingUseCases_ThenTheyArePublicSealedClasses()
    {
        // Arrange (Given)
        var useCases = typeof(DependencyInjection).Assembly.GetTypes()
            .Where(type => type.Namespace?.StartsWith(FeaturesNamespace + ".", StringComparison.Ordinal) == true &&
                type.Name.EndsWith("UseCase", StringComparison.Ordinal))
            .ToArray();

        // Act (When)
        var violations = useCases.Where(type => !type.IsClass || !type.IsSealed || !type.IsPublic).ToArray();

        // Assert (Then)
        Assert.NotEmpty(useCases);
        Assert.Empty(violations);
    }

    [Fact]
    public void GivenTaskFeatures_WhenCheckingNaming_ThenNoServiceOrDtoSuffixIsUsed()
    {
        // Arrange (Given)
        var types = Types.InAssembly(typeof(DependencyInjection).Assembly)
            .That().ResideInNamespaceStartingWith(FeaturesNamespace);

        // Act (When)
        var result = types.Should().NotHaveNameEndingWith("Service").And().NotHaveNameEndingWith("Dto").GetResult();

        // Assert (Then)
        Assert.True(result.IsSuccessful, Describe(result));
    }

    [Fact]
    public void GivenTaskFeatures_WhenCheckingSlices_ThenNoSliceDependsOnAnotherSlice()
    {
        // Arrange (Given)
        var assembly = typeof(DependencyInjection).Assembly;
        var slices = assembly.GetTypes()
            .Select(type => type.Namespace)
            .Where(ns => ns?.StartsWith(FeaturesNamespace + ".", StringComparison.Ordinal) == true)
            .Select(ns => ns![(FeaturesNamespace.Length + 1)..].Split('.')[0])
            .Distinct()
            .ToArray();
        Assert.NotEmpty(slices);

        // Act (When)
        var violations = new List<string>();
        foreach (var slice in slices)
        {
            var otherSlices = slices.Where(other => other != slice)
                .Select(other => $"{FeaturesNamespace}.{other}").ToArray();
            if (otherSlices.Length == 0)
            {
                continue;
            }

            var result = Types.InAssembly(assembly)
                .That().ResideInNamespaceStartingWith($"{FeaturesNamespace}.{slice}")
                .Should().NotHaveDependencyOnAny(otherSlices)
                .GetResult();
            violations.AddRange(result.FailingTypeNames ?? []);
        }

        // Assert (Then)
        Assert.Empty(violations);
    }

    private static string Describe(NetArchTest.Rules.TestResult result) =>
        $"Violations: {string.Join(", ", result.FailingTypeNames ?? [])}";
}
