using System.Globalization;
using Klyroo.UI.Internal;

namespace Klyroo.UI.Tests;

/// <summary>KlyChart with <c>IndexScale</c>: rows placed by their date and time, or by their number, instead of in even slots.</summary>
public class ChartTimeAxisTests : KlyrooTestContext
{
    private sealed record Reading(DateTime At, double? Value);

    private static readonly CultureInfo English = new("en-US");

    private IRenderedComponent<KlyChart<Reading, DateTime>> Chart(IReadOnlyList<Reading> data, Action<ComponentParameterCollectionBuilder<KlyChart<Reading, DateTime>>>? configure = null, CultureInfo? culture = null) =>
        Render<KlyChart<Reading, DateTime>>(p =>
        {
            p.Add(c => c.Data, data)
             .Add(c => c.Index, r => r.At)
             .Add(c => c.Categories, new KlyChartCategory<Reading>[] { new("v", r => r.Value) { Label = "Value" } })
             .Add(c => c.Culture, culture ?? English)
             .Add(c => c.IndexScale, KlyChartIndexScale.Time);
            configure?.Invoke(p);
        });

    // The x of each marker of the first series, in the order of the hit areas (the order of the axis).
    private static double[] MarkerXs(IRenderedComponent<KlyChart<Reading, DateTime>> cut) =>
        cut.FindAll("[data-hit] path[data-series='0']").Select(m => MarkerX(m.GetAttribute("d")!)).ToArray();

    // A circle marker starts at "M{x - 4} {y}".
    private static double MarkerX(string d) => double.Parse(d[1..d.IndexOf(' ')], CultureInfo.InvariantCulture) + 4;

    private static string[] TickTexts<TItem, TIndex>(IRenderedComponent<KlyChart<TItem, TIndex>> cut) =>
        cut.FindAll("svg > text[text-anchor='middle']").Select(t => t.TextContent).ToArray();

    [Fact]
    public void A_missing_day_leaves_a_gap_as_wide_as_the_time_it_lasts()
    {
        var cut = Chart([new(new(2026, 3, 2), 4), new(new(2026, 3, 3), 6), new(new(2026, 3, 7), 5)]);

        var xs = MarkerXs(cut);
        Assert.Equal(3, xs.Length);
        // Four days between the second and third readings, one between the first two.
        Assert.Equal(4, (xs[2] - xs[1]) / (xs[1] - xs[0]), 3);
    }

    [Fact]
    public void Without_IndexScale_the_rows_keep_even_slots_as_before()
    {
        var cut = Render<KlyChart<Reading, DateTime>>(p => p
            .Add(c => c.Data, [new(new(2026, 3, 2), 4), new(new(2026, 3, 3), 6), new(new(2026, 3, 7), 5)])
            .Add(c => c.Index, r => r.At)
            .Add(c => c.Categories, new KlyChartCategory<Reading>[] { new("v", r => r.Value) }));

        var xs = MarkerXs(cut);
        Assert.Equal(xs[1] - xs[0], xs[2] - xs[1], 3);
    }

    [Fact]
    public void Rows_given_out_of_order_are_joined_and_listed_in_the_order_of_time()
    {
        var cut = Chart([new(new(2026, 3, 7), 5), new(new(2026, 3, 2), 4), new(new(2026, 3, 3), 6)]);

        var xs = MarkerXs(cut);
        Assert.True(xs[0] < xs[1] && xs[1] < xs[2]);
        Assert.Equal(["1", "2", "0"], cut.FindAll("[data-hit]").Select(h => h.GetAttribute("data-index")!).ToArray());
        Assert.Equal(["3/2/2026", "3/3/2026", "3/7/2026"], cut.FindAll("tbody th").Select(t => t.TextContent.Trim()).ToArray());
        // The line goes left to right: the x of its points only grow.
        var line = cut.Find("g[data-series='0'] > path").GetAttribute("d")!;
        Assert.StartsWith("M" + ChartLayout.N(xs[0]), line);
        Assert.Contains("from 3/2/2026 to 3/7/2026", cut.Find("[data-slot=plot]").GetAttribute("aria-label"));
    }

    [Fact]
    public void Ticks_fall_on_whole_days_and_are_labeled_with_the_month_and_day_of_the_culture()
    {
        var data = Enumerable.Range(0, 5).Select(d => new Reading(new DateTime(2026, 3, 2).AddDays(d * 2), d)).ToList();

        Assert.Equal(["Mar 2", "Mar 4", "Mar 6", "Mar 8", "Mar 10"], TickTexts(Chart(data)).Where(t => t.StartsWith("Mar", StringComparison.Ordinal)).Distinct().ToArray());

        var french = Chart(data, culture: new CultureInfo("fr-FR"));
        Assert.Contains("2 mars", TickTexts(french));
    }

