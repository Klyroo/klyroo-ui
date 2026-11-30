# Icons

Every icon of the Lucide set, with the code to use it, and how to reach the other Iconify collections.

## How an icon is named

`KlyIcon`, and every parameter that takes an icon (`Icon`, `LeadingIcon`, the icons of the items), accepts three forms:

- A bare name is a Lucide icon: `search`, `chevron-down`.
- The Iconify form has the collection first: `lucide:search`, `ph:house`.
- The prefixed form joins them with dashes: `i-lucide-search`, `i-ph-house`.

```razor
<KlyIcon Name="search" />
<KlyIcon Name="ph:house" Size="KlySize.Lg" />
<KlyButton Label="Open" LeadingIcon="@KlyIcons.Named("i-lucide-folder-open")" />
```

The build scans your `.razor`, `.cshtml` and `.cs` files for icon names written as literals, downloads the ones the library does not embed from the Iconify API,
and compiles them into your assembly. Nothing is requested when the page runs. The [guides](guides.md#use-and-replace-icons) cover icons of your own, the
icons that components draw, and how to replace them.

## Lucide gallery

Search by name, pick an icon and copy its code. An icon marked embedded is part of Klyroo.UI and needs no download at build time. Any other name of the set
works the same way: the build fetches it the first time your code uses it.

```text icons="icons/lucide.json"
The gallery of the Lucide icons is drawn on the documentation site, at https://ui.klyroo.xyz/icons/.
```

## Other collections

Every collection of Iconify works through its prefix: `ph:` for Phosphor, `mdi:` for Material Design Icons, `simple-icons:` for brand logos, and so on. Browse them
and find a name at [icones.js.org](https://icones.js.org/).
