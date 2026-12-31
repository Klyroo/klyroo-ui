using System.Diagnostics.CodeAnalysis;
using Klyroo.UI.Internal;
using Klyroo.UI.Theming;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Klyroo.UI.Theming
{
    /// <summary>
    /// Implemented by a sister package's options class registered with <see cref="KlyrooOptions.Extension{T}"/>
    /// so its themes are enumerated without reflection (trimming and Native AOT safe).
    /// </summary>
    public interface IKlyThemeExtension
    {
        /// <summary>Every <see cref="ComponentTheme"/> declared by this extension.</summary>
        IEnumerable<ComponentTheme> AllThemes { get; }
    }
}

namespace Klyroo.UI
{
    /// <summary>
    /// Global configuration of Klyroo.UI. Register it from code shared by the server and the WebAssembly client,
    /// otherwise components change appearance when an Auto render mode switches runtime.
    /// </summary>
    /// <remarks>
    /// Partial: each family of components declares its themes in its own file.
    /// Configure the themes in <c>AddKlyrooUi</c>: a theme becomes read-only the first time a component renders with it,
    /// and a later change throws <see cref="InvalidOperationException"/>. <c>AddKlyrooUi</c> may be called several times
    /// (a library and the app); every call configures the same options.
    /// </remarks>
    public sealed partial class KlyrooOptions : IKlyThemeExtension
    {
        /// <summary>
        /// Theme of <see cref="KlyButton"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
        /// </summary>
        public ComponentTheme Button => field ??= Themes.Button();
        /// <summary>
        /// Theme of <see cref="KlyBadge"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
        /// </summary>
        public ComponentTheme Badge => field ??= Themes.Badge();
        /// <summary>
        /// Theme of <see cref="KlyAvatar"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
        /// </summary>
        public ComponentTheme Avatar => field ??= Themes.Avatar();
        /// <summary>
        /// Theme of <see cref="KlyCard"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
        /// </summary>
        public ComponentTheme Card => field ??= Themes.Card();
        /// <summary>
        /// Theme of <see cref="KlyAlert"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
        /// </summary>
        public ComponentTheme Alert => field ??= Themes.Alert();
        /// <summary>
        /// Theme of <see cref="KlyInput"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
        /// </summary>
        public ComponentTheme Input => field ??= Themes.Input();
        /// <summary>
        /// Theme of <see cref="KlyTextarea"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
        /// </summary>
        public ComponentTheme Textarea => field ??= Themes.Textarea();
        /// <summary>
        /// Theme of <see cref="KlyCheckbox"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
        /// </summary>
        public ComponentTheme Checkbox => field ??= Themes.Checkbox();
        /// <summary>
        /// Theme of <see cref="KlySwitch"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
        /// </summary>
        public ComponentTheme Switch => field ??= Themes.Switch();
        /// <summary>
        /// Theme of <see cref="KlyRadioGroup{TValue}"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
        /// </summary>
        public ComponentTheme RadioGroup => field ??= Themes.RadioGroup();
        /// <summary>
        /// Theme of <see cref="KlySelect{TValue}"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
        /// </summary>
        public ComponentTheme Select => field ??= Themes.Select();
        /// <summary>
        /// Theme of <see cref="KlyFormField"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
        /// </summary>
        public ComponentTheme FormField => field ??= Themes.FormField();
        /// <summary>
        /// Theme of <see cref="KlyPopover"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
        /// </summary>
        public ComponentTheme Popover => field ??= Themes.Popover();
        /// <summary>
        /// Theme of <see cref="KlyModal"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
        /// </summary>
        public ComponentTheme Modal => field ??= Themes.Modal();
        /// <summary>
        /// Theme of <see cref="KlyTooltip"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
        /// </summary>
        public ComponentTheme Tooltip => field ??= Themes.Tooltip();
        /// <summary>
        /// Theme of <see cref="KlyDropdownMenu"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
        /// </summary>
        public ComponentTheme DropdownMenu => field ??= Themes.DropdownMenu();
        /// <summary>
        /// Theme of <see cref="KlyToaster"/> and of the toasts it shows: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
        /// </summary>
        public ComponentTheme Toast => field ??= Themes.Toaster();
        /// <summary>
        /// Theme of <see cref="KlyTabs"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
        /// </summary>
        public ComponentTheme Tabs => field ??= Themes.Tabs();
        /// <summary>
        /// Theme of <see cref="KlyAccordion"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
        /// </summary>
        public ComponentTheme Accordion => field ??= Themes.Accordion();
        /// <summary>
        /// Theme of <see cref="KlyTable{TItem}"/>: the default classes of its slots, its variants and its defaults. Configure it in <c>AddKlyrooUi</c>; it becomes read-only the first time a component renders with it.
        /// </summary>
        public ComponentTheme Table => field ??= Themes.Table();

