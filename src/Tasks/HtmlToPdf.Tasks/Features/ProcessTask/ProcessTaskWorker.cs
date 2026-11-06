using HtmlToPdf.Tasks.Shared.Results;
using HtmlToPdf.Tasks.Shared.UseCases;

namespace HtmlToPdf.Tasks.Features.ProcessTask;

internal sealed class ProcessTaskWorker(
    ITaskConsumer taskConsumer,
    IServiceScopeFactory scopeFactory,
    TimeProvider timeProvider,
    ILogger<ProcessTaskWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await taskConsumer.ConsumeAsync(OnMessageCallback, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Task consumer failed.");
                await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
            }
        }
    }

    private async Task<Result<Unit>> OnMessageCallback(QueueMessage message, CancellationToken cancellationToken)
    {
        if (!Guid.TryParseExact(message.MessageText, "N", out var taskId))
        {
            return Result<Unit>.Failure(
                Error.Validation("process_task.invalid_message_body", "Message body is not a valid task id."));
        }

        var command = new ProcessTaskCommand(
            taskId,
            message.InsertedOn,
            timeProvider.GetUtcNow(),
            message.DequeueCount);

        await using var scope = scopeFactory.CreateAsyncScope();
        var handler = scope.ServiceProvider.GetRequiredService<IUseCase<ProcessTaskCommand, Unit>>();
        return await handler.HandleAsync(command, cancellationToken);
    }
}
