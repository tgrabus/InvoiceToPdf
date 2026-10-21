namespace HtmlToPdf.Infrastructure.Configuration;

/// <summary>
/// Configuration for the Azure Blob-backed HTML store.
/// </summary>
public sealed class AzureBlobHtmlStoreOptions
{
    /// <summary>
    /// The configuration section containing the HTML store settings.
    /// </summary>
    public const string SectionName = "AzureBlobHtmlStore";

    /// <summary>
    /// Gets the name of the blob container used to retain submitted HTML.
    /// </summary>
    public string ContainerName { get; init; } = string.Empty;
}
