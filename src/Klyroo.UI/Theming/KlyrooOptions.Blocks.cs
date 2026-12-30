using Klyroo.UI.Theming;

namespace Klyroo.UI;

public sealed partial class KlyrooOptions
{
    /// <summary>
    /// Theme of <see cref="KlyHeading"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme Heading => field ??= Themes.Heading();
    /// <summary>
    /// Theme of <see cref="KlyText"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme Text => field ??= Themes.Text();
    /// <summary>
    /// Theme of <see cref="KlyStat{TValue}"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme Stat => field ??= Themes.Stat();
    /// <summary>
    /// Theme of <see cref="KlyStatGroup{TValue}"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme StatGroup => field ??= Themes.StatGroup();
    /// <summary>
    /// Theme of <see cref="KlyFacts"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme Facts => field ??= Themes.Facts();
    /// <summary>
    /// Theme of <see cref="KlyBreakdown"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme Breakdown => field ??= Themes.Breakdown();
    /// <summary>
    /// Theme of <see cref="KlyDiff"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme Diff => field ??= Themes.Diff();
    /// <summary>
    /// Theme of <see cref="KlyRecordList"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme RecordList => field ??= Themes.RecordList();
    /// <summary>
    /// Theme of <see cref="KlyList"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme List => field ??= Themes.List();
    /// <summary>
    /// Theme of <see cref="KlyDateTile"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme DateTile => field ??= Themes.DateTile();
    /// <summary>
    /// Theme of <see cref="KlyMeter"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme Meter => field ??= Themes.Meter();
    /// <summary>
    /// Theme of <see cref="KlyImageGallery"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme ImageGallery => field ??= Themes.ImageGallery();
}
