using Klyroo.UI.Internal;
using Microsoft.AspNetCore.Components;

namespace Klyroo.UI.Theming;

/// <summary>Per-instance class overrides of a component's slots.</summary>
public interface IKlySlotOverrides
{
    /// <summary>Gets the classes to merge into a slot, or null when there are none.</summary>
    string? For(string slot);
}

/// <summary>
/// Base of styled components: injects the theme services and resolves slot classes in the documented order
/// (theme defaults, <c>AddKlyrooUi</c> overrides, enclosing <see cref="KlyTheme"/> scopes, <c>Ui</c>, then <c>Class</c> on the root slot).
/// </summary>
public abstract class KlyComponentBase : ComponentBase
{
    // Read from the provider rather than injected one by one, so that a missing AddKlyrooUi() is an error that says so.
    [Inject] private IServiceProvider? Provider { get; set; }
    private KlyrooOptions? _options;
    private ThemeResolver? _resolver;

    internal ThemeResolver Resolver => _resolver ??= KlyrooServices.Require<ThemeResolver>(Provider!, GetType());

    /// <summary>The global options registered with <c>AddKlyrooUi</c>.</summary>
    protected KlyrooOptions Options
    {
        // Null before the services are injected, see DefaultColor.
        get => _options ??= Provider is null ? null! : KlyrooServices.Require<KlyrooOptions>(Provider, GetType());
        set => _options = value;
    }

    /// <summary>What to tell the developer about a mistake that renders without an error; null when Klyroo.UI is not registered.</summary>
    private protected MisuseWarnings? Misuse => Provider?.GetService(typeof(MisuseWarnings)) as MisuseWarnings;

    /// <summary>Classes added to the root element, merged last so they win over the theme.</summary>
    [Parameter] public string? Class { get; set; }

    /// <summary>True when the component renders in a Blazor Hybrid web view (<see cref="KlyrooHost.IsHybrid"/>).</summary>
    protected bool IsHybrid => KlyrooHost.IsHybrid(RendererInfo);

    /// <summary>The locale set by an enclosing <see cref="KlyApp"/> or by a cascading value.</summary>
    [CascadingParameter] private KlyLocale? CascadingLocale { get; set; }

    /// <summary>
    /// The locale of this component: the cascading one, then <see cref="KlyrooOptions.Locale"/>, then the one matching
    /// the current UI culture. It is the same in every render mode for the same culture.
    /// </summary>
    protected KlyLocale CurrentLocale => CascadingLocale ?? Options.ResolveLocale(System.Globalization.CultureInfo.CurrentUICulture);

    /// <summary>
    /// The culture that formats dates, numbers and 12 or 24 hour clocks: the regional <see cref="System.Globalization.CultureInfo.CurrentCulture"/>
    /// when its language is the one of <see cref="CurrentLocale"/> (an "en-GB" user with the English locale keeps 20/11/2026,
    /// Monday first and a 24 hour clock; "fr-CA" keeps its own formats), otherwise the culture of the locale (a locale forced
    /// to another language than the culture of the user). An explicit <c>Culture</c> parameter of a component wins over it.
    /// </summary>
    protected System.Globalization.CultureInfo FormatCulture => KlyDates.FormatCulture(CurrentLocale);

    /// <summary>The texts of <see cref="CurrentLocale"/>.</summary>
    protected KlyMessages Messages => CurrentLocale.Messages;

    /// <summary>Sets the cascading parameters of this base from <paramref name="parameter"/>, for a component that rebuilds its <see cref="ParameterView"/> before <c>SetParametersAsync</c>.</summary>
    internal void ApplyCascading(ParameterValue parameter)
    {
        if (parameter.Name == nameof(CascadingLocale)) CascadingLocale = parameter.Value as KlyLocale;
        else if (parameter.Name == nameof(ThemeScope)) ThemeScope = parameter.Value as KlyThemeScope;
    }

