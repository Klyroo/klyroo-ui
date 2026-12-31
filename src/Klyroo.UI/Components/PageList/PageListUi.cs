using Klyroo.UI.Theming;

namespace Klyroo.UI;

/// <summary>Per-instance class overrides of <see cref="KlyPageList"/> slots.</summary>
public sealed record PageListUi : IKlySlotOverrides
{
    /// <summary>Classes merged into the <c>root</c> slot of <see cref="KlyPageList"/>, after the theme and the app configuration.</summary>
    public string? Root { get; init; }

    string? IKlySlotOverrides.For(string slot) => slot switch
    {
        "root" => Root,
        _ => null,
    };
}
