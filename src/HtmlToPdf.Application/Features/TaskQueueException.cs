namespace HtmlToPdf.Application.Features;

public sealed class TaskQueueException : Exception
{
    public TaskQueueException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
