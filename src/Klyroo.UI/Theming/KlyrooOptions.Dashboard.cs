using Klyroo.UI.Theming;

namespace Klyroo.UI;

public sealed partial class KlyrooOptions
{
    /// <summary>
    /// Theme of <see cref="KlyDashboardGroup"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme DashboardGroup => field ??= Themes.DashboardGroup();
    /// <summary>
    /// Theme of <see cref="KlyDashboardPanel"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme DashboardPanel => field ??= Themes.DashboardPanel();
    /// <summary>
    /// Theme of <see cref="KlyDashboardResizeHandle"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme DashboardResizeHandle => field ??= Themes.DashboardResizeHandle();
    /// <summary>
    /// Theme of <see cref="KlyDashboardNavbar"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme DashboardNavbar => field ??= Themes.DashboardNavbar();
    /// <summary>
    /// Theme of <see cref="KlyDashboardToolbar"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme DashboardToolbar => field ??= Themes.DashboardToolbar();
    /// <summary>
    /// Theme of <see cref="KlyDashboardSidebarCollapse"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme DashboardSidebarCollapse => field ??= Themes.DashboardSidebarCollapse();
    /// <summary>
    /// Theme of <see cref="KlyDashboardSidebarToggle"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme DashboardSidebarToggle => field ??= Themes.DashboardSidebarToggle();
    /// <summary>
    /// Theme of <see cref="KlyDashboardSearchButton"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme DashboardSearchButton => field ??= Themes.DashboardSearchButton();
}
