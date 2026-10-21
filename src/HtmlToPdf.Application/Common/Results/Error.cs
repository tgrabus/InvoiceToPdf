namespace HtmlToPdf.Application.Common.Results;

public enum ErrorKind
{
    /// <summary>An operation failed unexpectedly.</summary>
    Failure = 0,
    /// <summary>The request failed input validation.</summary>
    Validation,
    /// <summary>The requested resource was not found.</summary>
    NotFound,
    /// <summary>A required dependency is unavailable.</summary>
    Unavailable,
    PayloadTooLarge
}

public sealed record Error(string Code, string Message, ErrorKind Kind)
{
    public static readonly Error None = new(string.Empty, string.Empty, ErrorKind.Failure);

    public static Error Failure(string code, string message) => new(code, message, ErrorKind.Failure);

    public static Error Validation(string code, string message) => new(code, message, ErrorKind.Validation);

    public static Error NotFound(string code, string message) => new(code, message, ErrorKind.NotFound);

    public static Error PayloadTooLarge(string code, string message) => new(code, message, ErrorKind.PayloadTooLarge);

    public static Error Unavailable(string code, string message) => new(code, message, ErrorKind.Unavailable);
}
