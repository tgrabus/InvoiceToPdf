using HtmlToPdf.Api;
using HtmlToPdf.Api.Common;
using HtmlToPdf.Application;
using NetArchTest.Rules;

namespace HtmlToPdf.Architecture.Tests;

public sealed class SliceConventionTests
{
    private const string ApplicationFeatures = "HtmlToPdf.Application.Features";
    private const string ApiFeatures = "HtmlToPdf.Api.Features";

    [Fact]
    public void GivenApplicationFeatures_WhenCheckingUseCases_ThenTheyArePublicSealedClasses()
    {
        // Arrange (Given)
        var useCases = Types.InAssembly(typeof(IApplicationMarker).Assembly)
            .That().ResideInNamespaceStartingWith(ApplicationFeatures)
            .And().HaveNameEndingWith("UseCase");

        // Act (When)
        var result = useCases.Should().BeClasses().And().BeSealed().And().BePublic().GetResult();

        // Assert (Then)
        Assert.True(result.IsSuccessful, Describe(result));
    }

    [Fact]
    public void GivenApplicationAssembly_WhenCheckingNaming_ThenNoServiceOrDtoSuffixIsUsed()
    {
        // Arrange (Given)
        var types = Types.InAssembly(typeof(IApplicationMarker).Assembly);

        // Act (When)
        var result = types.Should().NotHaveNameEndingWith("Service").And().NotHaveNameEndingWith("Dto").GetResult();

        // Assert (Then)
        Assert.True(result.IsSuccessful, Describe(result));
    }

    [Fact]
    public void GivenApplicationFeatures_WhenCheckingSlices_ThenNoSliceDependsOnAnotherSlice()
    {
        // Arrange (Given)
        var assembly = typeof(IApplicationMarker).Assembly;

        // Act (When)
        var violations = FindCrossSliceViolations(assembly, ApplicationFeatures);

        // Assert (Then)
        Assert.Empty(violations);
    }

    [Fact]
    public void GivenApiFeatures_WhenCheckingSlices_ThenNoSliceDependsOnAnotherSlice()
    {
        // Arrange (Given)
        var assembly = typeof(IApiMarker).Assembly;

        // Act (When)
        var violations = FindCrossSliceViolations(assembly, ApiFeatures);

        // Assert (Then)
        Assert.Empty(violations);
    }

    [Fact]
    public void GivenApiFeatures_WhenCheckingEndpoints_ThenEveryEndpointImplementsIEndpoint()
    {
        // Arrange (Given)
        var endpoints = Types.InAssembly(typeof(IApiMarker).Assembly)
            .That().ResideInNamespaceStartingWith(ApiFeatures)
            .And().HaveNameEndingWith("Endpoint");

        // Act (When)
        var result = endpoints.Should().ImplementInterface(typeof(IEndpoint)).And().BeSealed().GetResult();

        // Assert (Then)
        Assert.True(result.IsSuccessful, Describe(result));
    }

    private static string[] FindCrossSliceViolations(System.Reflection.Assembly assembly, string featuresNamespace)
    {
        var slices = assembly.GetTypes()
            .Select(type => type.Namespace)
            .Where(ns => ns is not null && ns.StartsWith($"{featuresNamespace}.", StringComparison.Ordinal))
            .Select(ns => ns!.Split('.')[featuresNamespace.Count(c => c == '.') + 1])
            .Distinct()
            .ToArray();

        var violations = new List<string>();
        foreach (var slice in slices)
        {
            var otherSlices = slices.Where(other => other != slice).Select(other => $"{featuresNamespace}.{other}.").ToArray();
            if (otherSlices.Length == 0)
            {
                continue;
            }

            var result = Types.InAssembly(assembly)
                .That().ResideInNamespaceStartingWith($"{featuresNamespace}.{slice}")
                .Should().NotHaveDependencyOnAny(otherSlices)
                .GetResult();

            violations.AddRange(result.FailingTypeNames ?? []);
        }

        return [.. violations];
    }

    private static string Describe(NetArchTest.Rules.TestResult result) =>
        $"Violations: {string.Join(", ", result.FailingTypeNames ?? [])}";
}
