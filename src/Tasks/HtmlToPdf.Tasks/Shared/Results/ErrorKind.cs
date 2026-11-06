namespace HtmlToPdf.Tasks.Shared.Results;

public enum ErrorKind
{
    None = 0,
    Failure,
    Validation,
    NotFound,
    PayloadTooLarge,
    Unavailable
    
}