    /// <summary>The scope of the closest enclosing <see cref="KlyTheme"/>, if any.</summary>
    [CascadingParameter] private protected KlyThemeScope? ThemeScope { get; set; }

    /// <summary>Unmatched attributes, forwarded to the main element of the component.</summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    /// <inheritdoc />
    public override Task SetParametersAsync(ParameterView parameters)
    {
        var task = base.SetParametersAsync(parameters);
        if (AdditionalAttributes is { Count: > 0 })
        {
            Misuse?.Attributes(GetType(), AdditionalAttributes);
        }
        return task;
    }

    /// <summary>
    /// Resolves the classes of every slot of <paramref name="theme"/> for the variant values in <paramref name="selection"/> without allocating a dictionary,
    /// in the documented order: theme defaults, <c>AddKlyrooUi</c> overrides, enclosing <see cref="KlyTheme"/> scopes, <paramref name="ui"/>, then <see cref="Class"/> on <paramref name="rootSlot"/>.
    /// When <see cref="KlyrooOptions.Unstyled"/> is true, theme defaults and variants are omitted while scopes, <paramref name="ui"/> and <see cref="Class"/> still apply.
    /// </summary>
    /// <param name="theme">The theme of the component.</param>
    /// <param name="ui">The per-instance slot classes of the <c>Ui</c> parameter, if the component has one.</param>
    /// <param name="rootSlot">The slot that receives <see cref="Class"/>.</param>
    /// <param name="selection">The value of each variant, null to keep the default of the theme.</param>
    protected SlotSet ResolveSlots(
        ComponentTheme theme,
        IKlySlotOverrides? ui,
        string rootSlot,
        params ReadOnlySpan<(string Variant, string? Value)> selection)
    {
        var resolved = Resolver.ResolveSet(theme, selection, Options.ResolveUnstyled());
        return ApplyInstanceSlots(resolved, ui, rootSlot);
    }

    /// <summary>
    /// Resolves the classes of every slot of <paramref name="theme"/> for the variant values in <paramref name="selection"/>, in the documented order:
    /// theme defaults, <c>AddKlyrooUi</c> overrides, enclosing <see cref="KlyTheme"/> scopes, <paramref name="ui"/>, then <see cref="Class"/> on <paramref name="rootSlot"/>.
    /// The theme becomes read-only. Components of other packages call it with a theme of their own options object (see <see cref="KlyrooOptions.Extension{T}"/>).
    /// </summary>
    /// <param name="theme">The theme of the component.</param>
    /// <param name="selection">The value of each variant, null to keep the default of the theme.</param>
    /// <param name="ui">The per-instance slot classes of the <c>Ui</c> parameter, if the component has one.</param>
    /// <param name="rootSlot">The slot that receives <see cref="Class"/>.</param>
    protected SlotSet ResolveSlots(
        ComponentTheme theme,
        IReadOnlyDictionary<string, string?> selection,
        IKlySlotOverrides? ui,
        string rootSlot)
    {
        var resolved = Resolver.ResolveSet(theme, selection, Options.ResolveUnstyled());
        return ApplyInstanceSlots(resolved, ui, rootSlot);
    }

    private SlotSet ApplyInstanceSlots(SlotSet resolved, IKlySlotOverrides? ui, string rootSlot)
    {
        var scope = ThemeScope;
        if (scope is null && ui is null && Class is null)
        {
            return resolved;
        }

        // A render that changes neither the variants nor what the instance adds gets the slots it got last time, without merging again.
        _slotMemo ??= new SlotMemo[SlotMemoSize];
        foreach (var memo in _slotMemo)
        {
            if (memo is not null && ReferenceEquals(memo.Resolved, resolved) && ReferenceEquals(memo.Scope, scope) && ReferenceEquals(memo.Ui, ui)
                && string.Equals(memo.RootSlot, rootSlot, StringComparison.Ordinal) && string.Equals(memo.Class, Class, StringComparison.Ordinal))
            {
                return memo.Result;
            }
        }

        var result = new Dictionary<string, string>(resolved.Classes.Count, StringComparer.Ordinal);
        foreach (var (slot, classes) in resolved.Classes)
        {
            var scopeClasses = scope?.ClassesFor(GetType(), slot);
            var overrideClasses = ui?.For(slot);
            var instanceClasses = slot == rootSlot ? Class : null;
            result[slot] = scopeClasses is null && overrideClasses is null && instanceClasses is null
                ? classes
                : Resolver.Merge(classes, scopeClasses, overrideClasses, instanceClasses);
        }
        var set = new SlotSet(result);
        _slotMemo[_slotMemoNext] = new SlotMemo(resolved, scope, ui, rootSlot, Class, set);
        _slotMemoNext = (_slotMemoNext + 1) % SlotMemoSize;
        return set;
    }

