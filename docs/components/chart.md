# Chart

A line, area, bar, scatter or donut chart drawn as SVG by the server, with a tooltip, a legend and a data table, on a category, time or number axis, with reference lines and bands.

## Examples

### Lines and areas

Hover a column, or focus a chart and use the arrow keys, Home and End. The values are announced as the focus moves.

```razor demo="ChartLineExample"
@* The chart is drawn by the server as SVG. Hover a column, or focus a chart and use the arrow keys, to see the values. *@
<div class="grid w-full gap-8 md:grid-cols-2">
    <div>
        <p class="mb-2 text-sm font-medium text-(--klyroo-text-highlighted)">Line, with points and a smooth curve</p>
        <KlyChart TItem="Visit" TIndex="string" Data="_data" Index="@(v => v.Month)" Categories="_categories" Points Curve="KlyChartCurve.Monotone"
                 XLabel="Month" YLabel="Visitors" Width="420" Height="260" data-testid="chart-line" />
    </div>
    <div>
        <p class="mb-2 text-sm font-medium text-(--klyroo-text-highlighted)">Stacked area</p>
        <KlyChart TItem="Visit" TIndex="string" Data="_data" Index="@(v => v.Month)" Categories="_categories" Type="KlyChartType.Area" Stacked
                 Width="420" Height="260" AriaLabel="Visitors by month, desktop and mobile stacked" data-testid="chart-area" />
    </div>
</div>

@code {
    private sealed record Visit(string Month, double Desktop, double Mobile);

    private static readonly Visit[] _data =
    [
        new("Jan", 186, 80), new("Feb", 305, 200), new("Mar", 237, 120),
        new("Apr", 73, 190), new("May", 209, 130), new("Jun", 214, 140),
    ];

    private static readonly KlyChartCategory<Visit>[] _categories =
    [
        new("desktop", v => v.Desktop) { Label = "Desktop" },
        new("mobile", v => v.Mobile) { Label = "Mobile" },
    ];
}
```

### Bars

Grouped, stacked and horizontal. The data table is behind a disclosure; by default it is visually hidden but still read by screen readers.

```razor demo="ChartBarExample"
@* Series differ by fill pattern as well as by color. The data table of the first chart is shown behind a disclosure. *@
<div class="grid w-full gap-8 md:grid-cols-2">
    <div>
        <p class="mb-2 text-sm font-medium text-(--klyroo-text-highlighted)">Grouped</p>
        <KlyChart TItem="Sale" TIndex="string" Data="_data" Index="@(s => s.Quarter)" Categories="_categories" Type="KlyChartType.Bar"
                 Format="Money" Table="KlyChartTable.Toggle" Width="420" Height="260" data-testid="chart-bar" />
    </div>
    <div>
        <p class="mb-2 text-sm font-medium text-(--klyroo-text-highlighted)">Stacked and horizontal</p>
        <KlyChart TItem="Sale" TIndex="string" Data="_data" Index="@(s => s.Quarter)" Categories="_categories" Type="KlyChartType.Bar"
                 Stacked Horizontal Format="Money" Width="420" Height="260" data-testid="chart-bar-horizontal" />
    </div>
</div>

@code {
    private static string Money(double value) => "$" + value.ToString("N0");

    private sealed record Sale(string Quarter, double Online, double Store);

    private static readonly Sale[] _data =
    [
        new("Q1", 4200, 3100), new("Q2", 5100, 2800), new("Q3", 4700, 3600), new("Q4", 6900, 4100),
    ];

    private static readonly KlyChartCategory<Sale>[] _categories =
    [
        new("online", s => s.Online) { Label = "Online" },
        new("store", s => s.Store) { Label = "Store", Color = KlyColor.Info },
    ];
}
```

### Donut

One slice per row, sized by the first category. Series differ by fill pattern as well as by color.

