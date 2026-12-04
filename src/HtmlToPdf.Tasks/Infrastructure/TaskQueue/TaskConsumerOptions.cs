namespace HtmlToPdf.Tasks.Infrastructure.TaskQueue;

public sealed class TaskConsumerOptions
{
    public const string SectionName = "TaskConsumer";

    public int VisibilitySeconds { get; set; } = 300;

    public int EmptyQueueDelay { get; set; } = 1;
}
