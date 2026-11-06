using Azure.Storage.Queues;
using HtmlToPdf.Tasks.Features.ProcessTask;
using HtmlToPdf.Tasks.Shared.Results;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HtmlToPdf.Tasks.Infrastructure.TaskQueue;

public sealed class AzureTaskConsumer(
    QueueClient queue,
    ILogger<AzureTaskConsumer> logger,
    IOptions<TaskConsumerOptions> options,
    TimeProvider timeProvider) : ITaskConsumer
{
    public async Task ConsumeAsync(
        Func<QueueMessage, CancellationToken, Task<Result<Unit>>> handler,
        CancellationToken cancellationToken)
    {
        var visibilityTimeout = TimeSpan.FromSeconds(options.Value.VisibilitySeconds);
        var message = (await queue.ReceiveMessageAsync(visibilityTimeout: visibilityTimeout, cancellationToken: cancellationToken)).Value;

        if (message is null)
        {
            var emptyQueueDelay = TimeSpan.FromSeconds(options.Value.EmptyQueueDelay);
            await Task.Delay(emptyQueueDelay, cancellationToken);
            return;
        }

        logger.LogInformation("Message {MessageId} received", message.MessageId);

        var queueMessage = new QueueMessage(
            MessageText:message.MessageText,
            MessageId:message.MessageId,
            InsertedOn:message.InsertedOn!.Value,
            ReceivedOn: timeProvider.GetUtcNow(),
            DequeueCount:(int)message.DequeueCount);

        Result<Unit> result = await handler(queueMessage, cancellationToken);

        if (result.IsFailure)
        {
            // TODO: After 3rd failure, move the message to a dead letter queue or take other action.
            logger.LogError("Message processing failed. MessageId={MessageId} Error={Error}", message.MessageId, result.Error.Code);
            return;
        }

        await queue.DeleteMessageAsync(message.MessageId, message.PopReceipt, cancellationToken);
        logger.LogInformation("Message {MessageId} processed", message.MessageId);
    }
}
