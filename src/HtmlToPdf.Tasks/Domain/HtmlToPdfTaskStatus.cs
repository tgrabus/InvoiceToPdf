using Ardalis.SmartEnum;

namespace HtmlToPdf.Tasks.Domain;

public sealed class HtmlToPdfTaskStatus : SmartEnum<HtmlToPdfTaskStatus, string>
{
    public static readonly HtmlToPdfTaskStatus Pending = new(nameof(Pending));
    public static readonly HtmlToPdfTaskStatus Processing = new(nameof(Processing));
    public static readonly HtmlToPdfTaskStatus Succeeded = new(nameof(Succeeded));
    public static readonly HtmlToPdfTaskStatus Failed = new(nameof(Failed));

    private HtmlToPdfTaskStatus(string name)
        : base(name, name)
    {
    }

    // Exact, case-sensitive stable name; anything else is corrupt state.
    public static HtmlToPdfTaskStatus FromStableName(string? name)
    {
        return name is not null && TryFromName(name, ignoreCase: false, out var status)
            ? status
            : throw new ArgumentException($"Unknown task status '{name}'.", nameof(name));
    }
}
