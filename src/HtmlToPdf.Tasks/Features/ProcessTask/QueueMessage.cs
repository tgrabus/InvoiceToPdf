namespace HtmlToPdf.Tasks.Features.ProcessTask;

public sealed record QueueMessage(
    string MessageText, string MessageId,
    DateTimeOffset InsertedOn, DateTimeOffset ReceivedOn,
    int DequeueCount);