```razor demo="ChartDonutExample"
@* A donut has one slice per row, sized by the first category. The Center fragment sits over the hole. *@
<div class="w-full">
    <KlyChart TItem="Browser" TIndex="string" Data="_data" Index="@(b => b.Name)" Categories="_categories" Type="KlyChartType.Donut"
             Height="260" Thickness="36" data-testid="chart-donut">
        <Center>
            <span class="text-2xl font-semibold text-(--klyroo-text-highlighted)">@_data.Sum(b => b.Share)%</span>
            <span class="text-xs text-(--klyroo-text-muted)">of visits</span>
        </Center>
    </KlyChart>
</div>

@code {
    private sealed record Browser(string Name, double Share);

    private static readonly Browser[] _data =
    [
        new("Chrome", 54), new("Safari", 24), new("Firefox", 9), new("Edge", 8), new("Other", 5),
    ];

    private static readonly KlyChartCategory<Browser>[] _categories = [new("share", b => b.Share) { Label = "Share of visits" }];
}
```

### Funnel

Type=Funnel draws one bar per row, sized by the first category relative to the largest step, with the share of the previous step, as a list of steps.

```razor demo="ChartFunnelExample"
<div class="w-full max-w-lg">
    <KlyChart TItem="Step" TIndex="string" Type="KlyChartType.Funnel" Data="_steps" Index="@(s => s.Label)"
              Categories="@(new[] { new KlyChartCategory<Step>("count", s => s.Count) { Label = "Visitors" } })" Width="480" Height="260" />
</div>

@code {
    private sealed record Step(string Label, double Count);

    private static readonly Step[] _steps = [new("Visits", 1000), new("Signups", 240), new("Trials", 90), new("Paid", 36)];
}
```

### Time axis and reference lines

IndexScale=Time places each row at its DateTime, DateTimeOffset or DateOnly instead of an even slot, with ticks on whole minutes, hours, days, weeks, months or years labeled in the culture of the chart; Linear does the same with a numeric index. TimeGap breaks the line where two readings are farther apart than it. References draws a dashed line at a value or a band between two (KlyChartReference), and IndexReferences a line or a band on the index axis (KlyChartIndexReference): the axes stretch to include them, and the description read by a screen reader and the caption of the data table name them with their values.

```razor demo="ChartTimeExample"
@* The CPU of a server, read every 30 minutes, placed at its time (IndexScale Time): the readings missing between 11:00 and 12:30 leave a gap of their own width, and
   TimeGap breaks the line there. The ticks fall on whole hours, labeled in the culture of the chart. References draws the alert threshold as a dashed line and
   the normal range as a band, IndexReferences the deployment at 10:00; the chart names them for a screen reader after its description. *@
<div class="w-full" data-testid="chart-time">
    <KlyChart TItem="Reading" TIndex="DateTime" Data="_readings" Index="@(r => r.At)" Categories="_categories" Points
              IndexScale="KlyChartIndexScale.Time" TimeGap="TimeSpan.FromHours(1)" Format="@(v => $"{v:0}%")"
              References="_references" IndexReferences="_deployments" XLabel="Time" YLabel="CPU" Height="280" />
</div>

@code {
    private sealed record Reading(DateTime At, double Cpu);

    private static readonly DateTime Morning = new(2026, 3, 2, 8, 0, 0);

    // Every 30 minutes from 8:00 to 15:00, except 11:30 to 12:00: the agent was down.
    private static readonly Reading[] _readings =
    [
        .. Enumerable.Range(0, 15)
            .Where(i => i is not (7 or 8))
            .Select(i => new Reading(Morning.AddMinutes(30 * i), 35 + 20 * Math.Sin(i / 2.0) + (i == 4 ? 30 : 0))),
    ];

    private static readonly KlyChartCategory<Reading>[] _categories = [new("cpu", r => Math.Round(r.Cpu)) { Label = "CPU" }];

    private static readonly KlyChartReference[] _references =
    [
        new(80, "Alert") { Color = KlyColor.Error },
        new(20, 60, "Normal") { Color = KlyColor.Success },
    ];

    private static readonly KlyChartIndexReference<DateTime>[] _deployments = [new(Morning.AddHours(2), "Deploy")];
}
```

### Scatter and bubbles

Type=Scatter draws one mark per value, across at the index of its row (a number or a date) and up at its value, on a value axis that fits the values, with a grid both ways. Each series has a shape of its own as well as a color, and a null value leaves a row out of a series. Size on a category turns its marks into bubbles whose area grows with the size. The tooltip, the arrow keys, OnSelect and the data table (with a Size of column) work as on the other charts.