        /// <summary>Palettes of the semantic colors (<c>Primary</c>, <c>Neutral</c>…) and extra semantic colors. Render <see cref="KlyThemeStyle"/> in <c>&lt;head&gt;</c> to deliver them.</summary>
        public KlyColorOptions Colors { get; } = new();

        /// <summary>Default <c>Color</c> and <c>Size</c> of the components, when a parameter is not set.</summary>
        public KlyDefaults Defaults { get; } = new();

        private bool _unstyled;
        private volatile bool _unstyledFrozen;

        /// <summary>
        /// Headless/unstyled mode: when <see langword="true"/>, built-in theme slot and variant classes are omitted so every slot starts empty,
        /// while <see cref="KlyTheme"/> scopes, <c>Ui</c> overrides and <c>Class</c> parameters still apply.
        /// Becomes read-only the first time a component renders: configure it in <c>AddKlyrooUi</c>.
        /// </summary>
        public bool Unstyled
        {
            get => _unstyled;
            set
            {
                if (_unstyledFrozen)
                {
                    throw new InvalidOperationException($"{nameof(KlyrooOptions)}.{nameof(Unstyled)} is read-only once a component has rendered. Set it in AddKlyrooUi, before the first render.");
                }
                _unstyled = value;
            }
        }

        internal bool ResolveUnstyled()
        {
            _unstyledFrozen = true;
            return _unstyled;
        }

        /// <summary>
        /// Lets the link components (<see cref="KlyLink"/>, <see cref="KlyButton"/>, the items of breadcrumbs, menus, lists, trees and the like) draw
        /// any address. By default an address whose scheme is <c>javascript:</c>, <c>vbscript:</c> or <c>data:</c> is left out of <c>href</c> (read the
        /// way a browser reads it: case, tabs, line breaks, leading spaces and control characters ignored), because addresses often come from data and
        /// such a link runs script when clicked. Set it only when the app puts such addresses in its links itself and never from data.
        /// </summary>
        public bool AllowUnsafeLinks { get; set; }

        private int _persistedStateMaxBytes = 28 * 1024;

        /// <summary>
        /// The most bytes, as sent, that the Klyroo libraries of one page hand from the prerender to the interactive render together (28 KB by
        /// default), shared through <see cref="KlyPersistedStateBudget"/>. The browser sends the persisted state of a page back to the server in
        /// the message that starts an Interactive Server circuit, which SignalR refuses past 32 KB by default, so the default leaves room for the
        /// state of the app itself. Raise it only with <c>MaximumReceiveMessageSize</c> of the hub.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">The value is negative.</exception>
        public int PersistedStateMaxBytes
        {
            get => _persistedStateMaxBytes;
            set
            {
                ArgumentOutOfRangeException.ThrowIfNegative(value);
                _persistedStateMaxBytes = value;
            }
        }

        private readonly Lazy<string?> _themeCss;

        /// <summary>Creates the options with the default theme of every component.</summary>
        public KlyrooOptions()
        {
            // The first resolution freezes the colors and computes the stylesheet, once, however many threads ask.
            _themeCss = new Lazy<string?>(() =>
            {
                Colors.Freeze();
                // The defaults are in the stylesheet of the library: nothing to compute.
                return Colors.IsDefault ? null : KlyThemeTokens.Compute(Colors).ToCss(Colors);
            }, LazyThreadSafetyMode.ExecutionAndPublication);
        }

        /// <summary>
        /// The stylesheet of <see cref="Colors"/>, resolved once (the colors become read-only), or null when they are the defaults.
        /// Throws <see cref="InvalidOperationException"/> when a palette cannot meet the contrast rules and
        /// <see cref="KlyColorOptions.AllowLowContrast"/> is off.
        /// </summary>
        internal string? ThemeCss => _themeCss.Value;

        // Null until the application sets the list: the built-in locales are then resolved without creating the ones nobody asked for.
        private IReadOnlyList<KlyLocale>? _locales;
        private KlyLocale? _locale;
        private volatile bool _localesFrozen;
        private readonly System.Collections.Concurrent.ConcurrentDictionary<string, KlyLocale> _resolved = new(StringComparer.OrdinalIgnoreCase);

        private void ThrowIfLocalesFrozen(string name)
        {
            if (_localesFrozen)
            {
                throw new InvalidOperationException($"{nameof(KlyrooOptions)}.{name} cannot change once a component has resolved a locale: the choice of each culture is cached. Set it in AddKlyrooUi, before the app starts rendering.");
            }
        }

