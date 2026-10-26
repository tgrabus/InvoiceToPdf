using Azure;
using Azure.Data.Tables;
using HtmlToPdf.Application.Features;
using HtmlToPdf.Domain;

namespace HtmlToPdf.Infrastructure;

public sealed class AzureTableTaskStore : ITaskStore
{
    private const string TableName = "tasks";
    private const string RowKey = "task";

    private readonly TableClient _table = default!;


    public AzureTableTaskStore(TableServiceClient tableServiceClient)
    {
        _table = tableServiceClient.GetTableClient(TableName);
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
        catch (RequestFailedException exception) when (exception.Status == 404)
        {
            return null;
        }
        catch (RequestFailedException exception)
        {
            throw new SubmissionStorageException(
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
        catch (RequestFailedException exception)
        {
            throw new SubmissionStorageException(
                "The pending task could not be retained.",
                exception);
        }
    }

    private static string GetPartitionKey(TaskId taskId) => taskId.Value.ToString("N");
}
