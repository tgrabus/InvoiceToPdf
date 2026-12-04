using System.Reflection;
using System.Text.RegularExpressions;
using NetArchTest.Rules;

namespace HtmlToPdf.Tasks.IntegrationTests.Architecture;

[Trait("Category", "Architecture")]
public sealed class FeatureSliceIsolationTests
{
    private const string SlicesRoot = "HtmlToPdf.Tasks.Features";

    private static readonly Assembly Module = Assembly.Load("HtmlToPdf.Tasks");

    [Fact]
    public void GivenFeatureSlice_WhenScanned_ThenDoesNotDependOnSiblingSlices()
    {
        //Arrange
        var slices = Module.GetTypes()
            .Select(type => type.Namespace)
            .Where(ns => ns is not null && ns.StartsWith(SlicesRoot + ".", StringComparison.Ordinal))
            .Select(ns => $"{SlicesRoot}.{ns![(SlicesRoot.Length + 1)..].Split('.')[0]}")
            .Distinct()
            .ToArray();
        Assert.NotEmpty(slices);

        //Act
        var violations = slices
            .Select(slice => (Slice: slice, Result: Types.InAssembly(Module)
                .That().ResideInNamespaceMatching($@"^{Regex.Escape(slice)}(\..+)?$")
                .ShouldNot().HaveDependencyOnAny(slices.Where(other => other != slice).ToArray())
                .GetResult()))
            .Where(check => !check.Result.IsSuccessful)
            .Select(check => $"{check.Slice}: {string.Join(", ", check.Result.FailingTypeNames ?? [])}")
            .ToArray();

        //Assert
        Assert.True(violations.Length == 0, $"Slices depend on sibling slices. Violations: {string.Join("; ", violations)}");
    }
}
