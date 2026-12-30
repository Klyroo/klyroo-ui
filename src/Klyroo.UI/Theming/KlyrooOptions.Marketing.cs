using Klyroo.UI.Theming;

namespace Klyroo.UI;

public sealed partial class KlyrooOptions
{
    /// <summary>
    /// Theme of <see cref="KlyAuthForm"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme AuthForm => field ??= Themes.AuthForm();
    /// <summary>
    /// Theme of <see cref="KlyPricingPlan"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme PricingPlan => field ??= Themes.PricingPlan();
    /// <summary>
    /// Theme of <see cref="KlyPricingPlans"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme PricingPlans => field ??= Themes.PricingPlans();
    /// <summary>
    /// Theme of <see cref="KlyPricingTable"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme PricingTable => field ??= Themes.PricingTable();
    /// <summary>
    /// Theme of <see cref="KlyBlogPost"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme BlogPost => field ??= Themes.BlogPost();
    /// <summary>
    /// Theme of <see cref="KlyBlogPosts"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme BlogPosts => field ??= Themes.BlogPosts();
    /// <summary>
    /// Theme of <see cref="KlyChangelogVersion"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme ChangelogVersion => field ??= Themes.ChangelogVersion();
    /// <summary>
    /// Theme of <see cref="KlyChangelogVersions"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
    /// </summary>
    public ComponentTheme ChangelogVersions => field ??= Themes.ChangelogVersions();
}
