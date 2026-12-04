using HtmlToPdf.Tasks.Shared.Results;

namespace HtmlToPdf.Tasks.Shared.UseCases;

public class ValidationException : UseCaseException
{
    public ValidationException(string message, Exception? innerException = null)
        : this("validation_failed", message, innerException)
    {
    }

    public ValidationException(string code, string message, Exception? innerException = null)
        : this(Error.Validation(code, message), innerException)
    {
    }

    protected ValidationException(Error error, Exception? innerException = null)
        : base(error, innerException)
    {
    }
}
