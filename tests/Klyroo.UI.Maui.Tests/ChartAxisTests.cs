using System.Globalization;
using Klyroo.UI.Maui;
using Microsoft.Maui.Graphics;

namespace Klyroo.UI.Maui.Tests;

// The time and number axes, scatter charts and reference lines of the native chart: the same placement as the web chart.
public class ChartAxisTests
{
    private sealed record Reading(DateTime Day, double? Value);

    private sealed record Pair(double Width, double? Height, double? Weight);

    private static readonly Reading[] Readings =
    [
        new(new DateTime(2026, 3, 10), 30),
        new(new DateTime(2026, 3, 1), 10),
        new(new DateTime(2026, 3, 2), 20),
    ];

    private static KlyChart<Reading, DateTime> Timeline(KlyChartType type = KlyChartType.Line, KlyChartIndexScale? scale = KlyChartIndexScale.Time) => new()
    {
        Data = Readings,
        Index = r => r.Day,
        Categories = [new KlyChartCategory<Reading>("value", r => r.Value) { Label = "Value" }],
        Type = type,
        IndexScale = scale,
        Culture = CultureInfo.InvariantCulture,
    };

    private static KlyChart<Pair, double> Scatter(bool sizes = false) => new()
    {
        Data = [new(3, 30, 1), new(1, 10, 4), new(2, 20, 9)],
        Index = p => p.Width,
        Categories = [new KlyChartCategory<Pair>("height", p => p.Height) { Label = "Height", Size = sizes ? p => p.Weight : null }],
        Type = KlyChartType.Scatter,
        XLabel = "Width",
        Culture = CultureInfo.InvariantCulture,
    };

    private static List<string> TableTexts<TItem, TIndex>(KlyChart<TItem, TIndex> chart) =>
        chart.TableHost.Children.OfType<Border>().Single().Content is ScrollView { Content: Microsoft.Maui.Controls.Grid grid }
            ? grid.Children.OfType<Label>().Select(l => l.Text).ToList()
            : [];

    [Fact]
    public void The_category_axis_stays_the_default()
    {
        var chart = Timeline(scale: null);

        Assert.Null(chart.IndexScale);
        Assert.Null(chart.Model.IndexAxis(400, 300));
        var layout = chart.Canvas.LayoutFor(400, 300);
        var xs = layout.Series[0].Points.Select(p => p.X).ToList();
        Assert.Equal(xs[1] - xs[0], xs[2] - xs[1], 3);
    }

    [Fact]
    public void A_time_axis_places_the_rows_at_their_date_and_lists_them_in_order()
    {
        var chart = Timeline();
        chart.Table = KlyChartTable.Visible;

        var layout = chart.Canvas.LayoutFor(400, 300);
        var points = layout.Series[0].Points.OrderBy(p => p.X).ToList();
        // One day from the 1st to the 2nd, eight from the 2nd to the 10th.
        Assert.Equal(8, (points[2].X - points[1].X) / (points[1].X - points[0].X), 1);
        Assert.Equal([1, 2, 0], chart.Order);
        Assert.Equal(["Category", "Value", "03/01/2026", "10", "03/02/2026", "20", "03/10/2026", "30"], TableTexts(chart));
        Assert.Equal("Line chart with 3 data points from 03/01/2026 to 03/10/2026. Value (10 to 30).", chart.Summary);
    }

    [Fact]
    public void A_time_gap_breaks_the_line_between_rows_too_far_apart()
    {
        var chart = Timeline();
        Assert.Single(chart.Canvas.LayoutFor(400, 300).Series[0].Lines);

        chart.TimeGap = TimeSpan.FromDays(2);

        Assert.Equal(2, chart.Canvas.LayoutFor(400, 300).Series[0].Lines.Count);
    }

    [Fact]
    public void Time_ticks_are_labeled_for_the_culture()
    {
        var recorder = Draw(Timeline());

        Assert.Contains(recorder.Texts, t => t.StartsWith("Mar", StringComparison.Ordinal));
    }

    [Fact]
    public void An_index_the_scale_cannot_place_keeps_the_category_axis()
    {
        var chart = new KlyChart<Reading, string>
        {
            Data = Readings,
            Index = r => r.Day.ToString("d", CultureInfo.InvariantCulture),
            Categories = [new KlyChartCategory<Reading>("value", r => r.Value)],
            IndexScale = KlyChartIndexScale.Time,
        };

        Assert.Null(chart.Model.IndexAxis(400, 300));
        Assert.Equal([0, 1, 2], chart.Order);
    }

