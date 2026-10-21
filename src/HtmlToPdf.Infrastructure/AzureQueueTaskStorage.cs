using Azure;
using Azure.Storage.Queues;
using HtmlToPdf.Application.Features;
using HtmlToPdf.Domain;

namespace HtmlToPdf.Infrastructure;

public sealed class AzureQueueTaskStorage(QueueClient queueClient) : ITaskQueue
{
    private readonly QueueClient _queueClient = queueClient;

    public async Task EnqueueAsync(HtmlToPdfTask task, CancellationToken cancellationToken)
    {
        try
        {
            await _queueClient.SendMessageAsync(
                task.TaskId.Value.ToString("N"),
                cancellationToken);
        }
        catch (RequestFailedException exception) when (!cancellationToken.IsCancellationRequested)
        {
            throw new TaskQueueException(
                "The task could not be handed over for processing.",
                exception);
        }
    }
}
