namespace HtmlToPdf.Application.Features;

public sealed class SubmissionStorageException : Exception
{
    public SubmissionStorageException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