    [Fact]
    public void A_scatter_chart_places_each_point_by_both_values_and_names_the_index_in_its_tip()
    {
        var chart = Scatter();

        var layout = chart.Canvas.LayoutFor(400, 300);
        var points = layout.Series[0].Points.OrderBy(p => p.X).ToList();
        Assert.Equal(3, points.Count);
        Assert.True(points[0].Y > points[1].Y && points[1].Y > points[2].Y);
        Assert.Equal(points[1].X - points[0].X, points[2].X - points[1].X, 3);
        Assert.StartsWith("Scatter chart with 3 data points from 1 to 3", chart.Summary);
        var (title, lines) = chart.Model.Tip(1);
        Assert.Equal("Width: 1", title);
        Assert.Equal("10", lines.Single().Value);
    }

    [Fact]
    public void A_bubble_chart_sizes_its_points_by_area_and_lists_the_sizes()
    {
        var chart = Scatter(sizes: true);
        chart.Table = KlyChartTable.Visible;

        var points = chart.Canvas.LayoutFor(400, 300).Series[0].Points;
        var byRow = points.ToDictionary(p => p.Row, p => p.R);
        // Area follows the size: a size nine times bigger has a radius three times bigger.
        Assert.Equal(3, byRow[2] / byRow[0], 1);
        Assert.Equal(["Width", "Height", "Size of Height", "1", "10", "4", "2", "20", "9", "3", "30", "1"], TableTexts(chart));
        Assert.Contains(chart.Model.Tip(1).Lines, l => l.Label == "Size of Height" && l.Value == "4");
    }

    [Fact]
    public void A_point_is_picked_by_its_distance_across_and_up()
    {
        var chart = Scatter();
        var layout = chart.Canvas.LayoutFor(400, 300);
        var target = layout.Series[0].Points.Single(p => p.Row == 2);

        Assert.Equal(0, layout.SeriesAt(2, target.X + 1, target.Y - 1));
        Assert.Equal(2, layout.RowAt(target.X + 1, target.Y - 1));
    }

    [Fact]
    public void A_scatter_draws_a_mark_per_point()
    {
        var chart = Scatter();
        var recorder = Draw(chart);

        // Each mark is filled lightly and outlined: no line joins them.
        Assert.Equal(3, recorder.Count(nameof(ICanvas.FillPath)));
        Assert.Equal(3, recorder.Count(nameof(ICanvas.DrawPath)));
    }

    [Fact]
    public void Value_references_stretch_the_scale_and_are_named_in_the_description()
    {
        var chart = Timeline();
        var before = chart.Canvas.LayoutFor(400, 300).ValueTicks.Max(t => t.Value);
        chart.References = [new KlyChartReference(50, "Target"), new KlyChartReference(5, 8, "Normal") { Color = KlyColor.Success }];

        var layout = chart.Canvas.LayoutFor(400, 300);
        Assert.True(layout.ValueTicks.Max(t => t.Value) >= 50);
        Assert.True(before < 50);
        Assert.Equal(2, layout.References.Count);
        Assert.Contains(layout.References, r => r.Band);
        Assert.Equal("Reference lines: Target at 50, Normal from 5 to 8.", chart.ReferenceText);
        Assert.EndsWith("Reference lines: Target at 50, Normal from 5 to 8.", SemanticProperties.GetDescription(chart.Canvas));
    }

    [Fact]
    public void Index_references_sit_at_their_date_and_draw_with_their_label()
    {
        var chart = Timeline();
        chart.IndexReferences = [new KlyChartIndexReference<DateTime>(new DateTime(2026, 3, 2), "Release")];

        var layout = chart.Canvas.LayoutFor(400, 300);
        var line = layout.References.Single();
        var row = layout.Series[0].Points.Single(p => p.Row == 2);
        Assert.Equal(row.X, line.X, 1);
        Assert.Equal(0, line.Width);
        Assert.Equal("Reference lines: Release at 03/02/2026.", chart.ReferenceText);
        Assert.Contains("Release", Draw(chart).Texts);
    }

    [Fact]
    public void Index_references_on_a_category_axis_sit_at_the_matching_row_and_unknown_ones_are_left_out()
    {
        var chart = new KlyChart<Reading, string>
        {
            Data = Readings,
            Index = r => r.Day.Day.ToString(CultureInfo.InvariantCulture),
            Categories = [new KlyChartCategory<Reading>("value", r => r.Value)],
            Type = KlyChartType.Bar,
            IndexReferences = [new KlyChartIndexReference<string>("1", "2", "Launch"), new KlyChartIndexReference<string>("7", "Missing")],
        };

        var band = chart.Canvas.LayoutFor(400, 300).References.Single();
        Assert.True(band.Band);
        Assert.True(band.Width > 0);
        Assert.Equal("Reference lines: Launch from 1 to 2.", chart.ReferenceText);
    }

    private static RecordingCanvas Draw<TItem, TIndex>(KlyChart<TItem, TIndex> chart)
    {
        var (canvas, recorder) = RecordingCanvas.Create();
        chart.Canvas.Draw(canvas, new RectF(0, 0, 400, 300));
        return recorder;
    }
}