        /// <summary>
        /// The locale every component uses unless a <see cref="KlyApp"/> (or a <c>CascadingValue</c> of <see cref="KlyLocale"/>)
        /// above it sets one. Leave it unset to follow the culture of the user: the locale is then picked from
        /// <see cref="Locales"/> by <see cref="System.Globalization.CultureInfo.CurrentUICulture"/>.
        /// Like the themes, it becomes read-only the first time a locale is resolved: set it in <c>AddKlyrooUi</c>.
        /// </summary>
        public KlyLocale? Locale
        {
            get => _locale;
            set
            {
                ThrowIfLocalesFrozen(nameof(Locale));
                _locale = value;
            }
        }

        /// <summary>
        /// The locales the automatic selection chooses from, and that <see cref="KlyLocaleSelect"/> offers by default.
        /// Defaults to <see cref="KlyLocales.All"/>; assign a new list to choose fewer or to add your own, for example
        /// <c>o.Locales = [.. KlyLocales.All, australian]</c>. The list is copied when assigned, so changing the original
        /// afterwards has no effect, and it becomes read-only the first time a locale is resolved (a later assignment throws
        /// <see cref="InvalidOperationException"/>).
        /// English (code "en"), or the first locale when there is none, is the fallback of an unmatched culture.
        /// </summary>
        public IReadOnlyList<KlyLocale> Locales
        {
            get => _locales ?? KlyLocales.All;
            set
            {
                ArgumentNullException.ThrowIfNull(value);
                ThrowIfLocalesFrozen(nameof(Locales));
                var copy = value.ToArray();
                if (Array.IndexOf(copy, null) >= 0) throw new ArgumentException("The list of locales cannot contain null.", nameof(value));
                _locales = Array.AsReadOnly(copy);
            }
        }

        /// <summary>
        /// The locale for a culture: <see cref="Locale"/> when set, otherwise the match in <see cref="Locales"/>
        /// (see <see cref="KlyLocales.Resolve"/>). The result of each culture is cached, and the first call makes
        /// <see cref="Locale"/> and <see cref="Locales"/> read-only.
        /// </summary>
        public KlyLocale ResolveLocale(System.Globalization.CultureInfo culture)
        {
            _localesFrozen = true;
            if (_locale is { } fixedLocale) return fixedLocale;
            return _resolved.TryGetValue(culture.Name, out var cached)
                ? cached
                : _resolved.GetOrAdd(culture.Name, _ => KlyLocales.Resolve(culture, _locales));
        }

        private readonly object _extensionsGate = new();
        private readonly Dictionary<Type, IKlyThemeExtension> _extensions = [];

        /// <summary>
        /// The options of a sister package, created on the first call and shared afterwards: one instance per <typeparamref name="T"/>
        /// and per <see cref="KlyrooOptions"/>, whichever thread asks first. <typeparamref name="T"/> implements <see cref="IKlyThemeExtension"/>
        /// so <see cref="AllThemes"/> and the Tailwind class extractor discover its themes without reflection (trimming and Native AOT safe).
        /// </summary>
        /// <typeparam name="T">A class of the package implementing <see cref="IKlyThemeExtension"/> with a public parameterless constructor.</typeparam>
        public T Extension<T>() where T : class, IKlyThemeExtension, new()
        {
            if (typeof(T) == typeof(KlyrooOptions))
            {
                throw new ArgumentException($"{nameof(KlyrooOptions)} cannot be an extension of itself.", nameof(T));
            }
            lock (_extensionsGate)
            {
                if (!_extensions.TryGetValue(typeof(T), out var instance))
                {
                    instance = new T();
                    _extensions[typeof(T)] = instance;
                }
                return (T)instance;
            }
        }

        /// <summary>The non-generic form of <see cref="Extension{T}"/>, for the build tooling. <paramref name="type"/> must be a non-abstract class implementing <see cref="IKlyThemeExtension"/> with a public parameterless constructor.</summary>
        internal IKlyThemeExtension Extension([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] Type type)
        {
            ArgumentNullException.ThrowIfNull(type);
            if (type == typeof(KlyrooOptions))
            {
                throw new ArgumentException($"{nameof(KlyrooOptions)} cannot be an extension of itself.", nameof(type));
            }
            if (!type.IsClass || type.IsAbstract || type.ContainsGenericParameters || !typeof(IKlyThemeExtension).IsAssignableFrom(type) || type.GetConstructor(Type.EmptyTypes) is null)
            {
                throw new ArgumentException($"{type} cannot be an extension of {nameof(KlyrooOptions)}: it must be a non-abstract class implementing {nameof(IKlyThemeExtension)} with a public parameterless constructor.", nameof(type));
            }
            lock (_extensionsGate)
            {
                if (!_extensions.TryGetValue(type, out var instance))
                {
                    instance = (IKlyThemeExtension)Activator.CreateInstance(type)!;
                    _extensions[type] = instance;
                }
                return instance;
            }
        }

