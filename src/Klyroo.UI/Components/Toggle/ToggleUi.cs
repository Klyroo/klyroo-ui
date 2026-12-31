using Klyroo.UI.Theming;

namespace Klyroo.UI;

/// <summary>Per-instance class overrides of the slots of <see cref="KlyToggle"/>, passed to its <c>Ui</c> parameter. Each property holds the classes merged into one slot.</summary>
public sealed record ToggleUi : IKlySlotOverrides
{
    /// <summary>Classes merged into the <c>base</c> slot of <see cref="KlyToggle"/>, after the theme and the app configuration.</summary>
    public string? Base { get; init; }
    /// <summary>Classes merged into the <c>label</c> slot of <see cref="KlyToggle"/>, after the theme and the app configuration.</summary>
    public string? Label { get; init; }
    /// <summary>Classes merged into the <c>icon</c> slot of <see cref="KlyToggle"/>, after the theme and the app configuration.</summary>
    public string? Icon { get; init; }

    string? IKlySlotOverrides.For(string slot) => slot switch
    {
        "base" => Base,
        "label" => Label,
        "icon" => Icon,
        _ => null,
    };
}
