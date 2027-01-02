# Contributing to klyroo-ui

Thanks for helping build Klyroo. This guide takes you from a fresh clone to a merged pull request: what kind of help is most useful, how to get a working build, where the code lives, the rules every component follows, and what a reviewer looks for. Klyroo is a family of independent repositories, each with its own issues, tests, versions and releases, so a change usually belongs to exactly one of them. This one is **Klyroo.UI**, the base components that the other libraries build on.

klyroo-ui follows Nuxt UI's catalog and API where it makes sense, adapted to Blazor and to its render modes. Reference for a component's features: `https://ui.nuxt.com/raw/docs/components/<slug>.md`. The sections from [Rules that are not negotiable](#rules-that-are-not-negotiable) to [Done means](#done-means) are the checklist for adding or changing a component.

## Ways to contribute

You do not need to write C# to make a difference here, and none of these needs permission first:

| Contribution | Where to start | Good to know |
| :--- | :--- | :--- |
| Fix a small, well-scoped problem | Issues labelled [good first issue](https://github.com/Klyroo/klyroo-ui/issues?q=is%3Aopen+label%3A%22good+first+issue%22) | Each one names the files involved and how to check the result. Comment on it to say you are taking it. |
| Review a translation | `src/Klyroo.UI/Localization/Locales` | Only `en`, `fr` and `de` are listed in `KlyLocales.ReviewedCodes`. The other nine files hold drafts, and the messages added since the first review are marked "Draft translations" in a comment. A native speaker's review of one file, and adding its code to that list, is a complete pull request. |
| Improve the docs | `README.md`, `docs/guides.md`, `docs/getting-started.md`, `docs/concepts.md`, `docs/platforms.md`, `docs/faq.md` | Every page of [ui.klyroo.xyz](https://ui.klyroo.xyz/) links to its source with "Edit this page". `docs/components.md`, `docs/components/*.md` and `docs/api-reference.md` are generated: fix their text at the source (see [AI tooling](#ai-tooling)). |
| Add a test | `tests/Klyroo.UI.Tests` (bUnit) and `tests/js` (`node --test`) | A test that pins down a behavior the docs promise but no test checks is always welcome. Many browser modules in `src/Klyroo.UI/js` have no `node --test` file yet. |
| Try the native MAUI controls on a device | `src/Klyroo.UI.Maui` and `samples/Klyroo.Maui.Native` | Most native controls were only checked by unit tests and a build, the common ones were only seen in pictures on iOS and Mac Catalyst, and none has run on Windows (see the Status section of `src/Klyroo.UI.Maui/README.md`). A report of what looks or behaves wrong on your device is a good issue. |
| Help someone else | [Discord](https://klyroo.xyz/discord/), [Discussions](https://github.com/Klyroo/klyroo-ui/discussions) and open issues | Reproducing a reported bug, or answering a question you know the answer to, saves a maintainer time. |

For anything larger than a bug fix (a new component, a new parameter, a change of behavior), open an issue or a discussion first so the design is agreed before you write code. That conversation avoids a pull request that cannot be merged as written.

## Your first pull request

1. **Clone the repository next to its siblings.** Projects reference other Klyroo repositories by relative path: the test projects compile files of `klyroo-query` and `klyroo-stack`, and the Dashboard template builds against `klyroo-table` (which needs `klyroo-query`). CI checks out every sibling the same way (on the branch of the same name as yours when it exists there, otherwise on `main`), so the simplest setup is the whole family in one folder:

   ```bash
   mkdir klyroo && cd klyroo
   for r in ui query db table form dashboard display spreadsheet guides agent hotkey stack; do
     git clone https://github.com/klyroo/klyroo-$r.git
   done
   cd klyroo-ui
   ```

   Fork `klyroo-ui` on GitHub first if you do not have write access, and clone your fork in its place. The documentation site, its component pages and its live examples live in `klyroo-stack` (`site/`), which references this repository by relative path, so keep the two next to each other.

2. **Install the .NET 11 SDK.** `global.json` pins 11.0.100 and rolls forward to a newer major. Install it from [dot.net](https://dot.net). Node.js (22 in CI) and `npm ci` are only needed to rebuild the generated assets (icons, theme classes, `klyroo.css`, JavaScript bundles) with `npm run build`, and to run the JavaScript tests.

3. **Build and run the tests** to confirm your setup before you change anything. This is the quick run of CI, without the browser tests of the templates:

   ```bash
   dotnet build Klyroo.UI.slnx -c Release
   dotnet test Klyroo.UI.slnx -c Release --no-build --ignore-exit-code 8 -- --filter-not-namespace Klyroo.UI.E2E
   ```

4. **Branch, change, test.** Name the branch after the change (`fix/popover-focus-return`, `docs/localize-example`), make the change with a test, and run the tests again. After a change to a theme or to `js/`, run `npm run build` and commit the generated files.

5. **Format and open the pull request.** Run `dotnet format Klyroo.UI.slnx --include src/ tests/` on the files you touched, push, and open a pull request against `main`. CI reports the formatting of `src/`, `tests/`, `build/` and `samples/` without failing on it yet, because the code predates `.editorconfig`. The template lists what the reviewer will check.

## How the code is organised

```mermaid
flowchart LR
    BT["Klyroo.UI.Build.Tasks<br/>MSBuild tasks: fonts, icons, Tailwind"] -. "build only" .-> UI["Klyroo.UI<br/>components, themes, locales, JS"]
    UI --> B["Klyroo.UI.Blazor<br/>meta-package"]
    UI --> S["Klyroo.UI.Server<br/>request cookies"]
    UI --> I["Klyroo.UI.Images<br/>CDN providers"]
    I --> IL["Klyroo.UI.Images.Local<br/>libvips endpoint"]
    UI --> CE["Klyroo.UI.ClassExtractor<br/>(build/) theme classes"]
    UI --> TPL["templates/*<br/>package swapped for the source"]
    UI --> TBL["Klyroo.Table<br/>(klyroo-table)"]
    TBL --> TPL
    M["Klyroo.UI.Maui<br/>native controls, no Blazor"]
```

An arrow goes from a project to the one that references it. `Klyroo.UI` holds every component and is checked by the trimming and AOT analyzers (`IsAotCompatible`), so code there must not use reflection that the trimmer cannot see. `Klyroo.UI.Maui` references no other Klyroo project: it follows the same design tokens with native views, is built apart from the solution, and has its own `Directory.Build.props` and `global.json`.

| Path | What lives there |
| :--- | :--- |
| `src/Klyroo.UI/Components/<Name>` | One folder per component family: the `.razor` files, their code-behind, the item records and the `<Name>Ui` slot records. |
| `src/Klyroo.UI/js` | The custom elements that hold the UI state in the browser, imported by `js/index.js` and bundled by esbuild into `wwwroot/Klyroo.UI.lib.module.js` (the editor engine into `wwwroot/klyroo-editor.js`). |
| `src/Klyroo.UI/Theming` | The themes of every family (`Themes.<Family>.cs`), the options (`KlyrooOptions.<Family>.cs`), the palettes and their contrast math, and the default tokens (`KlyThemeTokens.cs`). |
| `src/Klyroo.UI/Localization` | `KlyMessages` (every user-visible text, split by family in `Messages/`), one locale per language in `Locales/`, and `KlyLocales`. |
| `src/Klyroo.UI/Images` | `KlyImage` settings and the provider abstraction. |
| `src/Klyroo.UI/styles`, `src/Klyroo.UI/wwwroot` | The Tailwind sources and tokens (`klyroo.base.css`, `generated/`) and the generated stylesheets and bundles. Both are committed. |
| `src/Klyroo.UI/buildTransitive` | The build targets the package brings to an app: self-hosted fonts, bundled icons, Tailwind and the tasks they run. |
| `src/Klyroo.UI.Build.Tasks` | The MSBuild tasks behind those targets (`netstandard2.0`, not packed on its own). |
| `src/Klyroo.UI.Blazor` | A meta-package that brings in `Klyroo.UI`. |
| `src/Klyroo.UI.Server` | Request cookies over `HttpContext` for static rendering and prerendering. |
| `src/Klyroo.UI.Images`, `src/Klyroo.UI.Images.Local` | The CDN providers of `KlyImage`, and the libvips endpoint with its provider. |
| `src/Klyroo.UI.Maui` | The native .NET MAUI controls. It needs the MAUI workload and is not in `Klyroo.UI.slnx`. |
| `build/` | The build scripts, among them `gen-icons.mjs`, `verify-package.mjs`, `verify-templates.mjs`, `export-template.mjs`, `maui-coverage.mjs`, the class extractor, `Version.props` and `ExactProjectReferences.targets`. |
| `tests/Klyroo.UI.Tests` | bUnit tests of the components, the themes, the locales and the generated assets. |
| `tests/Klyroo.UI.Images.Tests`, `tests/Klyroo.UI.Images.Local.Tests`, `tests/Klyroo.UI.Server.Tests` | Tests of the other packages. |
| `tests/Klyroo.Templates.Tests`, `tests/Klyroo.UI.E2E` | The shared content code of the templates, and the templates driven in a real browser. |
| `tests/Klyroo.UI.E2E.Host` | A small static app of the elements, for the browser tests that need no template (an enhanced navigation between two renders of one page). |
| `tests/Klyroo.UI.Maui.Tests` | Unit tests of the native controls (run on `net11.0`). |
| `tests/js` | `node --test` tests of the browser modules. |
| `templates/` | The nine project templates (Starter, Dashboard, Landing, Docs, SaaS, Portfolio, Changelog, Chat, Editor) and `_shared/Content`. |
| `samples/Klyroo.Maui`, `samples/Klyroo.Maui.Native` | A .NET MAUI Blazor Hybrid sample and a native MAUI sample. |
| `skills/klyroo-ui` | The agent skill and its generated component reference. |
| `docs/` | The pages of [ui.klyroo.xyz](https://ui.klyroo.xyz/). The component pages, `docs/icons/lucide.json` and `docs/api-reference.md` are generated: do not edit them by hand. |

[Concepts](docs/concepts.md) explains what runs in the browser and what runs in .NET, and is the best page to read before a change to a component's state.

## Rules that are not negotiable

1. **Every render mode.** Each component works in Interactive Server, WebAssembly, Auto and static server rendering.
   What can only work with interactivity must say so in its XML docs and degrade honestly (a `KlyButton` with
   `OnClick` renders disabled until the page is interactive).
2. **UI state lives in the browser.** Opening, closing, focus, keyboard navigation, highlighting and selection run in
   a custom element (`src/Klyroo.UI/js/<name>.js`). .NET only hears about state that is bound
   (`ValueChanged.HasDelegate` / `OpenChanged.HasDelegate`); unbound, no handler is attached at all.
3. **The JS/.NET protocol.** A custom element reports changes with `kly-toggle` (`open`) or `kly-change` (`value`),
   through `Reporter` from `js/shared.js`, which adds a sequence number. The component:
   - renders `data-kly-seq="@(Bound ? _sequence : null)"` as the **first** attribute of the custom element;
   - stores `e.Sequence` in its handler before anything else;
   - adds `@onkly...:stopPropagation="true"` so nested components don't trigger each other;
   - puts `[DynamicDependency(PublicConstructors | PublicProperties, typeof(KlyChangeEventArgs))]` (or the toggle args)
     on the handler, or trimming removes the event args.

   The element observes `data-kly-seq` and its state attribute, ignores renders older than its last report
   (`reporter.isStale()`), and re-applies the rendered state in a `queueMicrotask` when `data-kly-seq` changes.
   Reuse `kly-change` / `kly-toggle`; a new event type needs registering in `js/index.js` and `EventHandlers.cs`.
   Read the rendered value with `reporter.take(attr)`: it returns it only when the attribute changed or a bound render
   arrived, so an **unbound** element never undoes the user when Blazor re-renders or children change.
   Give the element a `refresh()` that calls `reporter.adopt()` and re-applies what an enhanced-navigation merge resets
   (attributes it set, tabindex, hidden inputs); every `kly-*` element with `refresh()` is called after `enhancedload`.
   Call `reporter.noteRender(oldValue, newValue)` in `attributeChangedCallback` for the attribute that holds the state:
   `adopt()` then returns true when the merge changed that state while it looked stale (another page renders another
   state), and `refresh()` shows it; a render of the same state (the same page again) keeps what the user did.
4. **Never fight Blazor over the DOM.** The element may set attributes Blazor does not render, and may change
   attributes Blazor rendered only when Blazor would render the same value afterwards (bound) or never re-render them
   (unbound). It never replaces text nodes or elements Blazor rendered: put a label in an attribute and show it with
   `before:content-[attr(data-label)]`, or append into an element Blazor renders empty.
   Custom elements wire themselves with `observeChildren` (Blazor inserts an element before its children).
5. **Accessibility.** Follow the WAI-ARIA Authoring Practices pattern of the component; native elements first
   (`<dialog>`, `popover`, `<input>`, `<details>` only for disclosure). Text at least 4.5:1, control boundaries and
   state indicators at least 3:1, in light and dark. Every page must pass axe.
6. **Theme through tokens only.** Colors come from `--klyroo-*` tokens and the `data-color` variables
   (`--kly-color`, `--kly-color-text`, `--kly-color-contrast`); no Tailwind palette colors in themes. Focus outlines use
   `outline-(--kly-color-text)` or `outline-(--klyroo-primary-text)`. Sizes are `KlySize` (xs to xl) where they apply. A color token added to `klyroo.base.css` also goes into the default
   tables of `Theming/KlyThemeTokens.cs` (a test compares them), and a solid fill must keep 4.5:1 for its `-contrast` text at
   the `/90` and `/80` hover and pressed states.
7. **Static ids and loops.** Ids come from `NewId(...)`. In a Razor `for` loop, copy the index into a local before any
   child component content or lambda uses it.
8. **No text in components.** Every text a person reads or hears (labels, placeholders, announcements, units, key names) is a
   `KlyMessages` property read as `Messages.X` (and `CurrentLocale` for the culture), never a literal. Browser code gets texts through
   `data-*` attributes rendered by .NET; a JS default is a last resort. Date and number formatting defaults to
   `CurrentLocale.Culture`, an explicit `Culture` parameter wins. Use logical utilities (`ms-`, `pe-`, `start-`, `rounded-s`) and give
   arrows and chevrons an `rtl:` variant. The tests fail when a locale lacks a message or changes its placeholders.
9. **Interop is primitive.** Calls into JS pass strings and numbers, never anonymous objects (trimming).

## Where things go (one family = one set of files)

| What | Where |
|---|---|
| Component | `src/Klyroo.UI/Components/<Name>/Kly<Name>.razor` (+ `.razor.cs`), item records next to it |
| Slot overrides | `<Name>Ui` record implementing `IKlySlotOverrides`, in the component folder |
| Theme | `src/Klyroo.UI/Theming/Themes.<Family>.cs`: `internal static partial class Themes` |
| Options | `src/Klyroo.UI/Theming/KlyrooOptions.<Family>.cs`: `public sealed partial class KlyrooOptions` (theme properties) |
| Texts | `src/Klyroo.UI/Localization/Messages/KlyMessages.<Family>.cs`: `public sealed partial record KlyMessages` (init-only strings, English defaults) |
| Translations | one file per language in `src/Klyroo.UI/Localization/Locales/<Code>.cs`: add every new message to all twelve |
| Browser behavior | `src/Klyroo.UI/js/<name>.js`, imported in `js/index.js`; use `js/shared.js` helpers |
| Docs examples | in the klyroo-stack repository: `site/Klyroo.Stack.Site.Client/Examples/<Name><What>Example.razor` (unique names) |
| Docs catalog | in klyroo-stack: `site/Klyroo.Stack.Site.Client/Docs/Catalog.<Family>.cs`: `public static partial class Catalog { private static readonly ComponentDoc[] <Family> = [...]; }`, then add `.. <Family>` to `Components` in `Catalog.cs` |
| Unit tests | `tests/Klyroo.UI.Tests/<Family>Tests.cs`, deriving from `KlyrooTestContext` |
| E2E tests | in klyroo-stack: `tests/Klyroo.Stack.E2E/<Family>Tests.cs`: an axe theory over the family's slugs in all four modes, plus behavior tests, **bound and unbound**, and after an enhanced navigation for elements that set attributes |
| Template browser tests | `tests/Klyroo.UI.E2E/<Name>TemplateTests.cs` (the run of the app) and `Checks/<Name>Checks.cs` (what it does in a browser, shared with the live demo test of klyroo-stack) |

Form controls derive from `KlyFieldBase<T>` (EditForm integration, `FormFieldContext`); custom markup that must post
uses `EditBridge` and a hidden input, like `KlySelect`. Overlays build on `<kly-popover>` / `<kly-modal>` patterns.

## Build, test, format

```bash
export DOTNET_ROOT=$HOME/.dotnet PATH=$HOME/.dotnet:$PATH DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1   # when the SDK lives in ~/.dotnet
npm ci                     # or symlink node_modules from the main checkout
npm run build              # icons, theme classes, klyroo.css, JS bundles: commit the results
npm run test:js            # JavaScript tests
dotnet build Klyroo.UI.slnx  # warnings are errors
dotnet test --project tests/Klyroo.UI.Tests
dotnet test --project tests/Klyroo.UI.Images.Tests         # provider URLs
dotnet test --project tests/Klyroo.UI.Images.Local.Tests   # optimizer parameters, security, resizing
dotnet test --project tests/Klyroo.UI.Server.Tests         # Klyroo.UI.Server: request cookies over IHttpContextAccessor
dotnet test --project tests/Klyroo.Templates.Tests         # shared content code of the templates
dotnet test --project tests/Klyroo.UI.E2E                  # the templates in a real browser (see below)
dotnet format Klyroo.UI.slnx --include src/ tests/         # fix formatting of the files you touched
```

The build treats warnings as errors and nullable reference types are enabled everywhere: fix a warning instead of suppressing it. The component end-to-end tests and the MCP tools are tested in klyroo-stack.

`GeneratedAssetsTests` fails when a theme class is missing from `klyroo.css` (typo, invalid Tailwind syntax) or
`npm run build` was not run. Generated files (`src/Klyroo.UI/wwwroot` and `src/Klyroo.UI/styles/generated`) are committed, so run `npm run build` after changing a theme and commit the result.

### Browser tests of the templates

`tests/Klyroo.UI.E2E` starts each template of `templates/` as a real app on a free port, waits until it answers, and drives it with Playwright: the same
scenarios the templates were verified with (the pages, the forms, the data list, the editor, the chat, accessibility with axe, a path base, no horizontal
scroll, no failed request, no console error). Building the project builds the nine web projects first, and the tests start them with `dotnet run --no-build` in
Development. Two scenarios are about what a deployed app does (the WebAssembly hand-off of the Starter, the 503 page of a Changelog that has no releases to show):
they run the output of `dotnet publish` in Production, made once per run in a temporary folder.

Playwright needs a browser. In CI and on a machine with PowerShell:

```bash
dotnet build tests/Klyroo.UI.E2E -c Release
pwsh tests/Klyroo.UI.E2E/bin/Release/net11.0/playwright.ps1 install --with-deps chromium
dotnet test --project tests/Klyroo.UI.E2E -c Release --no-build
```

Without PowerShell, point the tests at a browser that is already installed: `KLYROO_BROWSER_EXECUTABLE=/usr/bin/google-chrome` (any Chromium-based browser) or
`KLYROO_BROWSER_CHANNEL=chrome`. `KLYROO_BROWSER` picks `chromium` (default), `firefox` or `webkit`. A class runs on its own with `-- --filter-class Klyroo.UI.E2E.LandingTemplateTests`.
The whole run takes about ten minutes. `build/verify-templates.mjs` runs the same classes against the published output of an exported template, through
`KLYROO_TEMPLATE_PUBLISHED` and `KLYROO_TEMPLATE_ASSEMBLY`.

The project is in `Klyroo.UI.slnx`, but a plain `dotnet test Klyroo.UI.slnx` would run it too, so the CI workflow leaves it out of the quick run
(`--filter-not-namespace Klyroo.UI.E2E`) and runs it in a job of its own, on every push to `main` and by hand (Actions, Run workflow); a pull request does not wait for it.
The checks of a template are compiled by klyroo-stack too (`tests/Klyroo.Stack.E2E`), which runs them against the live demo of the template behind the docs host.

The job runs `node build/run-browser-tests.mjs`, which runs a failed test a second time: failing twice fails the job, passing the second time lists the test as
unstable, with its first failure, in the summary of the run. Do not ignore that list: an unstable test is a race in the test or a rare defect of a component.

`EnhancedNavigationTests` drives `tests/Klyroo.UI.E2E.Host`, a static server app (no circuit) whose page `/enhanced/{step}` renders bound elements
with other state on step 2: after the user changed each of them on step 1, an enhanced navigation to step 2 must show what step 2 renders
(see `noteRender` and `adopt` above; the same page again keeps what the user did, which `NavTests` of klyroo-stack checks for the splitter). It runs on its own with `-- --filter-class Klyroo.UI.E2E.EnhancedNavigationTests`.

## Native .NET MAUI controls

`src/Klyroo.UI.Maui` is built apart from the Blazor libraries: its `Directory.Build.props` stops the repository's own props (central package versions) from leaking in, it imports `build/Version.props` for the shared version, and it is not in `Klyroo.UI.slnx`. It needs the MAUI workload. The `MAUI` workflow (`.github/workflows/maui.yml`) builds it for Android with its tests and the native sample, for iOS and Mac Catalyst, and for Windows (on iOS and Windows, it packs the package and builds an app that consumes it). It starts only for a change that can reach these builds: a new file linked from `src/Klyroo.UI` must be added to its `paths`. The Blazor Hybrid sample (`samples/Klyroo.Maui`) has its own workflow, `.github/workflows/maui-hybrid.yml`, which follows the web components: it starts the sample on an Android emulator and on Windows, and keeps a picture of each page on Windows in the artifact `pictures-windows`.

These workflows only compile for iOS and Mac Catalyst. To see a change there, start `MAUI on Apple` (`.github/workflows/maui-apple-run.yml`) by hand on your branch: Actions, MAUI on Apple, Run workflow. It runs `build/run-apple-samples.sh`, which starts both samples in the iPhone simulator and as Mac Catalyst apps, fails when a page does not draw, and keeps the pictures in the artifacts `pictures-ios` and `pictures-maccatalyst`. Look at them: the job cannot tell whether a page is right. An app, unlike a library, needs the exact Xcode of the .NET workload, so update the image of the job (`xcode-27`) with the SDK when it asks for another one.

```bash
dotnet workload install maui-android
dotnet test --project tests/Klyroo.UI.Maui.Tests
dotnet build samples/Klyroo.Maui.Native/Klyroo.Maui.Native.csproj -t:Run -f net11.0-android   # an emulator or a device must be running; on a Mac, also net11.0-ios and net11.0-maccatalyst
node build/maui-coverage.mjs                      # every Blazor component of the family has a native control, or a reason in build/maui-coverage.json
```

A new Blazor component needs a native control of the same name in `src/Klyroo.UI.Maui`, or an entry with its reason in `build/maui-coverage.json`: `maui-coverage.mjs` exits with code 1 otherwise.

## Sister packages

The libraries that build on Klyroo.UI (tables, forms, dashboards and the others of the family) live in their own repositories and
follow the rules above. Two rules apply to every one of them:

- **A theme file for Tailwind.** An app that compiles Tailwind must not need a second stylesheet. A second sheet loaded after `klyroo.css` repeats base utilities (`flex-col`, `px-6`...) in its own
  `@layer utilities`, so later rules beat the `lg:` and `dark:` variants of `klyroo.css`, and no load order is safe. The package ships a theme file (only an `@source inline(...)`)
  that its `buildTransitive` targets copy to `obj/klyroo/`. They set `KlyrooToolsPresent` to `true`, which makes the Tailwind entry generated by `KlyrooTailwind=true`
  import `obj/klyroo/klyroo-tools.theme.css` (see `Klyroo.UI.Tailwind.targets`). That property belongs to Klyroo.Table: another package adds a `KlyrooTailwindTheme` item
  with the name of its file in `obj/klyroo/`, as `Klyroo.Form.targets` does. A precompiled stylesheet, for apps without Tailwind, is loaded after `klyroo.css`.
- **Version lockstep.** Import `build/ExactProjectReferences.targets` in the csproj: the nuspec then depends on `[x.y.z]` of Klyroo.UI and of the other Klyroo packages, not on a minimum.
  Give the `Klyroo.UI` reference `PrivateAssets="contentfiles;analyzers"` so its build assets still flow to the app. `build/verify-package.mjs` checks both.

## Images

`KlyImage` and the provider abstraction (`IKlyImageProvider`, `KlyImageSettings`, in `src/Klyroo.UI/Images`) live in the library. Components that show a
picture render a `KlyImage` and expose `ImageOptions`; never write an `img` by hand. `src/Klyroo.UI.Images` holds the CDN providers
(read the vendor's documentation, cite its page in the XML comment, and test against the examples of that page) and `src/Klyroo.UI.Images.Local` the
endpoint, whose limits are part of its security: a new parameter must be clamped, snapped or rejected in `KlyImageRequestParser` with a test. Both
packages share the version of `build/Version.props` and are packed by CI and the release workflow.

## AI tooling

The MCP server, `llms.txt` and the docs bundle live in klyroo-stack (`src/Klyroo.Stack.Mcp` and `build/Klyroo.Stack.DocsBundle`).
The bundle is generated from the docs catalog, the XML documentation and the themes of this library, the example sources and the
guide pages. Nothing generated is committed, except the component reference of the agent skill in `skills/klyroo-ui`. So:

- A new component needs nothing extra beyond its catalog entry and examples in klyroo-stack: the bundle, the tools and `llms.txt`
  pick it up on the next build.
- After changing components or the catalog, refresh `skills/klyroo-ui/references/components.md` with
  `dotnet run --project build/Klyroo.Stack.DocsBundle -- --skill-reference` from klyroo-stack; a test there fails while it is stale.
- The component pages of the documentation site (`docs/components.md`, `docs/components/*.md` and the generated groups of `docs/site.yml`) are generated
  from the same bundle. After changing components, examples or the catalog, refresh them with
  `dotnet run --project build/Klyroo.Stack.DocsBundle -- --component-pages` from klyroo-stack; a test there fails while they are stale.
- Document parameters with XML comments: they are the descriptions the tools return, and `docs/api-reference.md` is generated
  from them.

## Project templates

`templates/<name>/` is a complete repository: it becomes a GitHub template repository, so it has its own README, LICENSE, `.gitignore`,
`global.json`, `Directory.Packages.props` (Klyroo.UI pinned to the version of `build/Version.props`), solution, CI workflow, VS Code tasks and a
`rename.cs` (a file-based app: `dotnet run rename.cs MyApp`). A template never has a `Directory.Build.props` or `.targets`: the settings
live in each project file, like the output of `dotnet new`, and it refers to the `Klyroo.UI` package.

- Inside this repository, `templates/Directory.Build.props` and `templates/Directory.Build.targets` (the only ones, shared by every template) stop the
  repository's own props from leaking in and swap the package for the source of the library: a PackageReference to `Klyroo.UI` becomes a
  ProjectReference and the build features (fonts, icons, Tailwind) are imported from `src/Klyroo.UI/buildTransitive`. So
  `dotnet build templates/starter/src/Starter.Web` builds against your working tree. The web projects are in `Klyroo.UI.slnx`; the MAUI heads are not
  (they need workloads). A PackageReference to `Klyroo.Table` or `Klyroo.Query` (the Dashboard template) becomes a ProjectReference to the sibling clone.
- `node build/export-template.mjs <name> <out-dir>` copies a template (without bin and obj), runs `git init` and makes one commit. It rewrites nothing.
- `node build/verify-templates.mjs [name]` is the check of what a user gets: every template is exported to a clean temporary folder, built in
  Release with warnings as errors against the packed library, run (the page answers, its stylesheet holds a utility only the template uses, it
  works below a path base), and a second export is renamed with `rename.cs` and built. It needs the network.
- `verify-templates` does not build the MAUI heads because it has no workloads. Build a head from the source of the library with the MAUI
  workload installed.
- The browser check of `verify-templates` publishes the web project and runs the browser class of the template (`browserClass` in the script: `TemplateTests` for the Starter, `DashboardTemplateTests` for the Dashboard, `LandingTemplateTests` for the Landing, `DocsTemplateTests` for the Docs, `SaasTemplateTests` for the SaaS, `PortfolioTemplateTests` for the Portfolio, `ChangelogTemplateTests` for the Changelog, which runs with the sample releases, `Changelog:Source=File`: no network, `ChatTemplateTests` for the Chat, `EditorTemplateTests` for the Editor) against the published folder in
  Production (it needs Chromium for Playwright; `--no-browser` skips it).
- `templates/_shared/Content` is not a template: it is the reference copy of the Markdown content code (Markdig and YamlDotNet: front matter, navigation, search index,
  highlighting, sanitizing) that every content template (Docs and Changelog, then SaaS and Portfolio) carries in its own `src/<Project>/Content` folder, so each stays a
  complete repository. Folders that start with an underscore are skipped as templates (`export-template.mjs` refuses them, `verify-templates.mjs` only requires
  the other folders to be in its list). Change shared code in the reference, copy the folder over each template's `Content` (`cp templates/_shared/Content/*.cs
  templates/<name>/src/<Project>/Content/`), and run `dotnet test --project tests/Klyroo.Templates.Tests`: its unit tests compile the reference, and
  `TemplateCopyTests` fails when a copy has a file that differs, is missing or is extra. The reference must not contain a template name (`rename.cs` would rewrite it in the copy).
- A template sets `PathBase` support in `Program.cs` and `App.razor` (see the Starter or the Landing) so its live demo can run below `/templates/<name>/demo/`.

### Live demos in the docs deployment

The docs host of klyroo-stack runs every available template as a child process and proxies `/templates/<name>/demo/` to it. A template
is expected to honour the `PathBase` setting and to write `<base href="{PathBase}/">` in its pages: the host uses that line to tell its
demo from another program on the port. The settings and the guarantees of the host are documented in klyroo-stack.

Tests of the shared content code and of the copies: `tests/Klyroo.Templates.Tests`.

## Documentation site

There are two sites. The component site, its component pages and its live examples live in the klyroo-stack repository (`site/`), which references this repository by relative path.

The Markdown documentation (`README.md` and the pages of `docs/`) is published as a site at https://ui.klyroo.xyz/ by `.github/workflows/docs.yml`, on every push to `main` that touches them. The site reads the files as they are (the title of a page is its first heading), so edit the Markdown. What the Markdown cannot say is in `docs/site.yml`: the title and tagline of the home page, the install command, the NuGet packages linked from the header, the order and grouping of the pages and the accent color. The site itself is built from the klyroo-stack repository (`docs-site/`, whose README lists every setting).

A few rules keep the README and the site in agreement:

- The site does not render raw HTML, so write plain Markdown.
- The home page reads the `Features` list, the `Packages` table and the `Klyroo ecosystem` table of the README: keep their headings and their shape.
- A line made only of linked images (the badges, the screenshot, the contributors) is shown on GitHub and left out of the site, which has its own header and demonstration.
- Images use absolute `https://` addresses, and an image stored in the repository is linked through `https://raw.githubusercontent.com/...`: the site does not serve files from the repository.

Preview it from the folder that holds this repository, `klyroo-stack` and `klyroo-ui`:

```bash
dotnet run -c Release --project klyroo-stack/docs-site/Klyroo.Docs.Site -- --repo klyroo-ui   # http://localhost:5000/
```

The build of the site stops on a link, an anchor or a file that leads nowhere, so a link to another page of `docs/` or to a file of the repository has to be right.

## Done means

- The component renders and behaves in all four modes, with XML documentation on every public member, a docs entry and live examples in klyroo-stack.
- `dotnet build` has no warnings and all unit tests pass; the family's E2E tests in klyroo-stack pass (Chromium at least), and so do the browser tests of a template you changed (`tests/Klyroo.UI.E2E`).
- Generated assets are rebuilt and committed.

## Workflow

1. **Discuss first** for anything larger than a bug fix: open an issue (or comment on an existing one) so the design is agreed before you write code.
2. **Fork and branch** from `main`. Name the branch after the change: `feat/<short-topic>`, `fix/<short-topic>`, `docs/<short-topic>`, `refactor/...`, `test/...`, `ci/...` or `chore/...`.
3. **Commit** with [Conventional Commits](https://www.conventionalcommits.org/):

   ```text
   <type>(<optional scope>): <summary in the imperative, lower case, no period>

   <body: what and why, wrapped at 100 columns>

   BREAKING CHANGE: <what breaks and how to migrate>   # only when it applies
   ```

   Types: `feat`, `fix`, `docs`, `refactor`, `perf`, `test`, `build`, `ci`, `chore`. A `!` after the type (`feat!:`) or a `BREAKING CHANGE:` footer marks a breaking change.
4. **Open a pull request** against `main` and fill in the template. A draft pull request is a good way to ask for early feedback on a direction.

## What a pull request needs

- **One concern per pull request.** Unrelated refactors or reformatting go in their own pull request.
- **Tests.** A bug fix comes with a test that fails without it; a feature comes with tests of its public behavior. Never delete or disable a test to make a build pass: fix the cause, or explain in the pull request why the test was wrong.
- **Public API.** Every public type and member has XML documentation. A change to a public API, a CSS token or a behavior is called out in the pull request; a breaking one needs a `BREAKING CHANGE:` footer and an entry in `CHANGELOG.md`.
- **Documentation.** Update `README.md` and `docs/` when behavior or usage changes, and the docs catalog and examples in klyroo-stack for a component. Examples must compile against the real API: never document an API that does not exist.
- **Changelog.** Add a line under `## [Unreleased]` in `CHANGELOG.md` for any user-visible change.
- **Generated assets.** `npm run build` leaves no change behind, and the component pages and the skill reference are refreshed after a change to components or the catalog (see [AI tooling](#ai-tooling)).
- **CI is green**: restore, build, tests, JavaScript tests and packaging, and the `MAUI` workflow for a change to `src/Klyroo.UI.Maui`.

## Review

A maintainer reviews every pull request. Expect questions about the public API, render modes (Static SSR, Interactive Server, WebAssembly, MAUI Blazor Hybrid), accessibility, the JS/.NET protocol and NativeAOT compatibility: they are the places where a change that works in one app can break another. A pull request is merged once a maintainer has approved it and CI is green; it is squash-merged, so its title must be a valid Conventional Commit. If a review asks for changes, push new commits to the same branch rather than force-pushing, so the reviewer can see what changed since their last pass.

## Versioning and releases

Versions follow [Semantic Versioning](https://semver.org). While below 1.0 a minor version (0.2.0) may contain breaking
changes and a patch (0.1.1) only fixes; prereleases carry a suffix (`0.2.0-beta.1`). The version lives in one place,
`VersionPrefix` and `VersionSuffix` in `build/Version.props`, which `Directory.Build.props` imports for every project (an empty suffix is a stable release). A project must not import `build/Version.props` itself: a second import raises MSB4011.
[Versioning and migration](https://github.com/Klyroo/klyroo-stack/blob/main/docs/versioning.md) has the full policy: what the promise covers and how an API is removed. Packing compares the public API with the last release (`Directory.Build.targets`) and fails on a break: after a release, set `PackageValidationBaselineVersion` to it.

Maintainers cut a release this way:

1. Make sure `main` is green: build, unit tests, and `npm run build` leaves the generated assets unchanged.
2. In `CHANGELOG.md`, move the `[Unreleased]` content into a `## [X.Y.Z] - YYYY-MM-DD` section (Added, Changed, Fixed,
   Removed) and leave a fresh empty `## [Unreleased]` above it.
3. Set `VersionPrefix` / `VersionSuffix` in `build/Version.props` to the release version. `build/prepare-release.sh X.Y.Z` of klyroo-stack does it
   in every repository at once. Then replace the old version in the documentation and the templates: `git grep -F <old version>` finds it.
4. Run the packaging check locally: `node build/verify-package.mjs`. It packs in Release, checks the `.nupkg` and `.snupkg`
   contents, and builds a throwaway Blazor Web App against the package in both CSS modes. It restores from the local NuGet
   cache; add `--online` if framework packages are missing from it. `--packages <folder>` checks packages that were already
   packed (`dotnet pack -c Release -o <folder>`) instead of packing again, which is what the `verify-package` job of the
   release workflow does on the packages it is about to publish: that job is required, so `publish` waits for it.
5. Commit (`Release X.Y.Z`) and push `main`. The thirteen Klyroo repositories release together with the same version, so do
   steps 2, 3 and 5 in each of them, then run `build/tag-release.sh` from klyroo-stack: it checks that every repository is
   clean, on an up-to-date `main`, at that version and with a changelog section for it, and `--tag` creates the `vX.Y.Z`
   tags without pushing them. Push the tags it lists.
6. The `Release` workflow (`.github/workflows/release.yml`, run by a `v*` tag, or by hand as a dry run by default) waits
   for the same tag in the sibling repositories and builds them at that tag, checks that the tag equals the package version,
   rebuilds, tests and runs the packaging check. It does not check that the tagged commit is on `main` (`tag-release.sh`
   does) and only warns when the changelog has no section for the version. A separate `publish` job then pushes the `.nupkg` files that `dotnet pack` produced (Klyroo.UI,
   Klyroo.UI.Tokens, Klyroo.UI.Images, Klyroo.UI.Images.Local and Klyroo.UI.Server, all with the same version) to nuget.org through NuGet Trusted
   Publishing, and creates the GitHub Release from the changelog section. The job runs in the `nuget` environment: create it in the
   repository settings, with required reviewers if every release should be approved by hand.

## Issues

- **Bug**: use the bug template, with the package version, the render mode or platform, and a minimal reproduction.
- **Feature**: use the feature template and describe the problem before the solution.
- **Documentation**: use the documentation template, with the address of the page and what is wrong or missing.
- **Security**: never in a public issue; follow [SECURITY.md](./SECURITY.md).
- **Question**: ask on [Discord](https://klyroo.xyz/discord/) for a quick answer, or in [GitHub Discussions](https://github.com/Klyroo/klyroo-ui/discussions) when the answer should stay findable.

## Recognition

Once your first pull request is merged, your name appears in the [contributor graph](https://github.com/Klyroo/klyroo-ui/graphs/contributors) of the repository, and in the contributors image of the README the next time contrib.rocks refreshes it.

By contributing you agree that your contribution is licensed under the [MIT License](./LICENSE) and that you follow the [Code of Conduct](./CODE_OF_CONDUCT.md).
