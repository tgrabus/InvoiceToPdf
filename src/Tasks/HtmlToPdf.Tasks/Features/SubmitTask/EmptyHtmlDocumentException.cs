using HtmlToPdf.Tasks.Shared.UseCases;

namespace HtmlToPdf.Tasks.Features.SubmitTask;

internal sealed class EmptyHtmlDocumentException() : ValidationException(
    "empty_document", "The submitted HTML document must not be empty.");
