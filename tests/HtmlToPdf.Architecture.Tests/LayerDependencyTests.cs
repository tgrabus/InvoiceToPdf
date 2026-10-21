using System.Reflection;
using HtmlToPdf.Api;
using HtmlToPdf.Application;
using HtmlToPdf.Domain;
using HtmlToPdf.Infrastructure;
using HtmlToPdf.Worker;
using NetArchTest.Rules;

namespace HtmlToPdf.Architecture.Tests;

public sealed class LayerDependencyTests
{
    private const string DomainNamespace = "HtmlToPdf.Domain";
    private const string ApplicationNamespace = "HtmlToPdf.Application";
    private const string InfrastructureNamespace = "HtmlToPdf.Infrastructure";
    private const string ApiNamespace = "HtmlToPdf.Api";
    private const string WorkerNamespace = "HtmlToPdf.Worker";

    private static readonly string[] FrameworkNamespaces =
    [
        "Azure",
        "Microsoft.AspNetCore",
        "Microsoft.Extensions",
        "System.Net.Http"
    ];

    private static readonly Assembly DomainAssembly = typeof(IDomainMarker).Assembly;
    private static readonly Assembly ApplicationAssembly = typeof(IApplicationMarker).Assembly;
    private static readonly Assembly InfrastructureAssembly = typeof(IInfrastructureMarker).Assembly;
    private static readonly Assembly ApiAssembly = typeof(IApiMarker).Assembly;
    private static readonly Assembly WorkerAssembly = typeof(IWorkerMarker).Assembly;

    [Fact]
    public void GivenDomainAssembly_WhenCheckingDependencies_ThenNoOuterLayerIsUsed()
    {
        // Arrange (Given)
        var types = Types.InAssembly(DomainAssembly);

        // Act (When)
        var result = types
            .Should().NotHaveDependencyOnAny(ApplicationNamespace, InfrastructureNamespace, ApiNamespace, WorkerNamespace)
            .GetResult();

        // Assert (Then)
        Assert.True(result.IsSuccessful, Describe(result));
    }

    [Fact]
    public void GivenDomainAssembly_WhenCheckingFrameworkUsage_ThenOnlyBclIsUsed()
    {
        // Arrange (Given)
        var types = Types.InAssembly(DomainAssembly);

        // Act (When)
        var result = types.Should().NotHaveDependencyOnAny(FrameworkNamespaces).GetResult();

        // Assert (Then)
        Assert.True(result.IsSuccessful, Describe(result));
    }

    [Fact]
    public void GivenDomainAssembly_WhenCheckingClasses_ThenAllAreSealed()
    {
        // Arrange (Given)
        var classes = Types.InAssembly(DomainAssembly).That().AreClasses().And().AreNotAbstract();

        // Act (When)
        var result = classes.Should().BeSealed().GetResult();

        // Assert (Then)
        Assert.True(result.IsSuccessful, Describe(result));
    }

    [Fact]
    public void GivenApplicationAssembly_WhenCheckingDependencies_ThenOnlyDomainIsUsed()
    {
        // Arrange (Given)
        var types = Types.InAssembly(ApplicationAssembly);

        // Act (When)
        var result = types
            .Should().NotHaveDependencyOnAny(InfrastructureNamespace, ApiNamespace, WorkerNamespace)
            .GetResult();

        // Assert (Then)
        Assert.True(result.IsSuccessful, Describe(result));
    }

    [Fact]
    public void GivenApplicationAssembly_WhenCheckingFrameworkUsage_ThenNoHostingOrCloudSdkIsUsed()
    {
        // Arrange (Given)
        var types = Types.InAssembly(ApplicationAssembly);

        // Act (When)
        var result = types.Should().NotHaveDependencyOnAny(FrameworkNamespaces).GetResult();

        // Assert (Then)
        Assert.True(result.IsSuccessful, Describe(result));
    }

    [Fact]
    public void GivenInfrastructureAssembly_WhenCheckingDependencies_ThenNoHostIsUsed()
    {
        // Arrange (Given)
        var types = Types.InAssembly(InfrastructureAssembly);

        // Act (When)
        var result = types.Should().NotHaveDependencyOnAny(ApiNamespace, WorkerNamespace).GetResult();

        // Assert (Then)
        Assert.True(result.IsSuccessful, Describe(result));
    }

    [Fact]
    public void GivenApiAssembly_WhenCheckingDependencies_ThenWorkerIsNotUsed()
    {
        // Arrange (Given)
        var types = Types.InAssembly(ApiAssembly);

        // Act (When)
        var result = types.Should().NotHaveDependencyOn(WorkerNamespace).GetResult();

        // Assert (Then)
        Assert.True(result.IsSuccessful, Describe(result));
    }

    [Fact]
    public void GivenWorkerAssembly_WhenCheckingDependencies_ThenApiIsNotUsed()
    {
        // Arrange (Given)
        var types = Types.InAssembly(WorkerAssembly);

        // Act (When)
        var result = types.Should().NotHaveDependencyOn(ApiNamespace).GetResult();

        // Assert (Then)
        Assert.True(result.IsSuccessful, Describe(result));
    }

    private static string Describe(NetArchTest.Rules.TestResult result) =>
        $"Violations: {string.Join(", ", result.FailingTypeNames ?? [])}";
}
