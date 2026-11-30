# ThemeStyle

Delivers the palettes configured in AddKlyrooUi to the page: the color variables and the rule of every extra semantic color.

[Run the examples](https://klyroo.xyz/components/theme-style) with their full state on klyroo.xyz.

## Examples

### Palettes, live

Normally KlyThemeStyle goes in &lt;head> without parameters and renders nothing while the colors are the defaults. Here Colors and Scope preview a palette inside one block, in light and dark mode.

```razor demo="ThemeStyleExample"
@* A live preview: the palettes are rendered by KlyThemeStyle into a scope, so only this block changes color.
   In your app the same options go in AddKlyrooUi and KlyThemeStyle sits in <head> without parameters.
   Choosing a palette needs interactivity: in static rendering the buttons stay disabled on Indigo. *@
<div id="palette-demo" data-testid="palette-demo" class="flex w-full max-w-xl flex-col gap-5">
    <KlyThemeStyle Colors="_colors" Scope="#palette-demo" />

    <div role="group" aria-label="Primary palette" class="flex flex-wrap gap-2">
        @foreach (var palette in _palettes)
        {
            var current = palette;
            <KlyButton Label="@current.Name" Size="KlySize.Sm" Color="KlyColor.Neutral"
                      Variant="@(current == _primary ? ButtonVariant.Solid : ButtonVariant.Outline)"
                      aria-pressed="@(current == _primary ? "true" : "false")"
                      data-testid="@($"palette-{current.Name}")"
                      OnClick="@(() => Select(current))" />
        }
    </div>

    <div class="flex flex-wrap items-center gap-3">
        <KlyButton Label="Primary" data-testid="palette-primary" />
        <KlyButton Label="Soft" Variant="ButtonVariant.Soft" />
        <KlyButton Label="Outline" Variant="ButtonVariant.Outline" />
        <KlyBadge Label="Primary" Variant="KlyVariant.Subtle" />
        <KlyBadge Label="tertiary" Color="@("tertiary")" Variant="KlyVariant.Solid" data-testid="palette-tertiary" />
    </div>
</div>

@code {
    private static readonly KlyPalette[] _palettes = [KlyPalette.Indigo, KlyPalette.Emerald, KlyPalette.Rose, KlyPalette.Amber, KlyPalette.Sky];

    private KlyPalette _primary = KlyPalette.Indigo;
    private KlyColorOptions _colors = Build(KlyPalette.Indigo);

    // Like AddKlyrooUi(o => { o.Colors.Primary = ...; o.Colors.Add("tertiary", ...); }), built per choice because options freeze.
    private static KlyColorOptions Build(KlyPalette primary)
    {
        var colors = new KlyColorOptions { Primary = primary };
        colors.Add("tertiary", primary == KlyPalette.Rose ? KlyPalette.Violet : KlyPalette.Rose);
        return colors;
    }

    private void Select(KlyPalette palette)
    {
        _primary = palette;
        _colors = Build(palette);
    }
}
```

## API

### `KlyThemeStyle`

Place in &lt;head> , next to KlyColorModeScript and before your own stylesheet. Renders one &lt;style> with the :root and .dark variables of the palettes configured in AddKlyrooUi(o => o.Colors...) , and a [data-color] rule for every extra semantic color, so Color="@("tertiary")" works without hand-written CSS. It renders nothing when the colors are the defaults, which klyroo.css already contains.

#### Parameters

| Name | Type | Description |
| :--- | :--- | :--- |
| `Colors` | `KlyColorOptions` | Colors to render instead of the ones of AddKlyrooUi , for a preview. They become read-only. Components only follow them under Scope . |
| `Nonce` | `string` | Nonce for a Content-Security-Policy that forbids inline styles without one. |
| `Scope` | `string` | A simple selector ( #preview , .demo ) that receives the variables instead of :root : the elements inside it get these colors, in light and dark mode. Every token is written for the scope, even with the default colors, so the preview looks the same inside a page that configured other colors. |
