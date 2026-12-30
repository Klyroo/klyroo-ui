using Klyroo.UI.Theming;

namespace Klyroo.UI;

public sealed partial class KlyrooOptions
{
    /// <summary>
    /// Theme of <see cref="KlyPage"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme Page => field ??= Themes.Page();
    /// <summary>
    /// Theme of <see cref="KlyPageHeader"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme PageHeader => field ??= Themes.PageHeader();
    /// <summary>
    /// Theme of <see cref="KlyPageHero"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme PageHero => field ??= Themes.PageHero();
    /// <summary>
    /// Theme of <see cref="KlyPageSection"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme PageSection => field ??= Themes.PageSection();
    /// <summary>
    /// Theme of <see cref="KlyPageFeature"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme PageFeature => field ??= Themes.PageFeature();
    /// <summary>
    /// Theme of <see cref="KlyPageGrid"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme PageGrid => field ??= Themes.PageGrid();
    /// <summary>
    /// Theme of <see cref="KlyPageColumns"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme PageColumns => field ??= Themes.PageColumns();
    /// <summary>
    /// Theme of <see cref="KlyPageCard"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme PageCard => field ??= Themes.PageCard();
    /// <summary>
    /// Theme of <see cref="KlyPageCta"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme PageCta => field ??= Themes.PageCta();
    /// <summary>
    /// Theme of <see cref="KlyPageLinks"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme PageLinks => field ??= Themes.PageLinks();
    /// <summary>
    /// Theme of <see cref="KlyPageList"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme PageList => field ??= Themes.PageList();
    /// <summary>
    /// Theme of <see cref="KlyPageLogos"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme PageLogos => field ??= Themes.PageLogos();
    /// <summary>
    /// Theme of <see cref="KlyPageAnchors"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme PageAnchors => field ??= Themes.PageAnchors();
    /// <summary>
    /// Theme of <see cref="KlyPageAside"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme PageAside => field ??= Themes.PageAside();
    /// <summary>
    /// Theme of <see cref="KlyPageBody"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme PageBody => field ??= Themes.PageBody();
}
