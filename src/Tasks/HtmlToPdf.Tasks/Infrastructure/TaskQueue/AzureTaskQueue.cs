using HtmlToPdf.Tasks.Features.SubmitTask;
using HtmlToPdf.Tasks.Shared.UseCases;
using Azure;
using Azure.Storage.Queues;
using HtmlToPdf.Tasks.Domain;

namespace HtmlToPdf.Tasks.Infrastructure.TaskQueue;

public sealed class AzureTaskQueue(QueueClient queueClient) : ITaskQueue
{
    private readonly QueueClient _queueClient = queueClient;

    public async Task EnqueueAsync(TaskId taskId, CancellationToken cancellationToken)
    {
        try
        {
            await _queueClient.SendMessageAsync(
                taskId.Value.ToString("N"),
                cancellationToken);
        }
        catch (RequestFailedException exception) when (exception.Status is 0 or 408 or 429 or 500 or 502 or 503 or 504)
        {
            throw new UnavailableException(
                "processing_handover_failed",
                "The task could not be handed over for processing.",
                exception);
        }
    }
}
