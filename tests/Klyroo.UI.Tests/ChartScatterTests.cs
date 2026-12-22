using System.Globalization;
using Klyroo.UI.Internal;

namespace Klyroo.UI.Tests;

/// <summary>KlyChart with <c>Type="KlyChartType.Scatter"</c>: one mark per value, placed by the number or the date of its row, and bubbles with <c>Size</c>.</summary>
public class ChartScatterTests : KlyrooTestContext
{
    private sealed record Car(double Weight, double? Mpg, double? Hp, string Origin);

    private static readonly Car[] Cars =
    [
        new(1.6, 35, 65, "jp"),
        new(2.4, 28, 90, "eu"),
        new(3.1, 21, 150, "us"),
        new(4.2, 14, 220, "us"),
        new(2.4, 31, 75, "jp"),
    ];

    private static readonly CultureInfo English = new("en-US");

    private IRenderedComponent<KlyChart<Car, double>> Chart(Action<ComponentParameterCollectionBuilder<KlyChart<Car, double>>>? configure = null, IReadOnlyList<KlyChartCategory<Car>>? categories = null) =>
        Render<KlyChart<Car, double>>(p =>
        {
            p.Add(c => c.Data, Cars)
             .Add(c => c.Index, c => c.Weight)
             .Add(c => c.Categories, categories ?? [new("mpg", c => c.Mpg) { Label = "Consumption" }])
             .Add(c => c.Culture, English)
             .Add(c => c.Type, KlyChartType.Scatter);
            configure?.Invoke(p);
        });

    private static (double X, double Y) Center(AngleSharp.Dom.IElement circle) =>
        (double.Parse(circle.GetAttribute("cx")!, CultureInfo.InvariantCulture), double.Parse(circle.GetAttribute("cy")!, CultureInfo.InvariantCulture));

    [Fact]
    public void Every_value_is_a_mark_placed_by_its_number_on_a_linear_axis()
    {
        var cut = Chart();

        Assert.Equal(5, cut.FindAll("g[data-series='0'] > path").Count);
        Assert.Equal("Scatter chart", cut.Find("[data-slot=plot]").GetAttribute("aria-label")![..13]);
        // The marks of a scatter chart are always drawn, without lines between them.
        Assert.Empty(cut.FindAll("path[stroke-dasharray]"));
        var hits = cut.FindAll("[data-hit] circle").Select(Center).ToList();
        // 1.6 to 2.4 is 0.8, 2.4 to 3.1 is 0.7: the gaps keep their proportions.
        Assert.Equal(0.8 / 0.7, (hits[1].X - hits[0].X) / (hits[3].X - hits[1].X), 2);
    }

    [Fact]
    public void The_value_axis_fits_the_values_without_starting_at_zero()
    {
        var ticks = Chart().FindAll("svg > text[text-anchor='end']").Select(t => t.TextContent).ToList();

        Assert.DoesNotContain("0", ticks);
        Assert.Contains("15", ticks);
        Assert.Contains("35", ticks);
    }

    [Fact]
    public void The_grid_runs_across_as_well_as_up()
    {
        var lines = Chart().FindAll("svg > line").ToList();

        Assert.Contains(lines, l => l.GetAttribute("x1") == l.GetAttribute("x2") && l.GetAttribute("y1") != l.GetAttribute("y2"));
        Assert.Contains(lines, l => l.GetAttribute("y1") == l.GetAttribute("y2") && l.GetAttribute("x1") != l.GetAttribute("x2"));
    }

    [Fact]
    public void The_arrow_keys_go_through_the_marks_from_left_to_right_and_top_to_bottom_at_the_same_place()
    {
        var cut = Chart();

        // Rows 1 and 4 share 2.4: the higher value (31, row 4) comes first, since it is drawn higher.
        Assert.Equal(["0", "4", "1", "2", "3"], cut.FindAll("[data-hit]").Select(h => h.GetAttribute("data-index")!).ToArray());
    }

    [Fact]
    public void Each_series_has_its_own_marks_and_the_pointer_finds_them_by_series()
    {
        var cut = Chart(categories: [new("mpg", c => c.Mpg) { Label = "Consumption" }, new("hp", c => c.Hp / 10) { Label = "Power" }]);

        Assert.Equal(5, cut.FindAll("g[data-series='1'] > path").Count);
        Assert.Equal(["0", "1"], cut.FindAll("[data-hit]")[0].QuerySelectorAll("circle").Select(c => c.GetAttribute("data-series")!).ToArray());
        // The two series have marks of different shapes, so they are told apart without color.
        Assert.Contains("a", cut.Find("g[data-series='0'] > path").GetAttribute("d"));
        Assert.DoesNotContain("a", cut.Find("g[data-series='1'] > path").GetAttribute("d"));
    }

