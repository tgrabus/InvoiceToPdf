using System.Text;
using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Blobs.Specialized;
using HtmlToPdf.Application.Features;
using HtmlToPdf.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace HtmlToPdf.Infrastructure;

public sealed class AzureBlobHtmlStore([FromKeyedServices(DependencyInjection.AzureBlobHtmlStoreContainerName)] BlobContainerClient containerClient) : IHtmlStore
{
    private const int BlockSizeBytes = 64 * 1024;


    public async Task<Stream?> OpenReadAsync(
        TaskId taskId,
        CancellationToken cancellationToken)
    {
        var blob = containerClient.GetBlobClient(GetBlobName(taskId));

        try
        {
            return await blob.OpenReadAsync(cancellationToken: cancellationToken);
        }
        catch (RequestFailedException exception) when (exception.Status == 404)
        {
            return null;
        }
        catch (RequestFailedException exception)
        {
            throw new SubmissionStorageException(
                "The retained document could not be opened.",
                exception);
        }
    }

    public async Task StoreHtmlAsync(
        TaskId taskId,
        Stream htmlFileStream,
        CancellationToken cancellationToken)
    {
        var blob = containerClient.GetBlockBlobClient(GetBlobName(taskId));
        var blockIds = new List<string>();
        var buffer = new byte[BlockSizeBytes];

        try
        {
            while (true)
            {
                int bytesRead = await htmlFileStream.ReadAsync(buffer, cancellationToken);
                if (bytesRead == 0)
                {
                    break;
                }

                string blockId = Convert.ToBase64String(
                    Encoding.UTF8.GetBytes(blockIds.Count.ToString("D8")));

                using var blockContent = new MemoryStream(
                    buffer,
                    index: 0,
                    count: bytesRead,
                    writable: false);

                await blob.StageBlockAsync(
                    blockId,
                    blockContent,
                    cancellationToken: cancellationToken);
                blockIds.Add(blockId);
            }

            await blob.CommitBlockListAsync(
                blockIds,
                new CommitBlockListOptions
                {
                    HttpHeaders = new BlobHttpHeaders { ContentType = "text/html" }
                },
                cancellationToken);
        }
        catch (RequestFailedException exception)
        {
            throw new SubmissionStorageException(
                "The submitted document could not be retained.",
                exception);
        }
    }

    private static string GetBlobName(TaskId taskId) => taskId.Value.ToString("N");
}
