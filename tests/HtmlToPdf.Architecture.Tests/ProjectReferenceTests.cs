using System.Xml.Linq;

namespace HtmlToPdf.Architecture.Tests;

public sealed class ProjectReferenceTests
{
    public static TheoryData<string, string[]> AllowedReferences => new()
    {
        { "HtmlToPdf.Domain", [] },
        { "HtmlToPdf.Application", ["HtmlToPdf.Domain"] },
        { "HtmlToPdf.Infrastructure", ["HtmlToPdf.Application"] },
        { "HtmlToPdf.Api", ["HtmlToPdf.Infrastructure", "HtmlToPdf.ServiceDefaults"] },
        { "HtmlToPdf.Worker", ["HtmlToPdf.Infrastructure", "HtmlToPdf.ServiceDefaults"] }
    };

    [Theory]
    [MemberData(nameof(AllowedReferences))]
    public void GivenProject_WhenReadingProjectReferences_ThenOnlyAllowedProjectsAreReferenced(
        string projectName,
        string[] expectedReferences)
    {
        // Arrange (Given)
        var projectFile = Path.Combine(FindRepositoryRoot(), "src", projectName, $"{projectName}.csproj");

        // Act (When)
        var actualReferences = XDocument.Load(projectFile)
            .Descendants("ProjectReference")
            .Select(reference => Path.GetFileNameWithoutExtension((string)reference.Attribute("Include")!))
            .Order()
            .ToArray();

        // Assert (Then)
        Assert.Equal(expectedReferences.Order().ToArray(), actualReferences);
    }

    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && directory.GetFiles("*.slnx").Length == 0)
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? throw new InvalidOperationException("Solution file not found.");
    }
}
