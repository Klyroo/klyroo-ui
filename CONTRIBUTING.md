# Adding components to klyroo-ui

klyroo-ui follows Nuxt UI's catalog and API where it makes sense, adapted to Blazor and to its render modes.
Reference for a component's features: `https://ui.nuxt.com/raw/docs/components/<slug>.md`.
This file is the checklist for adding or changing a component.

## Set up

- The .NET 10 SDK (`global.json` rolls forward to a newer SDK).
- Node.js and `npm ci`, only to rebuild the generated assets (icons, theme classes, `klyroo.css`, JS bundles) with `npm run build`.
- Clones of `klyroo-query` and `klyroo-stack` next to this repository: the test projects reference them by relative path.

  ```bash
  mkdir klyroo && cd klyroo
  for r in ui query stack; do git clone https://github.com/klyroo/klyroo-$r.git; done
  ```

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
| Slot overrides | `<Name>Ui` record implementing `ISlotOverrides`, in the component folder |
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

## Sister packages

The libraries that build on Klyroo.UI (tables, forms, dashboards and the others of the family) live in their own repositories and
follow the rules above. Two rules apply to every one of them:

- **Tailwind only.** A sister package ships no precompiled stylesheet. A second sheet loaded after `klyroo.css` repeats base utilities (`flex-col`, `px-6`...) in its own
  `@layer utilities`, so later rules beat the `lg:` and `dark:` variants of `klyroo.css`, and no load order is safe. The package ships a theme file (only an `@source inline(...)`)
  that its `buildTransitive` targets copy to `obj/klyroo/`. They set `KlyrooToolsPresent` to `true`, which makes the Tailwind entry generated by `KlyrooTailwind=true`
  import `obj/klyroo/klyroo-tools.theme.css` (see `Klyroo.UI.Tailwind.targets`).
- **Version lockstep.** Import `build/ExactProjectReferences.targets` in the csproj: the nuspec then depends on `[x.y.z]` of Klyroo.UI and of the other Klyroo packages, not on a minimum.
  Give the `Klyroo.UI` reference `PrivateAssets="contentfiles;analyzers"` so its build assets still flow to the app. `build/verify-package.mjs` checks both.

## Documentation site

The documentation site, its component pages and its live examples live in the klyroo-stack repository (`site/`), which
references this repository by relative path: clone the two next to each other. Generated files (`src/Klyroo.UI/wwwroot` and
`src/Klyroo.UI/styles/generated`) are committed. `GeneratedAssetsTests` fails when a theme class is missing from `klyroo.css`,
so run `npm run build` after changing a theme and commit the result.

The Markdown documentation (`README.md` and `docs/`) has its own site at https://ui.klyroo.xyz/, published by `.github/workflows/docs.yml`. The site reads the files as they are, and `docs/site.yml` holds what the Markdown cannot say: the title and tagline of the home page, the install command, the NuGet packages linked from the header, the order and grouping of the pages and the accent color. It is built from the klyroo-stack repository (`docs-site/`, whose README lists every setting). Preview it from the folder that holds this repository, `klyroo-stack` and `klyroo-ui`:

```bash
dotnet run -c Release --project klyroo-stack/docs-site/Klyroo.Docs.Site -- --repo klyroo-ui   # http://localhost:5000/
```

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
`rename.cs` (a .NET 10 file-based app: `dotnet run rename.cs MyApp`). A template never has a `Directory.Build.props` or `.targets`: the settings
live in each project file, like the output of `dotnet new`, and it refers to the `Klyroo.UI` package.

- Inside this repository, `templates/Directory.Build.props` and `templates/Directory.Build.targets` (the only ones, shared by every template) stop the
  repository's own props from leaking in and swap the package for the source of the library: a PackageReference to `Klyroo.UI` becomes a
  ProjectReference and the build features (fonts, icons, Tailwind) are imported from `src/Klyroo.UI/buildTransitive`. So
  `dotnet build templates/starter/src/Starter.Web` builds against your working tree. The web projects are in `Klyroo.UI.slnx`; the MAUI heads are not
  (they need workloads).
- `node build/export-template.mjs <name> <out-dir>` copies a template (without bin and obj), runs `git init` and makes one commit. It rewrites nothing.
- `node build/verify-templates.mjs [name]` is the check of what a user gets: every template is exported to a clean temporary folder, built in
  Release with warnings as errors against the packed library, run (the page answers, its stylesheet holds a utility only the template uses, it
  works below a path base), and a second export is renamed with `rename.cs` and built. It needs the network.
- `verify-templates` does not build the MAUI heads because it has no workloads. Build a head from the source of the library with the MAUI
  workload installed.
- The browser check of `verify-templates` publishes the web project and runs the browser class of the template (`browserClass` in the script: `TemplateTests` for the Starter, `LandingTemplateTests` for the Landing, `DocsTemplateTests` for the Docs, `SaasTemplateTests` for the SaaS, `PortfolioTemplateTests` for the Portfolio, `ChangelogTemplateTests` for the Changelog, which runs with the sample releases, `Changelog:Source=File`: no network) against the published folder in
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

## Commands

```bash
export DOTNET_ROOT=$HOME/.dotnet PATH=$HOME/.dotnet:$PATH DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1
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
```

The component end-to-end tests and the MCP tools are tested in klyroo-stack.

