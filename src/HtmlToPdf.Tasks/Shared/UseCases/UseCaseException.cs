using HtmlToPdf.Tasks.Shared.Results;

namespace HtmlToPdf.Tasks.Shared.UseCases;

public abstract class UseCaseException : Exception
{
    protected UseCaseException(Error error, Exception? innerException = null)
        : base(error.Message, innerException)
    {
        Error = error;
    }

    public Error Error { get; }
}
