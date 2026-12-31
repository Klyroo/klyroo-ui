using Klyroo.UI.Theming;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Klyroo.UI;

/// <summary>Per-instance class overrides of <see cref="KlyButton"/> slots.</summary>
public sealed record ButtonUi : IKlySlotOverrides
{
    /// <summary>Classes merged into the <c>base</c> slot of <see cref="KlyButton"/>, after the theme and the app configuration.</summary>
    public string? Base { get; init; }
    /// <summary>Classes merged into the <c>label</c> slot of <see cref="KlyButton"/>, after the theme and the app configuration.</summary>
    public string? Label { get; init; }
    /// <summary>Classes merged into the <c>leadingIcon</c> slot of <see cref="KlyButton"/>, after the theme and the app configuration.</summary>
    public string? LeadingIcon { get; init; }
    /// <summary>Classes merged into the <c>trailingIcon</c> slot of <see cref="KlyButton"/>, after the theme and the app configuration.</summary>
    public string? TrailingIcon { get; init; }

    string? IKlySlotOverrides.For(string slot) => slot switch
    {
        "base" => Base,
        "label" => Label,
        "leadingIcon" => LeadingIcon,
        "trailingIcon" => TrailingIcon,
        _ => null,
    };
}

/// <summary>
/// Button, rendered as a <c>&lt;button&gt;</c>, or as a link when <see cref="Href"/> is set.
/// Works in static server rendering: a submit button or a link needs no interactivity.
/// </summary>
public partial class KlyButton
{
    /// <summary>Text of the button. Use <c>ChildContent</c> for markup.</summary>
    [Parameter] public string? Label { get; set; }
    /// <summary>Content of the button, instead of <see cref="Label"/>.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }
    /// <summary>
    /// Semantic color of the button: a built-in <see cref="KlyColor"/> or the name of a color you defined. When not set, <see cref="KlyDefaults.Color"/> applies, else primary.
    /// </summary>
    [Parameter] public KlyColor? Color { get; set; }
    private KlyColor EffectiveColor => Color ?? DefaultColor(KlyColor.Primary);
    /// <summary>Look of the button: <c>Solid</c>, <c>Outline</c>, <c>Soft</c>, <c>Subtle</c>, <c>Ghost</c> or <c>Link</c>.</summary>
    [Parameter] public KlyButtonVariant Variant { get; set; } = KlyButtonVariant.Solid;
    /// <summary>Size of the button, from <c>Xs</c> to <c>Xl</c>. When not set, <see cref="KlyDefaults.Size"/> applies, else medium.</summary>
    [Parameter] public KlySize? Size { get; set; }
    private KlySize EffectiveSize => Size ?? DefaultSize(KlySize.Md);
    /// <summary>Icon before the label, as markup such as a <see cref="KlyIcon"/>. Replaced by a spinner while <see cref="Loading"/>.</summary>
    [Parameter] public RenderFragment? LeadingIcon { get; set; }
    /// <summary>Icon after the label, as markup such as a <see cref="KlyIcon"/>.</summary>
    [Parameter] public RenderFragment? TrailingIcon { get; set; }

    /// <summary>Shows a spinner in place of the leading icon and disables the button.</summary>
    [Parameter] public bool Loading { get; set; }
    /// <summary>Disables the button.</summary>
    [Parameter] public bool Disabled { get; set; }

    /// <summary>Full width.</summary>
    [Parameter] public bool Block { get; set; }

    /// <summary>Equal padding on every side, for icon-only buttons (give them an <c>aria-label</c>).</summary>
    [Parameter] public bool Square { get; set; }

    /// <summary>The <c>type</c> attribute of the button: <see cref="KlyButtonType.Button"/> (the default), <see cref="KlyButtonType.Submit"/> or <see cref="KlyButtonType.Reset"/>.</summary>
    [Parameter] public KlyButtonType Type { get; set; } = KlyButtonType.Button;

    /// <summary>Address to link to. When set the button renders as a link.</summary>
    [Parameter] public string? Href { get; set; }
    /// <summary>The <c>target</c> attribute of the link, such as <see cref="KlyLinkTarget.Blank"/>. It applies when <see cref="Href"/> is set.</summary>
    [Parameter] public KlyLinkTarget? Target { get; set; }
    /// <summary>Raised when the button is clicked. The button stays disabled until the page is interactive when this is set.</summary>
    [Parameter] public EventCallback<MouseEventArgs> OnClick { get; set; }
    /// <summary>Per-instance class overrides of the slots of the button, see <see cref="ButtonUi"/>.</summary>
    [Parameter] public ButtonUi? Ui { get; set; }

    // A click handler needs an interactive renderer. During prerendering or static rendering the button would look
    // usable but do nothing, so it is disabled until interactivity starts. Submit buttons and links work without it.
    private bool IsInert => OnClick.HasDelegate && Href is null && Type == KlyButtonType.Button && !RendererInfo.IsInteractive;

    private bool IsDisabled => Disabled || Loading || IsInert;

    // No delegate means no handler is attached, so a plain button costs no round trip in Server mode.
    private EventCallback<MouseEventArgs> ClickHandler => IsDisabled ? default : OnClick;

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        // Prerendering ends with an interactive page; without a render mode the button would stay disabled and nothing would say why.
        if (IsInert && AssignedRenderMode is null) Misuse?.StaticHandler(GetType(), nameof(OnClick), Label);
        _slots = ResolveSlots(Options.Button, Ui, rootSlot: "base",
            ("variant", Variant switch
            {
                KlyButtonVariant.Solid => "solid",
                KlyButtonVariant.Outline => "outline",
                KlyButtonVariant.Soft => "soft",
                KlyButtonVariant.Subtle => "subtle",
                KlyButtonVariant.Ghost => "ghost",
                KlyButtonVariant.Link => "link",
                _ => throw new ArgumentOutOfRangeException(nameof(Variant), Variant, null),
            }),
            ("size", VariantValue.Of(EffectiveSize)),
            ("block", VariantValue.Of(Block)),
            ("square", VariantValue.Of(Square)),
            ("loading", VariantValue.Of(Loading)));
    }
}
