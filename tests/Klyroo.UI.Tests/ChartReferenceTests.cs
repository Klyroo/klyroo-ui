using System.Globalization;

using Microsoft.AspNetCore.Components;
using Klyroo.UI.Internal;

namespace Klyroo.UI.Tests;

/// <summary>KlyChart with <c>References</c> and <c>IndexReferences</c>: target lines, normal ranges, marked dates.</summary>
public class ChartReferenceTests : KlyrooTestContext
{
    private sealed record Sale(string Month, double? Desktop);

    private static readonly Sale[] Sales = [new("January", 186), new("February", 305), new("March", 237), new("April", 73)];

    private static readonly CultureInfo English = new("en-US");

    private IRenderedComponent<KlyChart<Sale, string>> Chart(Action<ComponentParameterCollectionBuilder<KlyChart<Sale, string>>>? configure = null) =>
        Render<KlyChart<Sale, string>>(p =>
        {
            p.Add(c => c.Data, Sales)
             .Add(c => c.Index, s => s.Month)
             .Add(c => c.Categories, new KlyChartCategory<Sale>[] { new("desktop", s => s.Desktop) { Label = "Desktop" } })
             .Add(c => c.Culture, English);
            configure?.Invoke(p);
        });

    private static double Attr(AngleSharp.Dom.IElement element, string name) => double.Parse(element.GetAttribute(name)!, CultureInfo.InvariantCulture);

    private static string[] ValueTicks<TItem, TIndex>(IRenderedComponent<KlyChart<TItem, TIndex>> cut) =>
        cut.FindAll("svg > text[text-anchor='end']").Select(t => t.TextContent).ToArray();

    [Fact]
    public void A_target_line_runs_across_the_plot_dashed_with_its_label_at_the_end()
    {
        var cut = Chart(p => p.Add(c => c.References, [new KlyChartReference(250, "Target")]));

        var line = cut.Find("[data-reference='0'] > line");
        Assert.Equal(line.GetAttribute("y1"), line.GetAttribute("y2"));
        Assert.True(Attr(line, "x2") > Attr(line, "x1"));
        Assert.Equal("6 4", line.GetAttribute("stroke-dasharray"));
        Assert.Equal("neutral", cut.Find("[data-reference='0']").GetAttribute("data-color"));
        var label = cut.Find("[data-reference='0'] > text");
        Assert.Equal("Target", label.TextContent);
        Assert.Equal("end", label.GetAttribute("text-anchor"));
    }

    [Fact]
    public void A_reference_above_every_value_stretches_the_value_axis()
    {
        Assert.DoesNotContain("500", ValueTicks(Chart()));
        Assert.Contains("500", ValueTicks(Chart(p => p.Add(c => c.References, [new KlyChartReference(480, "Goal")]))));
        Assert.Contains("-100", ValueTicks(Chart(p => p.Add(c => c.References, [new KlyChartReference(-90, 0, "Loss")]))));
    }

    [Fact]
    public void A_band_lies_behind_the_series_and_a_line_over_them()
    {
        var cut = Chart(p => p.Add(c => c.References, [new KlyChartReference(100, 200, "Normal") { Color = "success" }, new KlyChartReference(250)]));

        var children = cut.Find("svg").Children.ToList();
        var band = children.FindIndex(e => e.GetAttribute("data-reference") == "0");
        var series = children.FindIndex(e => e.GetAttribute("data-series") == "0");
        var line = children.FindIndex(e => e.GetAttribute("data-reference") == "1");
        Assert.True(band < series && series < line, $"{band} {series} {line}");
        var rect = cut.Find("[data-reference='0'] > rect");
        Assert.True(Attr(rect, "height") > 0);
        Assert.Equal("success", cut.Find("[data-reference='0']").GetAttribute("data-color"));
        // A reference without a label has no text on the plot.
        Assert.Empty(cut.FindAll("[data-reference='1'] > text"));
    }

    [Fact]
    public void References_are_described_to_a_screen_reader_and_in_the_caption_of_the_table()
    {
        var cut = Chart(p => p.Add(c => c.References, [new KlyChartReference(250, "Target"), new KlyChartReference(200, 100)]));

        const string expected = "Reference lines: Target at 250, Reference from 100 to 200.";
        var plot = cut.Find("[data-slot=plot]");
        var described = plot.GetAttribute("aria-describedby")!.Split(' ');
        Assert.Contains(described, id => cut.Find("#" + id).TextContent == expected);
        Assert.Equal("Line chart. " + expected, cut.Find("caption").TextContent);

        var still = Chart(p => p.Add(c => c.References, [new KlyChartReference(250, "Target")]).Add(c => c.Tooltip, false).Add(c => c.AriaLabel, "Sales"));
        var id = still.Find("svg[role=img]").GetAttribute("aria-describedby")!;
        Assert.Equal("Reference lines: Target at 250.", still.Find("#" + id).TextContent);
    }

    [Fact]
    public void The_caption_ends_the_name_of_the_chart_before_its_references()
    {
        var named = Chart(p => p.Add(c => c.References, [new KlyChartReference(250, "Target")]).Add(c => c.AriaLabel, "Sales in 2026!"));
        Assert.Equal("Sales in 2026! Reference lines: Target at 250.", named.Find("caption").TextContent);

        var chinese = Render<CascadingValue<KlyLocale>>(p => p
            .Add(x => x.Value, KlyLocales.ZhCn)
            .AddChildContent<KlyChart<Sale, string>>(c => c
                .Add(x => x.Data, Sales)
                .Add(x => x.Index, s => s.Month)
                .Add(x => x.Categories, new KlyChartCategory<Sale>[] { new("desktop", s => s.Desktop) { Label = "Desktop" } })
                .Add(x => x.References, [new KlyChartReference(250, "目标")])
                .Add(x => x.AriaLabel, "销售额")));
        Assert.StartsWith("销售额。参考线：", chinese.Find("caption").TextContent);
    }

