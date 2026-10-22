namespace HtmlToPdf.Domain;

public sealed class HtmlToPdfTask
{
    public TaskId TaskId { get; private set; }

    public string Status { get; private set; }

    public DateTimeOffset AcceptedAt { get; private set;}

    public HtmlToPdfTask(TaskId taskId, DateTimeOffset acceptedAt, string status)
    {
        TaskId = taskId;
        Status = status;
        AcceptedAt = acceptedAt;
    }

    public static HtmlToPdfTask CreatePending(TaskId taskId, DateTimeOffset acceptedAt)
    {
        return new HtmlToPdfTask(taskId, acceptedAt, "Pending");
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
