using HtmlToPdf.Tasks.Shared.Results;
using HtmlToPdf.Tasks.Shared.UseCases;

namespace HtmlToPdf.Tasks.Features.SubmitTask;

internal sealed class HtmlDocumentTooLargeException() : ValidationException(Error.PayloadTooLarge(
    "document_too_large", "The submitted HTML document exceeds the maximum allowed size of 1 MB."));
