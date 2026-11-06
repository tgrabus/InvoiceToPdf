using HtmlToPdf.Tasks.Shared.Results;

namespace HtmlToPdf.Tasks.Shared.UseCases;

public class UnavailableException : UseCaseException
{
    public UnavailableException(string message, Exception? innerException = null)
        : this("dependency_unavailable", message, innerException)
    {
    }

    public UnavailableException(string code, string message, Exception? innerException = null)
        : base(Error.Unavailable(code, message), innerException)
    {
    }

}
