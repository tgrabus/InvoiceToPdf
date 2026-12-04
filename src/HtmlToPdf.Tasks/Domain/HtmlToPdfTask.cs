namespace HtmlToPdf.Tasks.Domain;

public sealed class HtmlToPdfTask
{
    public TaskId TaskId { get; private set; }

    public HtmlToPdfTaskStatus Status { get; private set; }

    public string? PdfBlobName { get; private set; }

    public void MarkProcessing() => Status = HtmlToPdfTaskStatus.Processing;

    public void MarkSucceeded(string pdfBlobName)
    {
        PdfBlobName = pdfBlobName;
        Status = HtmlToPdfTaskStatus.Succeeded;
    }

    public DateTimeOffset AcceptedAt { get; private set;}

    public HtmlToPdfTask(TaskId taskId, DateTimeOffset acceptedAt, HtmlToPdfTaskStatus status, string? pdfBlobName = null)
    {
        TaskId = taskId;
        Status = status;
        PdfBlobName = pdfBlobName;
        AcceptedAt = acceptedAt;
    }

    public static HtmlToPdfTask CreatePending(TaskId taskId, DateTimeOffset acceptedAt)
    {
        return new HtmlToPdfTask(taskId, acceptedAt, HtmlToPdfTaskStatus.Pending);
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
