using Klyroo.UI.Theming;

namespace Klyroo.UI;

/// <summary>Per-instance class overrides of <see cref="KlyLink"/> slots.</summary>
public sealed record LinkUi : IKlySlotOverrides
{
    /// <summary>Classes merged into the <c>base</c> slot of <see cref="KlyLink"/>, after the theme and the app configuration.</summary>
    public string? Base { get; init; }

    string? IKlySlotOverrides.For(string slot) => slot switch
    {
        "base" => Base,
        _ => null,
    };
}
