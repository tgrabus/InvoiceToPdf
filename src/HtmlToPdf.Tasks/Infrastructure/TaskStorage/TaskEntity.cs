using Azure;
using Azure.Data.Tables;
using HtmlToPdf.Tasks.Domain;

namespace HtmlToPdf.Tasks.Infrastructure.TaskStorage;

public sealed class TaskEntity : ITableEntity
{
    public string PartitionKey { get; set; } = default!;
    public string RowKey { get; set; } = default!;
    public DateTimeOffset AcceptedAt { get; set; }
    public string Status { get; set; } = default!;
    public string? PdfBlobName { get; set; }
    public ETag ETag { get; set; }
    public DateTimeOffset? Timestamp { get; set; }

    public static TaskEntity From(HtmlToPdfTask task)
    {
        return new TaskEntity
        {
            PartitionKey = task.TaskId.Value.ToString("N"),
            RowKey = "task",
            AcceptedAt = task.AcceptedAt,
            Status = task.Status.Name,
            PdfBlobName = task.PdfBlobName
        };
    }

    public static HtmlToPdfTask ToDomain(TaskEntity entity)
    {
        return new HtmlToPdfTask(new TaskId(Guid.Parse(entity.PartitionKey)), entity.AcceptedAt, HtmlToPdfTaskStatus.FromStableName(entity.Status), entity.PdfBlobName);
    }
}
