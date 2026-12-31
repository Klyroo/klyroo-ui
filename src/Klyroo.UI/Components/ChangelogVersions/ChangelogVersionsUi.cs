using Klyroo.UI.Theming;

namespace Klyroo.UI;

/// <summary>
/// Per-instance class overrides of the slots of <see cref="KlyChangelogVersions"/>, passed to its <c>Ui</c> parameter. Each property holds the classes merged into one slot.
/// </summary>
public sealed record ChangelogVersionsUi : IKlySlotOverrides
{
    /// <summary>Classes merged into the <c>root</c> slot of <see cref="KlyChangelogVersions"/>, after the theme and the app configuration.</summary>
    public string? Root { get; init; }

    string? IKlySlotOverrides.For(string slot) => slot == "root" ? Root : null;
}
