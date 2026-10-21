namespace HtmlToPdf.Domain;

public sealed class HtmlToPdfTask
{
    public TaskId TaskId { get; }

    public string Status { get; }

    public DateTimeOffset AcceptedAt { get; }

    public HtmlToPdfTask(TaskId taskId, DateTimeOffset acceptedAt)
    {
        TaskId = taskId;
        Status = "Pending";
        AcceptedAt = acceptedAt;
    }
}

public sealed record TaskId
{
    public Guid Value { get; }

    public TaskId()
        : this(Guid.NewGuid())
    {
    }

    public TaskId(Guid value)
    {
        Value = value;
    }
}
