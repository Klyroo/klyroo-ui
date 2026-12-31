# Klyroo.UI

Accessible Blazor components styled with Tailwind CSS v4, for .NET developers who build web apps and .NET MAUI Blazor Hybrid apps.

[![CI](https://github.com/klyroo/klyroo-ui/actions/workflows/ci.yml/badge.svg)](https://github.com/klyroo/klyroo-ui/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/vpre/Klyroo.UI.svg)](https://www.nuget.org/packages/Klyroo.UI)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](https://github.com/klyroo/klyroo-ui/blob/main/LICENSE) [![Docs](https://img.shields.io/badge/docs-ui.klyroo.xyz-10b981)](https://ui.klyroo.xyz/) [![Discord](https://img.shields.io/badge/discord-join%20the%20community-5865F2?logo=discord&logoColor=white)](https://klyroo.xyz/discord/) [![Good first issues](https://img.shields.io/github/issues/Klyroo/klyroo-ui/good%20first%20issue?label=good%20first%20issues&color=7057ff)](https://github.com/Klyroo/klyroo-ui/issues?q=is%3Aopen+label%3A%22good+first+issue%22)

[![The Klyroo.UI playground: the knobs of a Button on the left (component, color, variant, size, label, icons), the live component in the middle and its Razor code on the right](https://raw.githubusercontent.com/Klyroo/klyroo-ui/main/.github/assets/playground-light.png)](https://klyroo.xyz/playground/ui/)

**[Documentation](https://ui.klyroo.xyz/)** · **[Open the playground](https://klyroo.xyz/playground/ui/)** · [Getting started](docs/getting-started.md) · [Guides](docs/guides.md) · [Contributing](CONTRIBUTING.md) · **[Discord](https://klyroo.xyz/discord/)**

Klyroo.UI gives a Blazor app a complete set of components, a design system built on CSS variables and a build that
bundles icons, fonts and Tailwind for you. Opening, closing, focus and keyboard handling run in the browser, so the
components work in static server rendering, Interactive Server, WebAssembly and Auto, and in a `BlazorWebView`.

## Why Klyroo.UI

`AddKlyrooUi()` and `<KlyApp>` give a Blazor app the component layer you would otherwise write and test yourself, with the parts that are easy to get wrong already handled:

- **Overlays work before the page is interactive.** A popover, a menu or a modal opens, closes, moves focus and handles the keyboard in a custom element in the browser, so it works in static server rendering and needs no JavaScript interop code from you; .NET only hears about the state you bind.
- **A brand palette is checked for contrast.** You map the semantic colors to a palette in C#, Klyroo.UI computes the fill, text and on-fill shades for light and dark mode, and by default a palette that cannot meet the contrast ratios throws an exception naming the color and the rule (unless you set `o.Colors.AllowLowContrast`), instead of shipping unreadable buttons.
- **The build brings icons, fonts and Tailwind.** Any Iconify icon is bundled by name, fonts are self-hosted and Tailwind v4 is compiled by the standalone binary, so the app needs no Node.js and makes no request to a third party when the page runs.
- **Every text comes from a locale.** Components read their labels, announcements and units from twelve built-in locales, follow the culture of the user and render Arabic right to left, and the tests fail when a locale misses a message.
- **Accessibility is tested, not assumed.** Components follow the WAI-ARIA Authoring Practices patterns on native elements (`<dialog>`, `popover`, `<input>`), and the end-to-end tests of the documentation site run axe on every component page in every render mode.
- **The same catalog reaches native MAUI.** Reuse the Razor pages in a `BlazorWebView`, or build native screens with `Klyroo.UI.Maui`, where every Blazor component of the Klyroo libraries has a native control of the same name or a recorded reason why it cannot (`node build/maui-coverage.mjs` checks it).

The [playground](https://klyroo.xyz/playground/ui/) runs the real components in your browser: pick one of fifteen (buttons, inputs, tabs and read-only blocks such as stat, meter and breakdown), turn its knobs, switch the color mode and the accent, and the Razor code beside it follows.

## What you can build

| You want | Start with |
| :--- | :--- |
| Your brand colors in light and dark mode | [Change the palette and the design tokens](docs/guides.md#change-the-palette-and-the-design-tokens) |
| A form that validates in static rendering and in the interactive modes | [Validate a form in every render mode](docs/guides.md#validate-a-form-in-every-render-mode) |
| A confirmation or a form in a dialog, opened from a service | [Open a dialog from code](docs/guides.md#open-a-dialog-from-code) |
| A record page with figures, facts, amounts and a history | [Show read-only information](docs/guides.md#show-read-only-information) |
| An app in the language of the user, right to left in Arabic | [Localize the app](docs/guides.md#localize-the-app) |
| Responsive images from a CDN or from your own server | [Serve responsive images](docs/guides.md#serve-responsive-images) |
| An admin shell with a collapsible sidebar and resizable panels | [DashboardGroup](docs/components/dashboard-group.md) and [DashboardSidebar](docs/components/dashboard-sidebar.md) |
| A chat interface for an AI assistant | [ChatMessages](docs/components/chat-messages.md) and [ChatPrompt](docs/components/chat-prompt.md) |

## Features

- **155 components**: elements, form controls, overlays, navigation, data, read-only blocks, layout, page sections, dashboards, chat and a rich text editor, listed [below](#components).
- **Every render mode**: the same markup in static server rendering, Interactive Server, WebAssembly and Auto, because UI state lives in custom elements in the browser unless you bind it.
- **Two stylesheet modes**: load the precompiled `klyroo.css`, or let the build compile your Tailwind v4 stylesheet with the Klyroo theme and no Node.
- **Design tokens and palettes**: map the semantic colors to any Tailwind palette in C#, with the contrast rules checked, or override `--klyroo-*` CSS variables.
- **Build-time icons and fonts**: any Iconify icon works by name and fonts are self-hosted, with no request to a third party when the page runs.
- **Responsive images**: `KlyImage` fills `srcset` and `sizes` through providers for Cloudinary, imgix, ImageKit, Cloudflare, Netlify, Vercel and Bunny, or through your own server with libvips.
- **Twelve locales**: every text comes from a locale, components follow the culture of the user, and Arabic renders right to left.
- **Blazor web**: use [Klyroo.UI.Blazor](https://github.com/Klyroo/klyroo-ui/tree/main/src/Klyroo.UI.Blazor) for Razor components with static server rendering, Interactive Server, WebAssembly or Auto. The package references the existing `Klyroo.UI` library.
- **.NET MAUI Blazor Hybrid**: use the same Blazor package and reuse your Razor pages in a `BlazorWebView` on Android, iOS, macOS (Mac Catalyst) or Windows. See the [Hybrid sample](https://github.com/Klyroo/klyroo-ui/tree/main/samples/Klyroo.Maui).
- **Native .NET MAUI**: use [Klyroo.UI.Maui](https://github.com/Klyroo/klyroo-ui/tree/main/src/Klyroo.UI.Maui) from source for C# controls rendered as native views on the same four platforms. See the [native sample](https://github.com/Klyroo/klyroo-ui/tree/main/samples/Klyroo.Maui.Native).

## Components

Every component name starts with `Kly`, so `Button` is `KlyButton`. The list counts the 155 public components that you place in a page.
The records they take (`KlyTabItem`, `KlySelectItem`, ...), the `*Ui` slot records, the base classes and the internal helper components
that the [API reference](https://github.com/klyroo/klyroo-ui/blob/main/docs/api-reference.md) also lists are not counted.

- **Elements** (21): Button, Badge, Avatar, AvatarGroup, Card, Alert, Banner, Chip, Container, Empty, FieldGroup, Icon, Image, InfiniteScroll, Kbd, Link, Progress, Separator, Skeleton, Spinner, User
- **Form** (25): Form, FormField, Input, InputNumber, InputTags, InputMenu, InputDate, InputTime, InputRating, PinInput, Textarea, Checkbox, CheckboxGroup, Switch, RadioGroup, Select, SelectMenu, Listbox, Slider, RangeSlider, Toggle, ToggleGroup, Calendar, ColorPicker, FileUpload
- **Overlay** (9): Modal, Slideover, Drawer, Popover, Tooltip, DropdownMenu, ContextMenu, CommandPalette, Toaster
- **Color mode** (5): ColorModeButton, ColorModeSwitch, ColorModeSelect, ColorModeAvatar, ColorModeImage
- **Navigation** (12): Tabs, Accordion, Collapsible, Breadcrumb, Pagination, Stepper, Timeline, NavigationMenu, Tree, Marquee, ScrollArea, Splitter
- **Content** (5): ContentNavigation, ContentSearch, ContentSearchButton, ContentSurround, ContentToc
- **Data** (4): Table, Column, Chart, Carousel. `KlyTable` is a simple client-side table over a list you already hold; for server data, paging and filters use [Klyroo.Table](https://github.com/klyroo/klyroo-table)
- **Blocks** (12): Heading, Text, Stat, StatGroup, Facts, Breakdown, Diff, RecordList, List, DateTile, Meter, ImageGallery (read-only figures, facts and history)
- **Layout** (10): App, Header, Main, Footer, FooterColumns, Sidebar, SkipLink, Error, LocaleSelect, Theme
- **Page** (23): Page, PageHeader, PageHero, PageSection, PageFeature, PageGrid, PageColumns, PageCard, PageCta, PageLinks, PageList, PageLogos, PageAnchors, PageAside, PageBody, AuthForm, PricingPlan, PricingPlans, PricingTable, BlogPost, BlogPosts, ChangelogVersion, ChangelogVersions
- **Dashboard** (10): DashboardGroup, DashboardSidebar, DashboardSidebarCollapse, DashboardSidebarToggle, DashboardPanel, DashboardResizeHandle, DashboardNavbar, DashboardToolbar, DashboardSearch, DashboardSearchButton
- **Chat** (9): ChatMessages, ChatMessage, ChatPrompt, ChatPromptSubmit, ChatPalette, ChatAttachment, ChatReasoning, ChatShimmer, ChatTool
- **Editor** (6): Editor, EditorToolbar, EditorDragHandle, EditorSuggestionMenu, EditorMentionMenu, EditorEmojiMenu
- **Head** (5): ColorModeScript, CultureMeta, Fonts, Head, ThemeStyle (the components that go in `<head>`)

## Packages

| Package | Description |
| :--- | :--- |
| [`Klyroo.UI`](https://www.nuget.org/packages/Klyroo.UI) | The components, themes, twelve locales, stylesheets, JavaScript and the build targets for fonts, icons and Tailwind. |
| [`Klyroo.UI.Server`](https://www.nuget.org/packages/Klyroo.UI.Server) | Lets components read cookies in static rendering and prerendering over `HttpContext`. ASP.NET Core server projects only. |
| [`Klyroo.UI.Images`](https://www.nuget.org/packages/Klyroo.UI.Images) | Image providers for `KlyImage`: Cloudinary, imgix, ImageKit, Cloudflare Images, Netlify, Vercel, Bunny and URL templates. |
| [`Klyroo.UI.Images.Local`](https://www.nuget.org/packages/Klyroo.UI.Images.Local) | An ASP.NET Core endpoint that resizes and converts images with libvips, and the provider that uses it. |

The other three packages have the same version as `Klyroo.UI` and build on it. `Klyroo.UI.Server` depends on exactly that version. The repository also contains `Klyroo.UI.Blazor` (a meta-package bringing in `Klyroo.UI`) and [`Klyroo.UI.Maui`](src/Klyroo.UI.Maui/README.md) (native .NET MAUI controls with no WebView, built from source).

## Prerequisites

To use the library in an app:

- **The .NET 10 or .NET 11 SDK**, and an app that targets `net10.0` or `net11.0`. The packages are prereleases, so every `dotnet add package` command needs `--prerelease`.
- **A Blazor app**: a Blazor Web App (static server rendering, Interactive Server, WebAssembly or Auto) or a .NET MAUI Blazor Hybrid app. Components that call .NET when the user acts (`OnClick`, `@bind-Open`) need an interactive render mode; the others also work in static server rendering. In a WebAssembly or Auto app, register the services in the server project and in the `.Client` project.
- **A browser with the native popover API**, which Klyroo.UI uses: Chrome and Edge 114, Safari 17 or Firefox 125, or later. In a .NET MAUI app, that means iOS or Mac Catalyst 17, or an Android System WebView 114 or later.
- **Network access on the first build** only if your app self-hosts web fonts (`KlyrooFont`), uses icons outside the built-in set, or compiles Tailwind (`KlyrooTailwind`): the build downloads them once and caches them under `obj/klyroo`. Node.js is not needed.
- **Tailwind CSS is optional.** Without it, link the precompiled stylesheets. With Tailwind v4 in your app, turn on `KlyrooTailwind`: the build runs the Tailwind standalone binary, so no Node.js either.

To build this repository you need the .NET 11 SDK (a newer SDK works too, see `global.json`) and clones of `klyroo-query`, `klyroo-table` and `klyroo-stack` in the same parent folder: the test projects and the Dashboard template reference them by relative path (`../klyroo-query/...`). See [Contributing](https://github.com/klyroo/klyroo-ui/blob/main/CONTRIBUTING.md).

## Installation

```bash
dotnet add package Klyroo.UI --prerelease
```

Register the services in the server `Program.cs` and, for a WebAssembly or Auto app, in the `.Client` project with the
same configuration:

```csharp
using Klyroo.UI;

builder.Services.AddKlyrooUi();
```

Import the namespace in `_Imports.razor`:

```razor
@using Klyroo.UI
```

Load the styles in `<head>` of `App.razor`. Without Tailwind in your app, link the precompiled sheets:

```razor
<KlyColorModeScript />
<KlyThemeStyle />
<link rel="stylesheet" href="@Assets["_content/Klyroo.UI/klyroo.preflight.css"]" />
<link rel="stylesheet" href="@Assets["_content/Klyroo.UI/klyroo.css"]" />
```

If your app compiles Tailwind v4, turn on `KlyrooTailwind` in the project file, import the Klyroo theme after Tailwind and
load your own compiled sheet instead:

```xml
<PropertyGroup>
  <KlyrooTailwind>true</KlyrooTailwind>
</PropertyGroup>
```

Create `Styles/app.css`, delete the `wwwroot/app.css` of the Blazor template (the compiled sheet takes its address) and link
`app.css`:

```css
@import "tailwindcss";
@import "../obj/klyroo/klyroo.theme.css";
```

Remove Bootstrap if the Blazor template added it: CSS outside a cascade layer overrides the layered CSS of Tailwind v4.

## Quick start

Wrap the layout in `KlyApp`, once, around the body. It renders the toaster and the host of `IKlyOverlayService` (dialogs opened from code), resolves the locale and writes `lang` and `dir`:

```razor
@inherits LayoutComponentBase

<KlyApp>
    <KlyMain>
        @Body
    </KlyMain>
</KlyApp>
```

Then use the components:

```razor
@page "/settings"

<KlyFormField Label="Display name">
    <KlyInput @bind-Value="_name" Placeholder="Ada Lovelace" />
</KlyFormField>
<KlySwitch @bind-Value="_notify" Label="Email notifications" />
<KlyPopover>
    <ChildContent><KlyButton Label="Details" Variant="KlyButtonVariant.Outline" /></ChildContent>
    <Content><p class="p-3">Opens and closes in the browser, with no round trip.</p></Content>
</KlyPopover>
<KlyButton Label="Save" OnClick="SaveAsync" />

@code {
    private string? _name;
    private bool _notify = true;

    private Task SaveAsync() => Task.CompletedTask;
}
```

The popover has no `@bind-Open`, so .NET is never called when it opens. The save button has an `OnClick`, so it renders disabled until the
page is interactive; use `Href` or `Type="KlyButtonType.Submit"` on a button that must work in a static page.
[Getting started](https://github.com/klyroo/klyroo-ui/blob/main/docs/getting-started.md) builds a complete form step by step.

## Theming

Map the semantic colors to palettes in `AddKlyrooUi`. Klyroo.UI computes the fill, the text color and the on-fill color for
light and dark mode and keeps the contrast ratios.

```csharp
using Klyroo.UI;

builder.Services.AddKlyrooUi(o =>
{
    o.Colors.Primary = KlyPalette.Blue;
    o.Colors.Neutral = KlyPalette.Zinc;
    o.Colors.Add("tertiary", KlyPalette.Indigo);
    o.Button.Slot("base", "font-semibold");
});
```

Four levels of customization, from the broadest to the narrowest: the palettes, the `--klyroo-*` CSS variables, the theme of
each component in `AddKlyrooUi`, and the `Class` and `Ui` parameters of one instance. See the
[guides](https://github.com/klyroo/klyroo-ui/blob/main/docs/guides.md#change-the-palette-and-the-design-tokens) and [Concepts](https://github.com/klyroo/klyroo-ui/blob/main/docs/concepts.md#components-slots-and-themes).

## Documentation

| | |
| :--- | :--- |
| [Getting started](https://github.com/klyroo/klyroo-ui/blob/main/docs/getting-started.md) | Step-by-step first integration |
| [Guides](https://github.com/klyroo/klyroo-ui/blob/main/docs/guides.md) | Task-oriented recipes |
| [Concepts](https://github.com/klyroo/klyroo-ui/blob/main/docs/concepts.md) | How the library works |
| [Platforms](https://github.com/klyroo/klyroo-ui/blob/main/docs/platforms.md) | Render modes, .NET MAUI, NativeAOT |
| [API reference](https://github.com/klyroo/klyroo-ui/blob/main/docs/api-reference.md) | Every public type and member |
| [FAQ](https://github.com/klyroo/klyroo-ui/blob/main/docs/faq.md) | Troubleshooting and limitations |

## Compatibility

- .NET 10 and .NET 11: the packages target `net10.0` and `net11.0`, and building this repository needs the .NET 11 SDK (`global.json`).
- Static server rendering, Interactive Server, WebAssembly and Auto, and a .NET MAUI `BlazorWebView`. The components use the native popover API, so a web view needs iOS 17 or Mac Catalyst 17, or an Android System WebView of Chrome 114 or later.
- `Klyroo.UI`, `Klyroo.UI.Images` and `Klyroo.UI.Server` declare `IsAotCompatible`: the trimming and AOT analyzers report no warning. No NativeAOT app is published and tested here, and `Klyroo.UI.Images.Local` does not declare it.
- Fonts, icons and Tailwind are resolved by the build, which needs the network once (or a filled cache). Tailwind needs no Node.

## Klyroo ecosystem

Klyroo is a family of independent .NET libraries that compose. Each one has its own repository, versions and releases.

| Library | Description |
| :--- | :--- |
| **[Klyroo.UI](https://github.com/klyroo/klyroo-ui)** | Accessible Blazor components for the web and .NET MAUI Blazor Hybrid, styled with Tailwind CSS v4 |
| [Klyroo.Query](https://github.com/klyroo/klyroo-query) | Typed query model, URL state sync, and IQueryable / EF Core execution |
| [Klyroo.Table](https://github.com/klyroo/klyroo-table) | Data lists with table and card-grid layouts, filters, selection and actions |
| [Klyroo.Form](https://github.com/klyroo/klyroo-form) | Schema-driven forms, validation and wizards |
| [Klyroo.Dashboard](https://github.com/klyroo/klyroo-dashboard) | Dashboard controller, filters and Blazor blocks: stats, gauges, charts, tables and feeds |
| [Klyroo.Display](https://github.com/klyroo/klyroo-display) | Code highlighting, secret and file list components, media player controls and file preview |
| [Klyroo.Spreadsheet](https://github.com/klyroo/klyroo-spreadsheet) | Import wizard for CSV, TSV, Excel and pasted data, with column and value mapping |
| [Klyroo.Guides](https://github.com/klyroo/klyroo-guides) | In-app guides: step-by-step tours across pages, a getting started checklist and progress per user |
| [Klyroo.Agent](https://github.com/klyroo/klyroo-agent) | Bridge that lets AI agents read and act on Klyroo forms, dashboards and imports |
| [Klyroo.Hotkey](https://github.com/klyroo/klyroo-hotkey) | Server-side .NET client for Hotkey cloud browsers, human handoffs and signed webhooks |
| [Klyroo.Stack](https://github.com/klyroo/klyroo-stack) | Meta-package, MCP documentation server and `dotnet new` templates |

## Contributing

Klyroo.UI is built in the open, and a contribution of any size helps, from a clearer sentence in a guide to a new component. A few places to start:

- **Pick a [good first issue](https://github.com/Klyroo/klyroo-ui/issues?q=is%3Aopen+label%3A%22good+first+issue%22).** Each one names the files to touch and how to check the result, and you can ask questions on the issue itself.
- **Review a translation.** Only the English, French and German texts have been reviewed by a native speaker (`KlyLocales.ReviewedCodes`). If you read Arabic, Chinese, Dutch, Italian, Japanese, Portuguese, Russian or Spanish, a review of one file in `src/Klyroo.UI/Localization/Locales` is a complete pull request.
- **Try a native control on a device.** Every component that makes sense on a device has a native control in `src/Klyroo.UI.Maui`, but most of them were only checked by unit tests and a build, the common ones were only seen in pictures on iOS and Mac Catalyst, and none has run on Windows. A report of what looks or behaves wrong on your device is a useful issue.
- **Join the community on [Discord](https://klyroo.xyz/discord/).** Ask for help, show what you build with Klyroo, and talk with the people who write it.
- **Improve the documentation, or ask.** Every page of [ui.klyroo.xyz](https://ui.klyroo.xyz/) has an "Edit this page" link to its Markdown file in `docs/`, and a question in [Discussions](https://github.com/Klyroo/klyroo-ui/discussions) shows us where the docs fall short.

[CONTRIBUTING.md](https://github.com/klyroo/klyroo-ui/blob/main/CONTRIBUTING.md) walks you from a fresh clone to an open pull request, with a map of the code and the rules every component follows. Please follow the [code of conduct](https://github.com/klyroo/klyroo-ui/blob/main/CODE_OF_CONDUCT.md), and report security issues privately as described in [SECURITY.md](https://github.com/klyroo/klyroo-ui/blob/main/SECURITY.md).

The [contributor graph](https://github.com/Klyroo/klyroo-ui/graphs/contributors) lists everyone who has helped build Klyroo.UI.

[![Contributors to Klyroo.UI](https://contrib.rocks/image?repo=Klyroo/klyroo-ui)](https://github.com/Klyroo/klyroo-ui/graphs/contributors)

## License

[MIT](https://github.com/klyroo/klyroo-ui/blob/main/LICENSE)
