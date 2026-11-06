using Azure;
using Azure.Data.Tables;
using HtmlToPdf.Tasks.Features.GetTaskStatus;
using HtmlToPdf.Tasks.Features.ProcessTask;
using HtmlToPdf.Tasks.Features.SubmitTask;
using HtmlToPdf.Tasks.Shared.UseCases;
using HtmlToPdf.Tasks.Domain;

namespace HtmlToPdf.Tasks.Infrastructure.TaskStorage;

public sealed class AzureTableTaskStore : ITaskStatusStore, ISubmitTaskStore, IProcessTaskStore
{
    private const string RowKey = "task";

    private readonly TableClient _table = default!;


    public AzureTableTaskStore(TableClient tableClient)
    {
        _table = tableClient;
        _table.CreateIfNotExists();
    }

    public async Task<HtmlToPdfTask?> FindTaskAsync(
        TaskId taskId,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await _table.GetEntityIfExistsAsync<TaskEntity>(
                GetPartitionKey(taskId),
                RowKey,
                cancellationToken: cancellationToken);

            if (!response.HasValue)
            {
                return null;
            }

            return TaskEntity.ToDomain(response.Value!);
        }
        catch (RequestFailedException exception) when (exception.Status is 0 or 408 or 429 or 500 or 502 or 503 or 504)
        {
            throw new UnavailableException(
                "submission_storage_unavailable",
                "The pending task could not be retrieved.",
                exception);
        }
    }

    public async Task CreateTaskAsync(HtmlToPdfTask task, CancellationToken cancellationToken)
    {
        try
        {
            var entity = TaskEntity.From(task);

            await _table.AddEntityAsync(entity, cancellationToken);
        }
        catch (RequestFailedException exception) when (exception.Status is 0 or 408 or 429 or 500 or 502 or 503 or 504)
        {
            throw new UnavailableException(
                "submission_storage_unavailable",
                "The pending task could not be retained.",
                exception);
        }
    }

    public async Task UpdateTaskAsync(HtmlToPdfTask task, CancellationToken cancellationToken)
    {
        await _table.UpdateEntityAsync(TaskEntity.From(task), ETag.All, TableUpdateMode.Replace, cancellationToken);
    }

    private static string GetPartitionKey(TaskId taskId) => taskId.Value.ToString("N");
}