        /// <summary>The options objects registered so far with <see cref="Extension{T}"/>, ordered by type name. For the build tooling.</summary>
        internal IReadOnlyList<IKlyThemeExtension> Extensions
        {
            get
            {
                lock (_extensionsGate)
                {
                    return [.. _extensions.Values.OrderBy(e => e.GetType().FullName, StringComparer.Ordinal)];
                }
            }
        }

        /// <summary>
        /// Every theme: the built-in component themes of this class, then those of each registered
        /// <see cref="Extension{T}"/>. Discovered without reflection (Native AOT safe). Feeds the Tailwind build and the generated-assets tests.
        /// </summary>
        public IEnumerable<ComponentTheme> AllThemes =>
            CoreThemes().Concat(Extensions.SelectMany(e => e.AllThemes));

        private IEnumerable<ComponentTheme> CoreThemes() =>
        [
            Button, Badge, Avatar, Card, Alert, Input, Textarea, Checkbox, Switch, RadioGroup,
            Select, FormField, Popover, Modal, Tooltip, DropdownMenu, Toast, Tabs, Accordion, Table,
            Heading, Text, Stat, StatGroup, Facts, Breakdown, Diff, RecordList, List, DateTile, Meter, ImageGallery,
            ChatMessage, ChatMessages, ChatPrompt, ChatPromptSubmit, ChatPalette, ChatAttachment, ChatReasoning, ChatShimmer, ChatTool,
            ContentNavigation, ContentToc, ContentSurround, ContentSearchButton,
            DashboardGroup, DashboardPanel, DashboardResizeHandle, DashboardNavbar, DashboardToolbar, DashboardSidebarCollapse, DashboardSidebarToggle, DashboardSearchButton,
            Editor, EditorToolbar, EditorDragHandle, EditorMenu,
            Kbd, Separator, Skeleton, Spinner, InfiniteScroll, Chip, Link, Icon, Container, Progress, Banner, Empty, User, AvatarGroup, FieldGroup,
            SelectMenu, InputMenu, InputNumber, InputTags, PinInput, Slider, CheckboxGroup, Toggle, ToggleGroup, Listbox, InputRating, Form,
            ImageFigure,
            App, Header, Footer, FooterColumns, Main, SkipLink, Sidebar, Error, LocaleSelect,
            AuthForm, PricingPlan, PricingPlans, PricingTable, BlogPost, BlogPosts, ChangelogVersion, ChangelogVersions,
            Breadcrumb, Pagination, Stepper, Timeline, NavigationMenu, Collapsible, Tree, Marquee, ScrollArea, Splitter,
            Drawer, Slideover, ContextMenu, CommandPalette, ColorModeButton, ColorModeSwitch, ColorModeSelect, ColorModeAvatar, ColorModeImage,
            Page, PageHeader, PageHero, PageSection, PageFeature, PageGrid, PageColumns, PageCard, PageCta, PageLinks, PageList, PageLogos, PageAnchors, PageAside, PageBody,
            Calendar, InputDate, InputTime, ColorPicker, FileUpload, Carousel,
        ];
    }

    /// <summary>Registers Klyroo.UI in an <see cref="IServiceCollection"/>.</summary>
    public static class KlyrooServiceCollectionExtensions
    {
        /// <summary>
        /// Registers Klyroo.UI. Call it in the server <c>Program.cs</c> and in the client one with the same configuration,
        /// ideally through a shared method in the client project.
        /// </summary>
        public static IServiceCollection AddKlyrooUi(this IServiceCollection services, Action<KlyrooOptions>? configure = null)
        {
            // A second call (from a library and the app, say) configures the same options instead of being ignored.
            var options = services.FirstOrDefault(d => d.ServiceType == typeof(KlyrooOptions))?.ImplementationInstance as KlyrooOptions;
            if (options is null)
            {
                options = new KlyrooOptions();
                services.AddSingleton(options);
            }
            configure?.Invoke(options);

            services.TryAddSingleton<IClassMerger, TailwindClassMerger>();
            services.TryAddSingleton<ThemeResolver>();
            services.TryAddSingleton<MisuseWarnings>(MisuseWarnings.Create);
            services.TryAddScoped<IKlyToastService, ToastService>();
            services.TryAddScoped<IKlyOverlayService, OverlayService>();
            services.TryAddScoped<IKlyCultureStore, KlyLocalStorageCultureStore>();
            services.TryAddScoped<KlyPersistedStateBudget>();
            return services;
        }
    }
}
