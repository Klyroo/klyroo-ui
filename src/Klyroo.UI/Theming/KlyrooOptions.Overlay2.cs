using Klyroo.UI.Theming;

namespace Klyroo.UI;

public sealed partial class KlyrooOptions
{
    /// <summary>
    /// Theme of <see cref="KlyDrawer"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme Drawer => field ??= Themes.Drawer();
    /// <summary>
    /// Theme of <see cref="KlySlideover"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme Slideover => field ??= Themes.Slideover();
    /// <summary>
    /// Theme of <see cref="KlyContextMenu"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme ContextMenu => field ??= Themes.ContextMenu();
    /// <summary>
    /// Theme of <see cref="KlyCommandPalette"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme CommandPalette => field ??= Themes.CommandPalette();
    /// <summary>
    /// Theme of <see cref="KlyColorModeButton"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme ColorModeButton => field ??= Themes.ColorModeButton();
    /// <summary>
    /// Theme of <see cref="KlyColorModeSwitch"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme ColorModeSwitch => field ??= Themes.ColorModeSwitch();
    /// <summary>
    /// Theme of <see cref="KlyColorModeSelect"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme ColorModeSelect => field ??= Themes.ColorModeSelect();
    /// <summary>
    /// Theme of <see cref="KlyColorModeAvatar"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme ColorModeAvatar => field ??= Themes.ColorModeAvatar();
    /// <summary>
    /// Theme of <see cref="KlyColorModeImage"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme ColorModeImage => field ??= Themes.ColorModeImage();
}