    // A component resolves one theme or a few (a table, a link in each of its states): the last few results are enough.
    private const int SlotMemoSize = 4;
    private SlotMemo?[]? _slotMemo;
    private int _slotMemoNext;

    private sealed record SlotMemo(SlotSet Resolved, KlyThemeScope? Scope, IKlySlotOverrides? Ui, string RootSlot, string? Class, SlotSet Result);

    // Null-safe: Blazor and reflection-based tooling may read a parameter before the services are injected.

    /// <summary>The <c>Color</c> to use when the parameter is not set: the app default of <see cref="KlyrooOptions.Defaults"/>, else <paramref name="fallback"/>.</summary>
    protected KlyColor DefaultColor(KlyColor fallback) => Options is null ? fallback : Options.Defaults.ColorOr(fallback);

    /// <summary>The <c>Size</c> to use when the parameter is not set: the app default of <see cref="KlyrooOptions.Defaults"/>, else <paramref name="fallback"/>.</summary>
    protected KlySize DefaultSize(KlySize fallback) => Options is null ? fallback : Options.Defaults.SizeOr(fallback);

    /// <summary>An icon of the app as a render fragment: <paramref name="name"/> is a key of <c>Options.Icons</c> (<c>Options.Icons.Close</c>) or any icon name.</summary>
    protected RenderFragment RenderIcon(string name, string? @class = null) => IconRender.Fragment(Options?.Icons, name, @class);

    /// <summary>Whether <paramref name="name"/> is an icon <see cref="RenderIcon"/> can draw (registered on <c>Options.Icons</c>, bundled with the app or built in). An unknown name renders an empty icon, so a component that has a fallback to show tests it first.</summary>
    protected bool HasIcon(string? name) => IconResolver.TryResolve(name, Options?.Icons, out _);

    /// <summary>
    /// <paramref name="href"/> as a link of this component may draw it: a <c>javascript:</c>, <c>vbscript:</c> or <c>data:</c> address becomes
    /// <see langword="null"/> (no <c>href</c>), unless <see cref="KlyrooOptions.AllowUnsafeLinks"/> is set.
    /// </summary>
    private protected string? SafeHref(string? href) => Options?.AllowUnsafeLinks == true ? href : Klyroo.UI.Internal.SafeLinks.Filter(href);

    /// <summary>A short element id such as <c>kly-tabs-1a2b3c4d5e6f</c>, unique per call.</summary>
    protected static string NewId(string prefix) => $"kly-{prefix}-{Guid.NewGuid():N}"[..(prefix.Length + 13)];
}

/// <summary>The resolved classes of each slot of a component, returned by <c>ResolveSlots</c> of <see cref="KlyComponentBase"/>.</summary>
public sealed class SlotSet
{
    private readonly IReadOnlyDictionary<string, string> _classes;

    internal SlotSet(IReadOnlyDictionary<string, string> classes) => _classes = classes;

    /// <summary>The classes of every slot.</summary>
    internal IReadOnlyDictionary<string, string> Classes => _classes;

    /// <summary>The classes of a slot. Throws <see cref="KeyNotFoundException"/> when the theme has no such slot.</summary>
    public string this[string slot] => _classes[slot];
}