    [Fact]
    public void Ticks_of_a_day_are_hours_and_the_tooltip_names_the_time_of_day()
    {
        var data = Enumerable.Range(0, 7).Select(h => new Reading(new DateTime(2026, 3, 2, 8, 0, 0).AddHours(h * 2), h)).ToList();
        var cut = Chart(data);

        // Every three hours from 9:00, in the short time of the culture.
        var ticks = TickTexts(cut);
        Assert.Contains(new DateTime(2026, 3, 2, 9, 0, 0).ToString("t", English), ticks);
        Assert.Contains(new DateTime(2026, 3, 2, 15, 0, 0).ToString("t", English), ticks);
        var first = new DateTime(2026, 3, 2, 8, 0, 0).ToString("g", English);
        Assert.Equal(first, cut.Find("[data-tip='0'] p").TextContent);
        Assert.Equal(first, cut.Find("tbody th").TextContent.Trim());
    }

    [Fact]
    public void A_range_of_several_days_in_hours_names_the_day_at_midnight()
    {
        var ticks = ChartIndexAxis.TimeTicks(new DateTime(2026, 3, 2, 6, 0, 0), new DateTime(2026, 3, 4, 18, 0, 0), 10, English, null);

        Assert.Contains(ticks, t => t.Tick == new DateTime(2026, 3, 3) && t.Label == "Mar 3");
        Assert.Contains(ticks, t => t.Tick == new DateTime(2026, 3, 3, 12, 0, 0) && t.Label == t.Tick.ToString("t", English));
        Assert.Equal("Mar 2", ticks[0].Label);
    }

    [Theory]
    [InlineData(0, 0, 45, 10, "Second")]
    [InlineData(0, 10, 0, 4, "Minute")]
    [InlineData(6, 0, 0, 4, "Hour")]
    [InlineData(72, 0, 0, 4, "Day")]
    public void The_step_of_the_ticks_follows_the_range(int hours, int minutes, int seconds, int target, string unit)
    {
        var start = new DateTime(2026, 3, 2, 9, 0, 0);
        var (found, _) = ChartIndexAxis.StepFor(start, start + new TimeSpan(hours, minutes, seconds), target);

        Assert.Equal(unit, found.ToString());
    }

    [Fact]
    public void Ticks_of_months_name_the_year_on_the_first_one_and_on_January()
    {
        var ticks = ChartIndexAxis.TimeTicks(new DateTime(2025, 10, 1), new DateTime(2026, 3, 1), 8, English, null);

        Assert.Equal(["Oct 2025", "Nov", "Dec", "Jan 2026", "Feb", "Mar"], ticks.Select(t => t.Label).ToArray());
    }

    [Fact]
    public void Ticks_of_weeks_start_on_the_first_day_of_the_week_of_the_culture()
    {
        var from = new DateTime(2026, 3, 1);
        var to = new DateTime(2026, 5, 1);

        Assert.All(ChartIndexAxis.TimeTicks(from, to, 10, English, null), t => Assert.Equal(DayOfWeek.Sunday, t.Tick.DayOfWeek));
        Assert.All(ChartIndexAxis.TimeTicks(from, to, 10, new CultureInfo("fr-FR"), null), t => Assert.Equal(DayOfWeek.Monday, t.Tick.DayOfWeek));
    }

    [Fact]
    public void Ticks_of_years_and_a_format_of_their_own()
    {
        var years = ChartIndexAxis.TimeTicks(new DateTime(2000, 1, 1), new DateTime(2030, 1, 1), 8, English, null);
        Assert.Equal(["2000", "2005", "2010", "2015", "2020", "2025", "2030"], years.Select(t => t.Label).ToArray());

        var formatted = ChartIndexAxis.TimeTicks(new DateTime(2026, 3, 2), new DateTime(2026, 3, 4), 2, English, "dd'.'MM");
        Assert.Equal(["02.03", "03.03", "04.03"], formatted.Select(t => t.Label).ToArray());
    }

    [Fact]
    public void A_single_reading_sits_in_the_middle_of_a_day_around_it()
    {
        var cut = Chart([new(new(2026, 3, 2), 4)]);

        var hit = cut.Find("[data-hit] rect");
        var x = MarkerX(cut.Find("[data-hit] path").GetAttribute("d")!);
        Assert.True(x > 300 && x < 400, $"x = {x}");
        Assert.NotNull(hit);
    }

    [Fact]
    public void TimeGap_breaks_the_line_where_two_readings_are_too_far_apart()
    {
        Reading[] data = [new(new(2026, 3, 2, 9, 0, 0), 1), new(new(2026, 3, 2, 9, 5, 0), 2), new(new(2026, 3, 2, 11, 0, 0), 3), new(new(2026, 3, 2, 11, 5, 0), 4)];

        Assert.Single(Chart(data).FindAll("g[data-series='0'] > path"));
        Assert.Equal(2, Chart(data, p => p.Add(c => c.TimeGap, TimeSpan.FromMinutes(30))).FindAll("g[data-series='0'] > path").Count);
    }