```razor demo="ChartScatterExample"
@* One mark per car (Type Scatter): across at its weight, the index of its row, up at its consumption. Each category is a series with a shape of its own as well as
   a color, and a row leaves the other series empty (a null value). Size turns the marks into bubbles whose area grows with the horsepower. Hover a mark or focus the
   chart and use the arrow keys: the tooltip names the axis and the size, and the data table has a Size of column. *@
<div class="w-full" data-testid="chart-scatter">
    <KlyChart TItem="Car" TIndex="double" Type="KlyChartType.Scatter" Data="_cars" Index="@(c => c.Weight)" Categories="_categories"
              XLabel="Weight (t)" YLabel="Miles per gallon" Height="300" />
</div>

@code {
    private sealed record Car(string Model, string Body, double Weight, double Mpg, double Horsepower);

    private static readonly Car[] _cars =
    [
        new("City hatchback", "Sedan", 1.1, 44, 90),
        new("Compact sedan", "Sedan", 1.3, 38, 120),
        new("Family sedan", "Sedan", 1.5, 33, 160),
        new("Executive sedan", "Sedan", 1.8, 27, 250),
        new("Compact SUV", "SUV", 1.6, 30, 150),
        new("Mid-size SUV", "SUV", 2.0, 24, 220),
        new("Large SUV", "SUV", 2.5, 18, 340),
    ];

    private static readonly KlyChartCategory<Car>[] _categories =
    [
        new("sedan", c => c.Body == "Sedan" ? c.Mpg : null) { Label = "Sedans", Size = c => c.Horsepower },
        new("suv", c => c.Body == "SUV" ? c.Mpg : null) { Label = "SUVs", Size = c => c.Horsepower },
    ];
}
```

### Selection

OnSelect reports the row, its index, the series, the value and the row item when a bar, point or slice is clicked, or chosen with Enter or Space on the row the arrow keys are on. Only a chart with a handler is clickable: it gets a pointer cursor and a keyboard hint that says Enter selects.

```razor demo="ChartSelectExample"
@* OnSelect makes the bars, points and slices selectable: a click, or Enter and Space on the row the arrow keys are on. *@
<div class="grid w-full gap-8 md:grid-cols-2">
    <div>
        <p class="mb-2 text-sm font-medium text-(--klyroo-text-highlighted)">Bars</p>
        <KlyChart TItem="Sale" TIndex="string" Data="_data" Index="@(s => s.Quarter)" Categories="_categories" Type="KlyChartType.Bar"
                 OnSelect="@(e => _picked = e)" Width="420" Height="260" data-testid="chart-select-bar" />
    </div>
    <div>
        <p class="mb-2 text-sm font-medium text-(--klyroo-text-highlighted)">Donut</p>
        <KlyChart TItem="Sale" TIndex="string" Data="_data" Index="@(s => s.Quarter)" Categories="_slices" Type="KlyChartType.Donut"
                 OnSelect="@(e => _picked = e)" Height="260" Thickness="36" data-testid="chart-select-donut" />
    </div>
</div>
<p class="mt-4 text-sm text-(--klyroo-text-muted)" data-testid="chart-select-state">
    @(_picked is null ? "Nothing selected." : $"Selected {_picked.Index} ({_picked.SeriesKey}): {_picked.Value:N0}, row {_picked.Row} of {_data.Length}.")
</p>

@code {
    private sealed record Sale(string Quarter, double Online, double Store);

    private KlyChartSelectEventArgs<Sale, string>? _picked;

    private static readonly Sale[] _data =
    [
        new("Q1", 4200, 3100), new("Q2", 5100, 2800), new("Q3", 4700, 3600), new("Q4", 6900, 4100),
    ];

    // With several series, a click on a bar reports the bar under the pointer; from the keyboard, with several series, no series is named (SeriesKey is null) and Item is the row to work from.
    private static readonly KlyChartCategory<Sale>[] _categories =
    [
        new("online", s => s.Online) { Label = "Online" },
        new("store", s => s.Store) { Label = "Store", Color = KlyColor.Info },
    ];

    private static readonly KlyChartCategory<Sale>[] _slices = [new("online", s => s.Online) { Label = "Online sales" }];
}
```