    [Fact]
    public void A_size_draws_bubbles_whose_area_grows_with_it()
    {
        var cut = Chart(categories: [new("mpg", c => c.Mpg) { Label = "Consumption", Size = c => c.Hp }]);

        var radii = cut.FindAll("[data-hit] circle").Select(c => double.Parse(c.GetAttribute("r")!, CultureInfo.InvariantCulture) - 4).ToList();
        // In the order of the axis: 65, 75, 90, 150 and 220 horsepower.
        Assert.True(radii.Zip(radii.Skip(1), (a, b) => a < b).All(x => x), string.Join(", ", radii));
        Assert.Equal(["Weight", "Consumption", "Size of Consumption"], Chart(p => p.Add(c => c.XLabel, "Weight"), [new("mpg", c => c.Mpg) { Label = "Consumption", Size = c => c.Hp }])
            .FindAll("thead th").Select(t => t.TextContent.Trim()).ToArray());
        Assert.Equal(["1.6", "35", "65"], cut.FindAll("tbody tr")[0].Children.Select(c => c.TextContent.Trim()).ToArray());
    }

    [Fact]
    public void The_tooltip_names_the_axis_and_gives_the_value_and_the_size()
    {
        var cut = Chart(p => p.Add(c => c.XLabel, "Weight"), [new("mpg", c => c.Mpg) { Label = "Consumption", Size = c => c.Hp }]);

        var tip = cut.Find("[data-tip='2']");
        Assert.Equal("Weight: 3.1", tip.QuerySelector("p")!.TextContent);
        Assert.Equal("Weight: 3.1: Consumption 21, Size of Consumption 150", tip.GetAttribute("data-text"));
        Assert.Equal(["Consumption", "Size of Consumption"], tip.QuerySelectorAll("[data-color] span:nth-child(2)").Select(s => s.TextContent).ToArray());
    }

    [Fact]
    public void A_missing_value_has_no_mark_and_is_an_empty_cell()
    {
        Car[] cars = [new(1, 2, null, "a"), new(2, null, null, "b"), new(3, 4, null, "c")];
        var cut = Render<KlyChart<Car, double>>(p => p
            .Add(c => c.Data, cars)
            .Add(c => c.Index, c => c.Weight)
            .Add(c => c.Categories, new KlyChartCategory<Car>[] { new("mpg", c => c.Mpg) })
            .Add(c => c.Type, KlyChartType.Scatter));

        Assert.Equal(2, cut.FindAll("g[data-series='0'] > path").Count);
        Assert.Equal(2, cut.FindAll("[data-hit]").Count);
        Assert.Equal("", cut.FindAll("tbody tr")[1].Children[1].TextContent.Trim());
    }

    [Fact]
    public void Dates_are_placed_on_a_time_axis_and_texts_in_even_slots()
    {
        var dated = Render<KlyChart<DateTime, DateTime>>(p => p
            .Add(c => c.Data, [new DateTime(2026, 3, 1), new DateTime(2026, 3, 2), new DateTime(2026, 3, 10)])
            .Add(c => c.Index, d => d)
            .Add(c => c.Categories, new KlyChartCategory<DateTime>[] { new("v", d => d.Day) })
            .Add(c => c.Type, KlyChartType.Scatter));
        var x = dated.FindAll("[data-hit] circle").Select(Center).Select(c => c.X).ToArray();
        Assert.Equal(8, (x[2] - x[1]) / (x[1] - x[0]), 2);

        var named = Render<KlyChart<string, string>>(p => p
            .Add(c => c.Data, ["a", "b", "c"])
            .Add(c => c.Index, s => s)
            .Add(c => c.Categories, new KlyChartCategory<string>[] { new("v", s => s[0]) })
            .Add(c => c.Type, KlyChartType.Scatter));
        Assert.Equal(["a", "b", "c"], named.FindAll("svg > text[text-anchor='middle']").Select(t => t.TextContent).ToArray());
    }

    [Fact]
    public void The_legend_shows_the_mark_of_each_series()
    {
        var cut = Chart(categories: [new("mpg", c => c.Mpg), new("hp", c => c.Hp)]);

        Assert.Equal(2, cut.FindAll("li svg path").Count);
        Assert.Empty(cut.FindAll("li svg rect"));
        Assert.Empty(cut.FindAll("pattern"));
    }

    [Fact]
    public async Task A_pick_of_a_mark_reports_its_row_series_and_value()
    {
        KlyChartSelectEventArgs<Car, double>? received = null;
        var cut = Chart(p => p.Add(c => c.OnSelect, e => received = e), [new("mpg", c => c.Mpg), new("hp", c => c.Hp)]);

        await cut.Find("kly-chart").TriggerEventAsync("onklypick", new KlyPickEventArgs { Row = 2, Series = 1 });

        Assert.Equal(3.1, received!.Index);
        Assert.Equal("hp", received.SeriesKey);
        Assert.Equal(150, received.Value);
    }

    [Fact]
    public void Layout_gives_marks_without_a_size_the_smallest_radius()
    {
        var layout = ChartLayout.Build(KlyChartType.Scatter, false, false, KlyChartCurve.Linear, ["1", "2"],
            [(IReadOnlyList<double?>)new double?[] { 1, 2 }], 640, 300, true, true, false, false, 24, v => v.ToString(CultureInfo.InvariantCulture),
            ChartIndexAxis.Linear([1, 2], [], 6, v => v.ToString(CultureInfo.InvariantCulture), ChartLayout.NiceScale));

        Assert.All(layout.Series[0].Points, p => Assert.Equal(ChartLayout.MinRadius, p.R));
        Assert.Equal(2, layout.Hits.Count);
    }
}