    [Fact]
    public void Without_references_nothing_changes()
    {
        var cut = Chart(p => p.Add(c => c.Tooltip, false));

        Assert.Null(cut.Find("svg").GetAttribute("aria-describedby"));
        Assert.Empty(cut.FindAll("[data-reference]"));
        Assert.Equal("Line chart", cut.Find("caption").TextContent);
    }

    [Fact]
    public void An_index_reference_stands_at_its_row_on_a_category_axis_and_one_that_matches_none_is_left_out()
    {
        var cut = Chart(p => p.Add(c => c.IndexReferences, [new KlyChartIndexReference<string>("March", "Launch"), new KlyChartIndexReference<string>("May"),
            new KlyChartIndexReference<string>("January", "February", "Promo")]));

        var line = cut.Find("[data-reference='0'] > line");
        Assert.Equal(line.GetAttribute("x1"), line.GetAttribute("x2"));
        var marker = cut.FindAll("[data-hit='']")[2].QuerySelector("path")!.GetAttribute("d")!;
        Assert.Equal(Attr(line, "x1"), double.Parse(marker[1..marker.IndexOf(' ')], CultureInfo.InvariantCulture) + 4, 1);
        Assert.Equal("start", cut.Find("[data-reference='0'] > text").GetAttribute("text-anchor"));
        Assert.Equal(2, cut.FindAll("[data-reference]").Count);
        Assert.Contains("Launch at March, Promo from January to February", cut.Find("caption").TextContent);
    }

    [Fact]
    public void An_index_reference_on_a_time_axis_stands_at_its_date_and_stretches_the_axis()
    {
        DateTime[] days = [new(2026, 3, 2), new(2026, 3, 3), new(2026, 3, 4)];
        var cut = Render<KlyChart<DateTime, DateTime>>(p => p
            .Add(c => c.Data, days)
            .Add(c => c.Index, d => d)
            .Add(c => c.Categories, new KlyChartCategory<DateTime>[] { new("v", d => d.Day) })
            .Add(c => c.Culture, English)
            .Add(c => c.IndexScale, KlyChartIndexScale.Time)
            .Add(c => c.IndexReferences, [new KlyChartIndexReference<DateTime>(new DateTime(2026, 3, 8), "Release")]));

        var line = cut.Find("[data-reference='0'] > line");
        var lastPoint = cut.FindAll("[data-hit] path").Last().GetAttribute("d")!;
        Assert.True(Attr(line, "x1") > double.Parse(lastPoint[1..lastPoint.IndexOf(' ')], CultureInfo.InvariantCulture) + 4);
        Assert.Contains("Release at 3/8/2026", cut.Find("caption").TextContent);
    }

    [Fact]
    public void On_horizontal_bars_a_value_line_stands_up_and_an_index_line_lies_across()
    {
        var cut = Chart(p => p.Add(c => c.Type, KlyChartType.Bar).Add(c => c.Horizontal, true)
            .Add(c => c.References, [new KlyChartReference(200, "Target")])
            .Add(c => c.IndexReferences, [new KlyChartIndexReference<string>("March")]));

        var value = cut.Find("[data-reference='0'] > line");
        Assert.Equal(value.GetAttribute("x1"), value.GetAttribute("x2"));
        var index = cut.Find("[data-reference='1'] > line");
        Assert.Equal(index.GetAttribute("y1"), index.GetAttribute("y2"));
    }

    [Fact]
    public void A_scatter_chart_takes_references_on_both_axes()
    {
        var cut = Render<KlyChart<(double X, double Y), double>>(p => p
            .Add(c => c.Data, [(1.0, 10.0), (2.0, 20.0)])
            .Add(c => c.Index, r => r.X)
            .Add(c => c.Categories, new KlyChartCategory<(double X, double Y)>[] { new("y", r => r.Y) })
            .Add(c => c.Type, KlyChartType.Scatter)
            .Add(c => c.References, [new KlyChartReference(40, "Limit")])
            .Add(c => c.IndexReferences, [new KlyChartIndexReference<double>(5, "Cutoff")]));

        Assert.Contains("40", ValueTicks(cut));
        Assert.Equal(2, cut.FindAll("[data-reference] > line").Count);
    }

    [Fact]
    public void A_donut_ignores_references()
    {
        var cut = Chart(p => p.Add(c => c.Type, KlyChartType.Donut).Add(c => c.References, [new KlyChartReference(250, "Target")]));

        Assert.Empty(cut.FindAll("[data-reference]"));
        Assert.DoesNotContain("Reference lines", cut.Find("caption").TextContent);
    }

    [Fact]
    public void Layout_clips_a_band_to_the_plot()
    {
        var layout = ChartLayout.Build(KlyChartType.Line, false, false, KlyChartCurve.Linear, ["a", "b"],
            [(IReadOnlyList<double?>)new double?[] { 1, 2 }], 640, 300, true, true, false, false, 24, v => v.ToString(CultureInfo.InvariantCulture),
            references: [new ChartReferenceInput(0, true, 0, 1, true), new ChartReferenceInput(1, false, 1.5, 1.5, false)]);

        var band = layout.References[0];
        Assert.False(band.Across);
        Assert.Equal(layout.Left, band.X);
        Assert.Equal(layout.Right, band.X + band.Width, 6);
        Assert.True(layout.References[1].Across);
        Assert.Equal(0, layout.References[1].Height);
    }
}
