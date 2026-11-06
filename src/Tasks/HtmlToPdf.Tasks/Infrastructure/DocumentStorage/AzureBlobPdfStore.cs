using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using HtmlToPdf.ServiceDefaults;
using HtmlToPdf.Tasks.Features.ProcessTask;
using HtmlToPdf.Tasks.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace HtmlToPdf.Tasks.Infrastructure.DocumentStorage;

public sealed class AzureBlobPdfStore([FromKeyedServices(StorageConnectionNames.PdfContainer)] BlobContainerClient container) : IPdfStore
{
    public async Task<string> StoreAsync(TaskId taskId, byte[] pdf, CancellationToken cancellationToken)
    {
        if (pdf.Length == 0)
        {
            throw new ArgumentException("PDF must not be empty.", nameof(pdf));
        }

        string blobName = $"{taskId.Value:N}.pdf";
        using var content = new MemoryStream(pdf, writable: false);
        await container.GetBlobClient(blobName).UploadAsync(
            content,
            new BlobUploadOptions
            {
                HttpHeaders = new BlobHttpHeaders { ContentType = "application/pdf" }
            },
            cancellationToken);

        return blobName;
    }
}