## API

### `KlyChart<TItem, TIndex>`

Line, area, bar or donut chart drawn as SVG on the server, with a generated text description and a data table for accessibility. No charting library or JavaScript is involved.

#### Parameters

| Name | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `AriaDescription` | `string` |  | A longer description for assistive technology, in addition to the name. |
| `AriaLabel` | `string` |  | The accessible name of the chart. Without it the chart is described by a generated summary of its values. |
| `Categories` (required) | `IReadOnlyList<KlyChartCategory<TItem>>` |  | The series, in drawing order. With a donut the first one gives the size of each slice. |
| `Class` | `string` |  | Classes added to the root element, merged last so they win over the theme. |
| `Colors` | `IReadOnlyList<KlyColor>` |  | The colors of the series in order, in place of the default palette. A color set on a category wins. |
| `Culture` | `CultureInfo` |  | The culture of every number, date and percentage the chart writes (axis ticks, tooltip, table, summary). Defaults to the culture of the locale in effect (the same on the server and in WebAssembly for one culture). |
| `Curve` | `KlyChartCurve` | `KlyChartCurve.Linear` | The shape of the line between values. Only applies to line and area. Values: `Linear`, `Monotone`, `Step`. |
| `Data` (required) | `IReadOnlyList<TItem>` |  | The rows to plot: one per x value, or per slice with Donut . |
| `Format` | `Func<Double, string>` |  | Formats the values on the value axis, in the tooltip and in the table. Defaults to the format culture of the locale in effect (the regional current culture when it has the same language). |
| `Grid` | `bool` | `true` | Draws the grid lines at the ticks of the value axis. |
| `Height` | `int` | `300` | The height of the drawing in pixels, at Width . The chart scales down with its container. |
| `Horizontal` | `bool` | `false` | Draws bars along the x axis, with the index on the y axis. Only applies to Bar . |
| `Index` (required) | `Func<TItem, TIndex>` |  | The value of a row on the x axis (the label of a slice with a donut). Dates and numbers are formatted with the format culture of the locale in effect (the regional current culture when it has the same language). |
| `IndexFormat` | `string` |  | The format string of an index that is formattable (a date, a number). On an axis placed by value ( IndexScale ) it also writes the labels of the ticks. |
| `IndexReferences` | `IReadOnlyList<KlyChartIndexReference<TIndex>>` |  | Opt-in: lines and bands on the index axis, such as a release date or a weekend ( KlyChartIndexReference`1 ). On an axis placed by value ( IndexScale , or a scatter chart) each stands at its value and the axis stretches to include it; on a category axis it stands at the row whose index equals it, a band covering the rows from one end to the other, and one that matches no row is left out. They are described as References are. |
| `IndexScale` | `KlyChartIndexScale?` |  | Opt-in: how the rows are placed along the index axis. Time places a line, area or bar chart whose index is a DateTime , DateTimeOffset or DateOnly at its date and time, so a missing day or an hour without data leaves a wider gap, with ticks on whole minutes, hours, days, weeks (from the first day of the week of the culture), months or years labeled in the patterns of Culture ; a tooltip names the time of day when a value has one. Linear does the same with a numeric index on nice ticks. Rows are joined from the lowest index to the highest, bars are as wide as the two closest rows allow, a row with no index (a null) is left out of the drawing and stays in the table, and the table lists the rows in the order of the axis. An index the scale cannot place (a text with Time ) keeps the category axis. null , the default, is Category : one even slot per row in the order of the data, as before. Values: `Category`, `Linear`, `Time`. |
| `Legend` | `bool?` |  | Shows the legend. By default it shows when there is more than one series, or more than one slice with a donut. |
| `Points` | `bool` | `false` | Always shows a marker at each value of a line chart. Without it the marker shows on the value under the pointer or the keyboard. |
| `References` | `IReadOnlyList<KlyChartReference>` |  | Opt-in: lines and bands on the value axis, such as a target or a normal range ( KlyChartReference ). A band is drawn behind the series and a line, dashed, over them, each with its label at the end and in the neutral color unless it has its own. The value axis stretches to include them. They are not data: the chart names them, with their values, after its description for a screen reader and in the caption of its data table. A donut and a funnel ignore them. |
| `Responsive` | `bool` | `true` | Draws the chart at the width it is given when that is less than Width ( true by default), instead of shrinking a drawing made for Width : the labels and the lines keep their size, and the height follows the width down to 180 pixels, or Height when it is smaller. The browser reports the width, so without scripts (a page that is not interactive) the chart is drawn at Width and scales with its container. A donut is not concerned. |
| `Stacked` | `bool` | `false` | Stacks the series instead of drawing them side by side or over one another. Only applies to area and bar. |
| `Table` | `KlyChartTable` | `KlyChartTable.Hidden` | Where the table with the chart's data goes. It is always rendered; by default it is visually hidden. Values: `Hidden`, `Visible`, `Toggle`. |
| `Thickness` | `int` | `24` | The width of the ring in pixels. Only applies to Donut . |
| `TimeGap` | `TimeSpan?` |  | On a time axis ( IndexScale ), the longest time between two neighboring rows that a line or an area still joins: farther apart, the line breaks, as it does at a missing value, so an outage reads as a hole and not as a straight line across it. null , the default, joins every neighbor. |
| `Tooltip` | `bool` | `true` | Shows the value under the pointer, and under the focus when the chart is focused: the arrow keys move between points. It runs in the browser, so it works in static rendering too. |
| `Type` | `KlyChartType` | `KlyChartType.Line` | Kind of chart to draw: line, area, bar or donut ( KlyChartType ). Values: `Line`, `Area`, `Bar`, `Donut`, `Funnel`, `Scatter`. |
| `Ui` | `ChartUi` |  | Per-instance class overrides of the slots of the chart, see ChartUi . They are merged after the theme and the Class parameter wins on the root slot. |
| `Width` | `int` | `640` | The width of the drawing in pixels, and the widest the chart gets. |
| `XAxis` | `bool` | `true` | Shows the labels of the index axis (the x axis, or the y axis of horizontal bars). |
| `XLabel` | `string` |  | A title along the index axis. |
| `YAxis` | `bool` | `true` | Shows the ticks and labels of the value axis. |
| `YLabel` | `string` |  | A title along the value axis. |

#### Events

| Name | Type | Description |
| :--- | :--- | :--- |
| `OnSelect` | `EventCallback<KlyChartSelectEventArgs<TItem, TIndex>>` | Raised when a bar, point or donut slice is clicked, or chosen with Enter or Space on the row the arrow keys are on. The arguments carry the row, its index, the series that was picked, its value and the row item. Only a chart with a handler reacts: it gets a pointer cursor on its bars, points and slices, and its keyboard hint says Enter selects. A bar is the one under the pointer, a point on a line or area the series nearest the pointer; from the keyboard, with several series, no series is named ( SeriesIndex -1, SeriesKey and Value null) and the handler chooses from the row item. It needs the tooltip (the keyboard row is the highlighted one) and an interactive render, since the pick is reported by the browser. |

#### Slots

| Name | Type | Description |
| :--- | :--- | :--- |
| `Center` | `RenderFragment` | Content over the hole of a donut: a total, a caption. |

#### Ui slots

`Ui` takes a `ChartUi` with one class string per slot, merged after the theme.

| Slot | Styles |
| :--- | :--- |
| `Root` | Classes merged into the root slot of KlyChart`2 , after the theme and the app configuration. |
| `Plot` | Classes merged into the plot slot of KlyChart`2 , after the theme and the app configuration. |
| `Svg` | Classes merged into the svg slot of KlyChart`2 , after the theme and the app configuration. |
| `Grid` | Classes merged into the grid slot of KlyChart`2 , after the theme and the app configuration. |
| `AxisLine` | Classes merged into the axisLine slot of KlyChart`2 , after the theme and the app configuration. |
| `Tick` | Classes merged into the tick slot of KlyChart`2 , after the theme and the app configuration. |
| `AxisTitle` | Classes merged into the axisTitle slot of KlyChart`2 , after the theme and the app configuration. |
| `Line` | Classes merged into the line slot of KlyChart`2 , after the theme and the app configuration. |
| `Bar` | Classes merged into the bar slot of KlyChart`2 , after the theme and the app configuration. |
| `Marker` | Classes merged into the marker slot of KlyChart`2 , after the theme and the app configuration. |
| `Reference` | Classes merged into the reference slot of KlyChart`2 (a reference line), after the theme and the app configuration. |
| `ReferenceBand` | Classes merged into the referenceBand slot of KlyChart`2 (a reference band), after the theme and the app configuration. |
| `ReferenceLabel` | Classes merged into the referenceLabel slot of KlyChart`2 (the label of a reference line or band), after the theme and the app configuration. |
| `Point` | Classes merged into the point slot of KlyChart`2 (a mark of a scatter chart), after the theme and the app configuration. |
| `Hit` | Classes merged into the hit slot of KlyChart`2 , after the theme and the app configuration. |
| `HitArea` | Classes merged into the hitArea slot of KlyChart`2 , after the theme and the app configuration. |
| `Slice` | Classes merged into the slice slot of KlyChart`2 , after the theme and the app configuration. |
| `Tooltip` | Classes merged into the tooltip slot of KlyChart`2 , after the theme and the app configuration. |
| `TooltipTitle` | Classes merged into the tooltipTitle slot of KlyChart`2 , after the theme and the app configuration. |
| `TooltipRow` | Classes merged into the tooltipRow slot of KlyChart`2 , after the theme and the app configuration. |
| `TooltipIndicator` | Classes merged into the tooltipIndicator slot of KlyChart`2 , after the theme and the app configuration. |
| `TooltipLabel` | Classes merged into the tooltipLabel slot of KlyChart`2 , after the theme and the app configuration. |
| `TooltipValue` | Classes merged into the tooltipValue slot of KlyChart`2 , after the theme and the app configuration. |
| `Center` | Classes merged into the center slot of KlyChart`2 , after the theme and the app configuration. |
| `Legend` | Classes merged into the legend slot of KlyChart`2 , after the theme and the app configuration. |
| `LegendItem` | Classes merged into the legendItem slot of KlyChart`2 , after the theme and the app configuration. |
| `LegendSwatch` | Classes merged into the legendSwatch slot of KlyChart`2 , after the theme and the app configuration. |
| `LegendLabel` | Classes merged into the legendLabel slot of KlyChart`2 , after the theme and the app configuration. |
| `LegendValue` | Classes merged into the legendValue slot of KlyChart`2 , after the theme and the app configuration. |
| `Details` | Classes merged into the details slot of KlyChart`2 , after the theme and the app configuration. |
| `Summary` | Classes merged into the summary slot of KlyChart`2 , after the theme and the app configuration. |
| `TableWrapper` | Classes merged into the tableWrapper slot of KlyChart`2 , after the theme and the app configuration. |
| `Table` | Classes merged into the table slot of KlyChart`2 , after the theme and the app configuration. |
| `Th` | Classes merged into the th slot of KlyChart`2 , after the theme and the app configuration. |
| `Td` | Classes merged into the td slot of KlyChart`2 , after the theme and the app configuration. |
| `Funnel` | Classes merged into the funnel slot of KlyChart`2 , after the theme and the app configuration. |
| `FunnelStep` | Classes merged into the funnelStep slot of KlyChart`2 , after the theme and the app configuration. |
| `FunnelHeader` | Classes merged into the funnelHeader slot of KlyChart`2 , after the theme and the app configuration. |
| `FunnelLabel` | Classes merged into the funnelLabel slot of KlyChart`2 , after the theme and the app configuration. |
| `FunnelValue` | Classes merged into the funnelValue slot of KlyChart`2 , after the theme and the app configuration. |
| `FunnelBar` | Classes merged into the funnelBar slot of KlyChart`2 , after the theme and the app configuration. |
| `FunnelEmpty` | Classes merged into the funnelEmpty slot of KlyChart`2 , after the theme and the app configuration. |