### Browser tests of the templates

`tests/Klyroo.UI.E2E` starts each template of `templates/` as a real app on a free port, waits until it answers, and drives it with Playwright: the same
scenarios the templates were verified with (the pages, the forms, the data list, the editor, the chat, accessibility with axe, a path base, no horizontal
scroll, no failed request, no console error). Building the project builds the nine web projects first, and the tests start them with `dotnet run --no-build` in
Development. Two scenarios are about what a deployed app does (the WebAssembly hand-off of the Starter, the 503 page of a Changelog that has no releases to show):
they run the output of `dotnet publish` in Production, made once per run in a temporary folder.

Playwright needs a browser. In CI and on a machine with PowerShell:

```bash
dotnet build tests/Klyroo.UI.E2E -c Release
pwsh tests/Klyroo.UI.E2E/bin/Release/net10.0/playwright.ps1 install --with-deps chromium
dotnet test --project tests/Klyroo.UI.E2E -c Release --no-build
```

Without PowerShell, point the tests at a browser that is already installed: `KLYROO_BROWSER_EXECUTABLE=/usr/bin/google-chrome` (any Chromium-based browser) or
`KLYROO_BROWSER_CHANNEL=chrome`. `KLYROO_BROWSER` picks `chromium` (default), `firefox` or `webkit`. A class runs on its own with `-- --filter-class Klyroo.UI.E2E.LandingTemplateTests`.
The whole run takes about ten minutes. `build/verify-templates.mjs` runs the same classes against the published output of an exported template, through
`KLYROO_TEMPLATE_PUBLISHED` and `KLYROO_TEMPLATE_ASSEMBLY`.

The project is in `Klyroo.UI.slnx`, but a plain `dotnet test Klyroo.UI.slnx` would run it too, so the CI workflow leaves it out of the quick run
(`--filter-not-namespace Klyroo.UI.E2E`) and runs it in a job of its own, on every push to `main` and by hand (Actions, Run workflow); a pull request does not wait for it.
The checks of a template are compiled by klyroo-stack too (`tests/Klyroo.Stack.E2E`), which runs them against the live demo of the template behind the docs host.

`GeneratedAssetsTests` fails when a theme class is missing from `klyroo.css` (typo, invalid Tailwind syntax) or
`npm run build` was not run.

## Done means

- The component renders and behaves in all four modes, with XML documentation on every public member, a docs entry and live examples in klyroo-stack.
- `dotnet build` has no warnings and all unit tests pass; the family's E2E tests in klyroo-stack pass (Chromium at least), and so do the browser tests of a template you changed (`tests/Klyroo.UI.E2E`).
- Generated assets are rebuilt and committed.

## Cutting a release

Versions follow [Semantic Versioning](https://semver.org). While below 1.0 a minor version (0.2.0) may contain breaking
changes and a patch (0.1.1) only fixes; prereleases carry a suffix (`0.2.0-beta.1`). The version lives in one place,
`VersionPrefix` and `VersionSuffix` in `build/Version.props`, which `Directory.Build.props` imports for every project (an empty suffix is a stable release). A project must not import `build/Version.props` itself: a second import raises MSB4011.

1. Make sure `main` is green: build, unit tests, and `npm run build` leaves the generated assets unchanged.
2. In `CHANGELOG.md`, move the `[Unreleased]` content into a `## [X.Y.Z] - YYYY-MM-DD` section (Added, Changed, Fixed,
   Removed) and leave a fresh empty `## [Unreleased]` above it.
3. Set `VersionPrefix` / `VersionSuffix` in `build/Version.props` to the release version.
4. Run the packaging check locally: `node build/verify-package.mjs`. It packs in Release, checks the `.nupkg` and `.snupkg`
   contents, and builds a throwaway Blazor Web App against the package in both CSS modes. It restores from the local NuGet
   cache; add `--online` if framework packages are missing from it. `--packages <folder>` checks packages that were already
   packed (`dotnet pack -c Release -o <folder>`) instead of packing again, which is what the `verify-package` job of the
   release workflow does on the packages it is about to publish: that job is required, so `publish` waits for it.
5. Commit (`Release X.Y.Z`) and push `main`. The nine Klyroo repositories release together with the same version, so do
   steps 2, 3 and 5 in each of them, then run `build/tag-release.sh` from klyroo-stack: it checks that every repository is
   clean, on an up-to-date `main`, at that version and with a changelog section for it, and `--tag` creates the `vX.Y.Z`
   tags without pushing them. Push the tags it lists.
6. The `Release` workflow (`.github/workflows/release.yml`, run by a `v*` tag, or by hand as a dry run by default) waits
   for the same tag in the sibling repositories and builds them at that tag, checks that the tag equals the package version,
   rebuilds, tests and runs the packaging check. It does not check that the tagged commit is on `main` (`tag-release.sh`
   does) and only warns when the changelog has no section for the version. A separate `publish` job then pushes the `.nupkg` files that `dotnet pack` produced (Klyroo.UI,
   Klyroo.UI.Images, Klyroo.UI.Images.Local and Klyroo.UI.Server, all with the same version) to nuget.org through NuGet Trusted
   Publishing, and creates the GitHub Release from the changelog section. The job runs in the `nuget` environment: create it in the
   repository settings, with required reviewers if every release should be approved by hand.
