namespace HtmlToPdf.Tasks.Infrastructure.Renderer;

public sealed class RendererOptions
{
    public const string SectionName = "Renderer";

    public Uri BaseAddress { get; set; } = new("http://renderer");

    public TimeSpan RetryDelay { get; set; } = TimeSpan.FromSeconds(1);

    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);

    public int RetryMaxAttempts { get; set; } = 2;
}