    [Fact]
    public void Bars_on_a_time_axis_are_as_wide_as_the_closest_two_days_allow()
    {
        var cut = Chart([new(new(2026, 3, 2), 4), new(new(2026, 3, 3), 6), new(new(2026, 3, 9), 5)], p => p.Add(c => c.Type, KlyChartType.Bar));

        var bars = cut.FindAll("g[data-series='0'] > rect").Select(r => (X: double.Parse(r.GetAttribute("x")!, CultureInfo.InvariantCulture), W: double.Parse(r.GetAttribute("width")!, CultureInfo.InvariantCulture))).ToList();
        Assert.Equal(3, bars.Count);
        // The first two bars, a day apart, do not overlap; the third stands six days later.
        Assert.True(bars[0].X + bars[0].W < bars[1].X);
        Assert.True(bars[2].X - bars[1].X > 5 * (bars[1].X - bars[0].X));
    }

    [Fact]
    public void DateOnly_and_DateTimeOffset_indexes_are_placed_by_time()
    {
        var days = Render<KlyChart<DateOnly, DateOnly>>(p => p
            .Add(c => c.Data, [new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 2), new DateOnly(2026, 3, 5)])
            .Add(c => c.Index, d => d)
            .Add(c => c.Categories, new KlyChartCategory<DateOnly>[] { new("v", d => d.Day) })
            .Add(c => c.IndexScale, KlyChartIndexScale.Time));
        var dayXs = days.FindAll("[data-hit] path").Select(m => MarkerX(m.GetAttribute("d")!)).ToArray();
        Assert.Equal(3, (dayXs[2] - dayXs[1]) / (dayXs[1] - dayXs[0]), 3);

        // Two offsets: placed by the instant, so 10:00+02:00 comes before 09:30+00:00.
        DateTimeOffset[] moments = [new(2026, 3, 2, 10, 0, 0, TimeSpan.FromHours(2)), new(2026, 3, 2, 9, 30, 0, TimeSpan.Zero), new(2026, 3, 2, 7, 0, 0, TimeSpan.Zero)];
        var offsets = Render<KlyChart<DateTimeOffset, DateTimeOffset>>(p => p
            .Add(c => c.Data, moments)
            .Add(c => c.Index, d => d)
            .Add(c => c.Categories, new KlyChartCategory<DateTimeOffset>[] { new("v", d => d.Hour) })
            .Add(c => c.IndexScale, KlyChartIndexScale.Time));
        Assert.Equal(["2", "0", "1"], offsets.FindAll("[data-hit]").Select(h => h.GetAttribute("data-index")!).ToArray());
    }

    [Fact]
    public void A_row_without_a_date_is_left_out_of_the_drawing_and_kept_in_the_table()
    {
        var cut = Render<KlyChart<(DateTime? At, double V), DateTime?>>(p => p
            .Add(c => c.Data, [(new DateTime(2026, 3, 2), 1.0), (null, 2.0), (new DateTime(2026, 3, 4), 3.0)])
            .Add(c => c.Index, r => r.At)
            .Add(c => c.Categories, new KlyChartCategory<(DateTime? At, double V)>[] { new("v", r => r.V) })
            .Add(c => c.Culture, English)
            .Add(c => c.IndexScale, KlyChartIndexScale.Time));

        Assert.Equal(["0", "2"], cut.FindAll("[data-hit]").Select(h => h.GetAttribute("data-index")!).ToArray());
        Assert.Equal(3, cut.FindAll("tbody tr").Count);
    }

    [Fact]
    public void An_index_the_time_scale_cannot_place_keeps_the_category_axis()
    {
        var cut = Render<KlyChart<string, string>>(p => p
            .Add(c => c.Data, ["a", "b"])
            .Add(c => c.Index, s => s)
            .Add(c => c.Categories, new KlyChartCategory<string>[] { new("v", s => s.Length) })
            .Add(c => c.IndexScale, KlyChartIndexScale.Time));

        Assert.Equal(["a", "b"], cut.FindAll("svg > text[text-anchor='middle']").Select(t => t.TextContent).ToArray());
    }

    [Fact]
    public void A_linear_scale_places_numbers_on_nice_ticks()
    {
        var cut = Render<KlyChart<(double X, double Y), double>>(p => p
            .Add(c => c.Data, [(1.0, 2.0), (2.0, 3.0), (9.5, 1.0)])
            .Add(c => c.Index, r => r.X)
            .Add(c => c.Categories, new KlyChartCategory<(double X, double Y)>[] { new("y", r => r.Y) })
            .Add(c => c.Culture, English)
            .Add(c => c.IndexScale, KlyChartIndexScale.Linear));

        var ticks = TickTexts(cut);
        Assert.Equal("1", ticks[0]);
        Assert.Equal("10", ticks[^1]);
        var xs = cut.FindAll("[data-hit] path").Select(m => MarkerX(m.GetAttribute("d")!)).ToArray();
        Assert.Equal(7.5, (xs[2] - xs[1]) / (xs[1] - xs[0]), 2);
    }
}
