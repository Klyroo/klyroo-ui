using System.Collections.Concurrent;
using System.Globalization;
using Klyroo.UI.Theming;

namespace Klyroo.UI.Maui;

/// <summary>
/// The design tokens of Klyroo.UI (the <c>--klyroo-*</c> variables of the web library) as light and dark colors,
/// plus WCAG-checked palette application via <see cref="KlyPalette"/> / <see cref="KlyColorOptions"/> and locale support
/// via <see cref="KlyLocale"/> / <see cref="KlyLocales"/>.
/// Configure colors and locale at startup, before the first control is created: controls read them when they are styled.
/// </summary>
public static class KlyMauiTheme
{
    private static readonly ConcurrentDictionary<string, KlyColorSet> Registry = new(StringComparer.Ordinal);
    private static KlyLocale? _locale;
    private static IReadOnlyList<KlyLocale>? _locales;

    static KlyMauiTheme() => ApplyDefaults();

    /// <summary>Base corner radius in device-independent units (0.5rem on the web). Controls use fractions of it, as the web library does.</summary>
    public const double Radius = 8;

    /// <summary>Default text color.</summary>
    public static KlyThemeColor Text { get; private set; }
    /// <summary>Text color of headings and emphasis.</summary>
    public static KlyThemeColor TextHighlighted { get; private set; }
    /// <summary>Text color between <see cref="Text"/> and <see cref="TextMuted"/>, such as the punctuation of a code block.</summary>
    public static KlyThemeColor TextToned { get; private set; }
    /// <summary>Secondary text color.</summary>
    public static KlyThemeColor TextMuted { get; private set; }
    /// <summary>Placeholder and hint text color.</summary>
    public static KlyThemeColor TextDimmed { get; private set; }
    /// <summary>Text color on <see cref="BackgroundInverted"/>.</summary>
    public static KlyThemeColor TextInverted { get; private set; }
    /// <summary>Page background.</summary>
    public static KlyThemeColor Background { get; private set; }
    /// <summary>A background slightly apart from the page.</summary>
    public static KlyThemeColor BackgroundMuted { get; private set; }
    /// <summary>Background of raised surfaces.</summary>
    public static KlyThemeColor BackgroundElevated { get; private set; }
    /// <summary>Background of accented surfaces, such as an avatar without a picture.</summary>
    public static KlyThemeColor BackgroundAccented { get; private set; }
    /// <summary>The opposite of the page: dark in the light theme, light in the dark theme.</summary>
    public static KlyThemeColor BackgroundInverted { get; private set; }
    /// <summary>Border of cards and dividers.</summary>
    public static KlyThemeColor Border { get; private set; }
    /// <summary>Border of form controls: at least 3:1 against the page (WCAG 1.4.11).</summary>
    public static KlyThemeColor BorderAccented { get; private set; }
    /// <summary>Unchecked track of a switch.</summary>
    public static KlyThemeColor Control { get; private set; }

    /// <summary>
    /// Explicit locale used by MAUI controls. Leave <see langword="null"/> to follow <see cref="CultureInfo.CurrentUICulture"/>
    /// across <see cref="Locales"/>.
    /// </summary>
    public static KlyLocale? Locale
    {
        get => _locale;
        set => _locale = value;
    }

