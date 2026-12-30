using Klyroo.UI.Theming;

namespace Klyroo.UI;

public sealed partial class KlyrooOptions
{
    /// <summary>
    /// Theme of <see cref="KlyBreadcrumb"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme Breadcrumb => field ??= Themes.Breadcrumb();
    /// <summary>
    /// Theme of <see cref="KlyPagination"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme Pagination => field ??= Themes.Pagination();
    /// <summary>
    /// Theme of <see cref="KlyStepper"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme Stepper => field ??= Themes.Stepper();
    /// <summary>
    /// Theme of <see cref="KlyTimeline"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme Timeline => field ??= Themes.Timeline();
    /// <summary>
    /// Theme of <see cref="KlyNavigationMenu"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme NavigationMenu => field ??= Themes.NavigationMenu();
    /// <summary>
    /// Theme of <see cref="KlyCollapsible"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme Collapsible => field ??= Themes.Collapsible();
    /// <summary>
    /// Theme of <see cref="KlyTree"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme Tree => field ??= Themes.Tree();
    /// <summary>
    /// Theme of <see cref="KlyMarquee"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme Marquee => field ??= Themes.Marquee();
    /// <summary>
    /// Theme of <see cref="KlyScrollArea"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme ScrollArea => field ??= Themes.ScrollArea();
    /// <summary>
    /// Theme of <see cref="KlySplitter"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme Splitter => field ??= Themes.Splitter();
}
