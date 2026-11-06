namespace HtmlToPdf.Tasks.Infrastructure.TaskStorage;

public sealed class TaskStorageOptions
{
    public const string SectionName = "TaskStorage";

    public string TableName { get; set; } = "tasks";
}