    /// <summary>
    /// The locales automatic resolution chooses from (defaults to all 12 built-in locales in <see cref="KlyLocales.All"/>).
    /// </summary>
    public static IReadOnlyList<KlyLocale> Locales
    {
        get => _locales ?? KlyLocales.All;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            var copy = value.ToArray();
            if (Array.IndexOf(copy, null) >= 0) throw new ArgumentException("The list of locales cannot contain null.", nameof(value));
            _locales = Array.AsReadOnly(copy);
        }
    }

    /// <summary>The active locale: <see cref="Locale"/> when set, else resolved from <see cref="CultureInfo.CurrentUICulture"/>.</summary>
    public static KlyLocale CurrentLocale => _locale ?? KlyLocales.Resolve(CultureInfo.CurrentUICulture, _locales);

    /// <summary>The localized messages of <see cref="CurrentLocale"/>.</summary>
    public static KlyMessages Messages => CurrentLocale.Messages;

    /// <summary>
    /// Computes WCAG-verified light and dark tokens from <paramref name="colors"/> (all 26 Tailwind <see cref="KlyPalette"/>s or custom palettes)
    /// and applies them to every built-in role, extra role, and neutral surface/text/border token.
    /// Throws <see cref="InvalidOperationException"/> when a palette cannot meet WCAG contrast rules and <see cref="KlyColorOptions.AllowLowContrast"/> is off.
    /// </summary>
    public static void Apply(KlyColorOptions colors)
    {
        ArgumentNullException.ThrowIfNull(colors);
        var tokens = KlyThemeTokens.Compute(colors);
        ApplyTokens(tokens);
    }

    /// <summary>Configures a <see cref="KlyColorOptions"/> and applies the resulting WCAG-verified tokens to <see cref="KlyMauiTheme"/>.</summary>
    public static void Apply(Action<KlyColorOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);
        var options = new KlyColorOptions();
        configure(options);
        Apply(options);
    }

    /// <summary>Adds a semantic color, or replaces a built-in one such as <see cref="KlyColor.Primary"/> to rebrand.</summary>
    public static void Register(KlyColor color, KlyColorSet set) =>
        Registry[color.Value] = set;

    /// <summary>
    /// Registers or replaces a semantic color by computing WCAG-verified fill, text and contrast shades from <paramref name="palette"/>.
    /// </summary>
    public static void Register(KlyColor color, KlyPalette palette, bool allowLowContrast = false)
    {
        ArgumentNullException.ThrowIfNull(palette);
        var options = new KlyColorOptions { AllowLowContrast = allowLowContrast };
        var name = color.Value;
        switch (name)
        {
            case "primary": options.Primary = palette; break;
            case "secondary": options.Secondary = palette; break;
            case "success": options.Success = palette; break;
            case "info": options.Info = palette; break;
            case "warning": options.Warning = palette; break;
            case "error": options.Error = palette; break;
            case "neutral": options.Neutral = palette; break;
            default: options.Add(name, palette); break;
        }
        var tokens = KlyThemeTokens.Compute(options);
        if (name == "neutral")
        {
            ApplyTokens(tokens);
        }
        else
        {
            Registry[name] = ColorSetFrom(tokens, name);
        }
    }

    /// <summary>Restores the default Klyroo color tokens and clears any explicit locale overrides.</summary>
    public static void Reset()
    {
        _locale = null;
        _locales = null;
        ApplyDefaults();
    }

    /// <summary>The colors of a semantic color.</summary>
    /// <exception cref="InvalidOperationException">The color is not built in and was never registered.</exception>
    public static KlyColorSet Resolve(KlyColor color)
    {
        var name = color.Value;
        return Registry.TryGetValue(name, out var set)
            ? set
            : throw new InvalidOperationException($"The color '{name}' is not built in and was not registered: call KlyMauiTheme.Register(\"{name}\", ...) at startup.");
    }

    /// <summary>Corner radius of a fraction of <see cref="Radius"/>: <c>0.25</c> is the web <c>rounded-xs</c>, <c>0.5</c> <c>sm</c>, <c>0.75</c> <c>md</c>, <c>1</c> <c>lg</c>, <c>2</c> <c>2xl</c>.</summary>
    internal static double RadiusOf(double fraction) => Radius * fraction;

    private static void ApplyDefaults() => ApplyTokens(KlyThemeTokens.Defaults);

    private static void ApplyTokens(KlyThemeTokens tokens)
    {
        Text = Pair(tokens, "text");
        TextHighlighted = Pair(tokens, "text-highlighted");
        TextToned = Pair(tokens, "text-toned");
        TextMuted = Pair(tokens, "text-muted");
        TextDimmed = Pair(tokens, "text-dimmed");
        TextInverted = Pair(tokens, "text-inverted");
        Background = Pair(tokens, "bg");
        BackgroundMuted = Pair(tokens, "bg-muted");
        BackgroundElevated = Pair(tokens, "bg-elevated");
        BackgroundAccented = Pair(tokens, "bg-accented");
        BackgroundInverted = Pair(tokens, "bg-inverted");
        Border = Pair(tokens, "border");
        BorderAccented = Pair(tokens, "border-accented");
        Control = Pair(tokens, "control");

        Registry.Clear();
        foreach (var role in KlyColorOptions.BuiltInNames)
        {
            Registry[role] = ColorSetFrom(tokens, role);
        }
        foreach (var extra in tokens.ExtraColors)
        {
            Registry[extra] = ColorSetFrom(tokens, extra);
        }
    }

    private static KlyThemeColor Pair(KlyThemeTokens tokens, string key) =>
        KlyThemeColor.FromHex(tokens.Light[key], tokens.Dark[key]);

    private static KlyColorSet ColorSetFrom(KlyThemeTokens tokens, string role) => new(
        Pair(tokens, role),
        Pair(tokens, role + "-text"),
        Pair(tokens, role + "-contrast"));
}
