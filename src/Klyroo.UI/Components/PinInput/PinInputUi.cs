using Klyroo.UI.Theming;

namespace Klyroo.UI;

/// <summary>Per-instance class overrides of the slots of <see cref="KlyPinInput"/>, passed to its <c>Ui</c> parameter. Each property holds the classes merged into one slot.</summary>
public sealed record PinInputUi : IKlySlotOverrides
{
    /// <summary>Classes merged into the <c>root</c> slot of <see cref="KlyPinInput"/>, after the theme and the app configuration.</summary>
    public string? Root { get; init; }
    /// <summary>Classes merged into the <c>cell</c> slot of <see cref="KlyPinInput"/>, after the theme and the app configuration.</summary>
    public string? Cell { get; init; }

    string? IKlySlotOverrides.For(string slot) => slot switch
    {
        "root" => Root,
        "cell" => Cell,
        _ => null,
    };
}
