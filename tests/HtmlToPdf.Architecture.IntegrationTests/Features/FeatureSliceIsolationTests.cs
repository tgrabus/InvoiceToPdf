using System.Reflection;
using System.Text.RegularExpressions;
using NetArchTest.Rules;

namespace HtmlToPdf.Architecture.IntegrationTests.Features;

[Trait("Category", "Architecture")]
public sealed class FeatureSliceIsolationTests
{
    [Theory]
    [InlineData("HtmlToPdf.Tasks", "HtmlToPdf.Tasks.Features")]
    [InlineData("HtmlToPdf.Renderer", "HtmlToPdf.Renderer.Features")]
    public void GivenFeatureSlice_WhenScanned_ThenDoesNotDependOnSiblingSlices(string module, string slicesRoot)
    {
        //Arrange
        var assembly = Assembly.Load(module);
        var slices = assembly.GetTypes()
            .Select(type => type.Namespace)
            .Where(ns => ns is not null && ns.StartsWith(slicesRoot + ".", StringComparison.Ordinal))
            .Select(ns => $"{slicesRoot}.{ns![(slicesRoot.Length + 1)..].Split('.')[0]}")
            .Distinct()
            .ToArray();
        Assert.NotEmpty(slices);

        //Act
        var violations = slices
            .Select(slice => (Slice: slice, Result: Types.InAssembly(assembly)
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
