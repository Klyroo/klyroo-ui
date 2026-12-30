# Spinner

A spinning icon for a short wait of unknown length, with an optional text.

## Examples

### Sizes, colors, text and icon

Each spinner is a status region: a screen reader says its text, or "Loading" in the language of the page. The icon stands still when the user prefers reduced motion.

```razor demo="SpinnerExample"
<div class="flex w-full max-w-md flex-col gap-6">
    <div class="flex items-center gap-6">
        <KlySpinner Size="KlySize.Xs" />
        <KlySpinner Size="KlySize.Sm" />
        <KlySpinner />
        <KlySpinner Size="KlySize.Lg" Color="KlyColor.Success" />
        <KlySpinner Size="KlySize.Xl" Color="KlyColor.Neutral" />
    </div>
    <KlySpinner Label="Loading the orders" />
    <KlySpinner Label="Syncing" Icon="i-lucide-refresh-cw" Size="KlySize.Sm" Color="KlyColor.Info" />
</div>
```

## API

### `KlySpinner`

Spinning icon for a short wait of unknown length, with an optional text. Prefer KlySkeleton when the shape of the content is known, KlyProgress when the progress is, and the Loading parameter of KlyButton for the action of a button.

#### Parameters

| Name | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `Class` | `string` |  | Classes added to the root element, merged last so they win over the theme. |
| `Color` | `KlyColor` | `"primary"` | Semantic color of the icon: a built-in KlyColor or the name of a color you defined. When not set, Color applies, else the default of the component. Values: `primary`, `secondary`, `success`, `info`, `warning`, `error`, `neutral`. |
| `Icon` | `string` |  | Icon that spins. Defaults to the Loading icon of the app, the one of loading buttons. |
| `Label` | `string` |  | Text shown next to the icon, such as "Loading the orders". Without it only the icon shows, and Loading is there for screen readers. |
| `Size` | `KlySize` | `KlySize.Md` | Size of the spinner, from Xs (16px) to Xl (40px). When not set, Size applies, else the default of the component. Values: `Xs`, `Sm`, `Md`, `Lg`, `Xl`. |
| `Ui` | `SpinnerUi` |  | Per-instance class overrides of the slots of the spinner, see SpinnerUi . They are merged after the theme and the Class parameter wins on the root slot. |

#### Ui slots

`Ui` takes a `SpinnerUi` with one class string per slot, merged after the theme.

| Slot | Styles |
| :--- | :--- |
| `Root` | Classes merged into the root slot of KlySpinner , after the theme and the app configuration. |
| `Icon` | Classes merged into the icon slot of KlySpinner , after the theme and the app configuration. |
| `Label` | Classes merged into the label slot of KlySpinner , after the theme and the app configuration. |
