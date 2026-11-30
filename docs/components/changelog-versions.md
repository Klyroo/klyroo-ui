# ChangelogVersions

The timeline that joins changelog versions with a line.

[Run the examples](https://klyroo.xyz/components/changelog-versions) with their full state on klyroo.xyz.

## Examples

### Timeline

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

### `KlyChangelogVersions`

Timeline of KlyChangelogVersion entries.

#### Parameters

| Name | Type | Description |
| :--- | :--- | :--- |
| `Class` | `string` | Classes added to the root element, merged last so they win over the theme. |
| `Ui` | `ChangelogVersionsUi` | Per-instance class overrides of the slots of the timeline, see ChangelogVersionsUi . |

#### Slots

| Name | Type | Description |
| :--- | :--- | :--- |
| `ChildContent` | `RenderFragment` | The KlyChangelogVersion entries, newest first. |

#### Ui slots

`Ui` takes a `ChangelogVersionsUi` with one class string per slot, merged after the theme.

| Slot | Styles |
| :--- | :--- |
| `Root` | Classes merged into the root slot of KlyChangelogVersions , after the theme and the app configuration. |
