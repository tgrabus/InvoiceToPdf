namespace HtmlToPdf.Tasks.Tests.Shared.Fakes;

public sealed class FixedTimeProvider(DateTimeOffset utcNow) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => utcNow;
}
