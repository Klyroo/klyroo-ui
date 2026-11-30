# ChangelogVersion

One release: version, date, badge, rich description and authors, with a timeline indicator.

[Run the examples](https://klyroo.xyz/components/changelog-version) with their full state on klyroo.xyz.

## Examples

### Versions

```razor demo="ChangelogVersionsExample"
<div class="w-full max-w-2xl">
    <KlyChangelogVersions>
        <KlyChangelogVersion Title="v1.2.0" Badge="Latest" Date="@(new DateTimeOffset(2026, 11, 18, 0, 0, 0, TimeSpan.Zero))" Href="/docs"
                            Description="Marketing components and a faster theme resolver."
                            Authors="@(new[] { new KlyPostAuthor("Ada Lovelace"), new KlyPostAuthor("Grace Hopper") })">
            <ul>
                <li>Added <code>KlyPricingPlans</code>, <code>KlyPricingTable</code> and <code>KlyAuthForm</code>.</li>
                <li>Theme resolution is cached per variant selection.</li>
            </ul>
        </KlyChangelogVersion>
        <KlyChangelogVersion Title="v1.1.0" Date="@(new DateTimeOffset(2026, 10, 20, 0, 0, 0, TimeSpan.Zero))" Description="Pickers and a color picker.">
            <p>Calendar, time and color inputs now post in static rendering.</p>
            <p>See the <a href="/docs">migration notes</a> if you customized the date field.</p>
        </KlyChangelogVersion>
        <KlyChangelogVersion Title="v1.0.0" Date="@(new DateTimeOffset(2026, 9, 30, 0, 0, 0, TimeSpan.Zero))" Badge="Stable" Description="General availability.">
            <p>The first stable release, in all four render modes.</p>
        </KlyChangelogVersion>
    </KlyChangelogVersions>
</div>
```

## API

### `KlyChangelogVersion`

One entry of a changelog: version, date, description, authors and image, on a timeline.

#### Parameters

| Name | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `Authors` | `IReadOnlyList<KlyPostAuthor>` |  | The people behind the version, as KlyPostAuthor items. |
| `Badge` | `string` |  | Text of a badge next to the title, such as "Latest". |
| `BadgeColor` | `KlyColor` | `"primary"` | Semantic color of the badge. Values: `primary`, `secondary`, `success`, `info`, `warning`, `error`, `neutral`. |
| `Class` | `string` |  | Classes added to the root element, merged last so they win over the theme. |
| `Color` | `KlyColor` | `"primary"` | Semantic color of the changelog version: a built-in KlyColor or the name of a color you defined. When not set, Color applies, else the default of the component. Values: `primary`, `secondary`, `success`, `info`, `warning`, `error`, `neutral`. |
| `Culture` | `CultureInfo` |  | The culture of the date. By default the format culture of the locale in effect (the regional current culture when it has the same language), so the prerender and a WebAssembly render agree as long as they pick the same locale. |
| `Date` | `DateTimeOffset?` |  | Release date, shown in the format culture of the locale in effect (the regional current culture when it has the same language), or in Culture in a time element. |
| `DateFormat` | `string` |  |  |
| `Description` | `string` |  | Text of the version, shown under its title. |
| `HeadingLevel` | `int` | `3` | Level of the title heading: 3 by default, for versions under a level 2 heading. |
| `Href` | `string` |  | Links the title. Unlike a blog post the card is not stretched, so the rich content keeps its own links. |
| `Image` | `string` |  | Address of an image shown under the description. |
| `ImageAlt` | `string` |  | Alternative text of the image. Leave it empty when the image is decorative. |
| `ImageOptions` | `KlyImageOptions` |  |  |
| `Indicator` | `bool` | `true` | Shows the dot and the line that join the versions of a KlyChangelogVersions . |
| `Target` | `KlyLinkTarget?` |  | The target attribute of the link of the version, such as Blank . It applies when Href is set. |
| `Title` | `string` |  | Version number or release name. |
| `Ui` | `ChangelogVersionUi` |  | Per-instance class overrides of the slots of the changelog version, see ChangelogVersionUi . They are merged after the theme and the Class parameter wins on the root slot. |

#### Slots

| Name | Type | Description |
| :--- | :--- | :--- |
| `Actions` | `RenderFragment` | Buttons or links shown under the content of the version. |
| `Footer` | `RenderFragment` | Content shown at the bottom of the version. |
| `ChildContent` | `RenderFragment` | Rich description: paragraphs, lists, links. |

#### Ui slots

`Ui` takes a `ChangelogVersionUi` with one class string per slot, merged after the theme.

| Slot | Styles |
| :--- | :--- |
| `Root` | Classes merged into the root slot of KlyChangelogVersion , after the theme and the app configuration. |
| `Indicator` | Classes merged into the indicator slot of KlyChangelogVersion , after the theme and the app configuration. |
| `Container` | Classes merged into the container slot of KlyChangelogVersion , after the theme and the app configuration. |
| `Header` | Classes merged into the header slot of KlyChangelogVersion , after the theme and the app configuration. |
| `Meta` | Classes merged into the meta slot of KlyChangelogVersion , after the theme and the app configuration. |
| `Date` | Classes merged into the date slot of KlyChangelogVersion , after the theme and the app configuration. |
| `Badge` | Classes merged into the badge slot of KlyChangelogVersion , after the theme and the app configuration. |
| `Title` | Classes merged into the title slot of KlyChangelogVersion , after the theme and the app configuration. |
| `Link` | Classes merged into the link slot of KlyChangelogVersion , after the theme and the app configuration. |
| `Description` | Classes merged into the description slot of KlyChangelogVersion , after the theme and the app configuration. |
| `Image` | Classes merged into the image slot of KlyChangelogVersion , after the theme and the app configuration. |
| `ImageElement` | Classes merged into the imageElement slot of KlyChangelogVersion , after the theme and the app configuration. |
| `Body` | Classes merged into the body slot of KlyChangelogVersion , after the theme and the app configuration. |
| `Authors` | Classes merged into the authors slot of KlyChangelogVersion , after the theme and the app configuration. |
| `Actions` | Classes merged into the actions slot of KlyChangelogVersion , after the theme and the app configuration. |
| `Footer` | Classes merged into the footer slot of KlyChangelogVersion , after the theme and the app configuration. |
