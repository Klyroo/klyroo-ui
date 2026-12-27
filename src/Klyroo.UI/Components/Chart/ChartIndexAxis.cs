using System.Globalization;

namespace Klyroo.UI.Internal;

/// <summary>How the rows of a chart are placed along the index axis.</summary>
internal enum ChartIndexKind
{
    /// <summary>One even slot per row, in the order of the data.</summary>
    Category,

    /// <summary>Each row at its number, on a linear scale.</summary>
    Linear,

    /// <summary>Each row at its date and time, on a linear time scale: uneven gaps stay uneven.</summary>
    Time,
}

/// <summary>
/// The index axis of a chart placed by value (<see cref="ChartIndexKind.Linear"/> or <see cref="ChartIndexKind.Time"/>): the position of each row as a number
/// (a <see cref="DateTime"/> is its <see cref="DateTime.Ticks"/>), the extent of the axis and its ticks. A row whose index has no position is left out of the drawing.
/// </summary>
internal sealed record ChartIndexAxis(ChartIndexKind Kind, IReadOnlyList<double?> Positions, double Min, double Max, IReadOnlyList<(double Value, string Label)> Ticks)
{
    /// <summary>On a time axis, the largest distance between two neighbors that a line or an area still joins, in ticks; farther apart, it breaks.</summary>
    public double? Gap { get; init; }

    /// <summary>The rows that have a position, from the lowest to the highest (rows at the same position keep the order of the data).</summary>
    public IReadOnlyList<int> Order { get; init; } = [];

    /// <summary>The position of a value of the index on a time axis (a date and time in ticks), or of a number on a linear one; null when it has none.</summary>
    public static double? PositionOf(object? index, ChartIndexKind kind, TimeSpan? offset = null) => kind switch
    {
        ChartIndexKind.Time => TimeOf(index, offset) is { } time ? time.Ticks : null,
        ChartIndexKind.Linear => NumberOf(index),
        _ => null,
    };

    /// <summary>A date and time as a clock time: a <see cref="DateTimeOffset"/> in the given offset (that of the first value of the chart), so every value of an axis shares one.</summary>
    public static DateTime? TimeOf(object? index, TimeSpan? offset = null) => index switch
    {
        DateTime date => date,
        DateTimeOffset date => (offset is { } o ? date.ToOffset(o) : date).DateTime,
        DateOnly date => date.ToDateTime(TimeOnly.MinValue),
        _ => null,
    };

    /// <summary>A number of a built-in numeric type as a double, or null (also for a value that is not finite).</summary>
    public static double? NumberOf(object? index)
    {
        double? value = index switch
        {
            double d => d,
            float f => f,
            decimal m => (double)m,
            int i => i,
            long l => l,
            short s => s,
            byte b => b,
            sbyte sb => sb,
            uint ui => ui,
            ulong ul => ul,
            ushort us => us,
            _ => null,
        };
        return value is { } v && double.IsFinite(v) ? v : null;
    }

    /// <summary>Whether a value of the index can be placed on that kind of axis.</summary>
    public static bool Supports(object? index, ChartIndexKind kind) => kind switch
    {
        ChartIndexKind.Time => index is DateTime or DateTimeOffset or DateOnly,
        ChartIndexKind.Linear => NumberOf(index) is not null,
        _ => true,
    };

    /// <summary>
    /// Builds a linear axis over the positions and the extra values (reference lines), rounded out to nice ticks by <paramref name="nice"/> (the nice scale of the
    /// chart that draws it: the SVG one, or the native one, which share this file), with about <paramref name="target"/> of them.
    /// </summary>
    public static ChartIndexAxis Linear(
        IReadOnlyList<double?> positions, IEnumerable<double> extra, int target, Func<double, string> label,
        Func<double, double, int, (double Min, double Max, double Step, List<double> Ticks)> nice)
    {
        var values = positions.Where(p => p is not null).Select(p => p!.Value).Concat(extra.Where(double.IsFinite)).ToList();
        var (min, max) = values.Count == 0 ? (0, 1) : (values.Min(), values.Max());
        var scale = nice(min, max, Math.Max(2, target));
        return new ChartIndexAxis(ChartIndexKind.Linear, positions, scale.Min, scale.Max, scale.Ticks.Select(t => (t, label(t))).ToList())
        {
            Order = SortedRows(positions),
        };
    }

    /// <summary>
    /// Builds a time axis over the positions (ticks of clock times) and the extra values: it spans the values themselves, and its ticks fall on whole
    /// seconds, minutes, hours, days, weeks (from the first day of the week of the culture), months or years, about <paramref name="target"/> of them,
    /// labeled for the culture (a time of day, a day and month, a month, a year) or with <paramref name="format"/> when it is given.
    /// </summary>
    public static ChartIndexAxis Time(IReadOnlyList<double?> positions, IEnumerable<double> extra, int target, CultureInfo culture, string? format, TimeSpan? gap)
    {
        var values = positions.Where(p => p is not null).Select(p => p!.Value).Concat(extra.Where(double.IsFinite)).ToList();
        DateTime min, max;
        if (values.Count == 0)
        {
            min = new DateTime(2000, 1, 1);
            max = min.AddDays(1);
        }
        else
        {
            min = Clock(values.Min());
            max = Clock(values.Max());
            if (max <= min)
            {
                // One moment: a day around a date, an hour around a time of day.
                var half = min.TimeOfDay == TimeSpan.Zero ? TimeSpan.FromDays(1) : TimeSpan.FromHours(1);
                min = min.Ticks >= half.Ticks ? min - half : DateTime.MinValue;
                max = max.Ticks <= DateTime.MaxValue.Ticks - half.Ticks ? max + half : DateTime.MaxValue;
            }
        }
        var ticks = TimeTicks(min, max, Math.Max(2, target), culture, format);
        return new ChartIndexAxis(ChartIndexKind.Time, positions, min.Ticks, max.Ticks, ticks.Select(t => ((double)t.Tick.Ticks, t.Label)).ToList())
        {
            Gap = gap is { Ticks: > 0 } g ? g.Ticks : null,
            Order = SortedRows(positions),
        };
    }

    private static DateTime Clock(double ticks) => new((long)Math.Clamp(ticks, DateTime.MinValue.Ticks, DateTime.MaxValue.Ticks));

    private static List<int> SortedRows(IReadOnlyList<double?> positions) =>
        Enumerable.Range(0, positions.Count).Where(i => positions[i] is not null).OrderBy(i => positions[i]!.Value).ThenBy(i => i).ToList();

    // ---- Time ticks

    internal enum TimeUnit
    {
        Second,
        Minute,
        Hour,
        Day,
        Week,
        Month,
        Year,
    }

    private static readonly (TimeUnit Unit, int Count)[] Steps =
    [
        (TimeUnit.Second, 1), (TimeUnit.Second, 5), (TimeUnit.Second, 15), (TimeUnit.Second, 30),
        (TimeUnit.Minute, 1), (TimeUnit.Minute, 5), (TimeUnit.Minute, 15), (TimeUnit.Minute, 30),
        (TimeUnit.Hour, 1), (TimeUnit.Hour, 3), (TimeUnit.Hour, 6), (TimeUnit.Hour, 12),
        (TimeUnit.Day, 1), (TimeUnit.Day, 2), (TimeUnit.Week, 1),
        (TimeUnit.Month, 1), (TimeUnit.Month, 3), (TimeUnit.Month, 6),
        (TimeUnit.Year, 1), (TimeUnit.Year, 2), (TimeUnit.Year, 5), (TimeUnit.Year, 10), (TimeUnit.Year, 25), (TimeUnit.Year, 50),
        (TimeUnit.Year, 100), (TimeUnit.Year, 250), (TimeUnit.Year, 500), (TimeUnit.Year, 1000),
    ];

    private static double Approximate(TimeUnit unit, int count) => count * unit switch
    {
        TimeUnit.Second => TimeSpan.TicksPerSecond,
        TimeUnit.Minute => TimeSpan.TicksPerMinute,
        TimeUnit.Hour => TimeSpan.TicksPerHour,
        TimeUnit.Day => TimeSpan.TicksPerDay,
        TimeUnit.Week => 7.0 * TimeSpan.TicksPerDay,
        TimeUnit.Month => 30.44 * TimeSpan.TicksPerDay,
        _ => 365.25 * TimeSpan.TicksPerDay,
    };

    /// <summary>The step of the ticks: the smallest of the usual ones that gives at most about <paramref name="target"/> ticks over the range.</summary>
    internal static (TimeUnit Unit, int Count) StepFor(DateTime min, DateTime max, int target)
    {
        var span = (double)(max - min).Ticks;
        foreach (var step in Steps)
        {
            if (span / Approximate(step.Unit, step.Count) <= target) return step;
        }
        return Steps[^1];
    }

    /// <summary>The ticks of a time axis from <paramref name="min"/> to <paramref name="max"/>, both included when they fall on a step, with their labels.</summary>
    internal static List<(DateTime Tick, string Label)> TimeTicks(DateTime min, DateTime max, int target, CultureInfo culture, string? format)
    {
        var (unit, count) = StepFor(min, max, target);
        var ticks = new List<DateTime>();
        var tick = Floor(min, unit, count, culture);
        // A bounded loop: the step was chosen for about target ticks, and a calendar near the ends of DateTime stops.
        for (var guard = 0; guard < 1000 && tick <= max; guard++)
        {
            if (tick >= min) ticks.Add(tick);
            if (Next(tick, unit, count) is not { } next || next <= tick) break;
            tick = next;
        }
        var spansDays = max - min > TimeSpan.FromDays(1) || min.Date != max.Date;
        return ticks.Select((t, i) => (t, format is not null ? t.ToString(format, culture) : Label(t, i == 0, unit, spansDays, culture))).ToList();
    }

    private static DateTime Floor(DateTime value, TimeUnit unit, int count, CultureInfo culture) => unit switch
    {
        TimeUnit.Second => new DateTime(value.Year, value.Month, value.Day, value.Hour, value.Minute, value.Second / count * count),
        TimeUnit.Minute => new DateTime(value.Year, value.Month, value.Day, value.Hour, value.Minute / count * count, 0),
        TimeUnit.Hour => new DateTime(value.Year, value.Month, value.Day, value.Hour / count * count, 0, 0),
        TimeUnit.Day => value.Date,
        TimeUnit.Week => StartOfWeek(value.Date, culture),
        TimeUnit.Month => new DateTime(value.Year, (value.Month - 1) / count * count + 1, 1),
        _ => new DateTime(Math.Max(1, value.Year / count * count), 1, 1),
    };

    private static DateTime StartOfWeek(DateTime day, CultureInfo culture)
    {
        var back = ((int)day.DayOfWeek - (int)culture.DateTimeFormat.FirstDayOfWeek + 7) % 7;
        return day.Ticks >= back * TimeSpan.TicksPerDay ? day.AddDays(-back) : day;
    }

    private static DateTime? Next(DateTime value, TimeUnit unit, int count)
    {
        try
        {
            return unit switch
            {
                TimeUnit.Second => value.AddSeconds(count),
                TimeUnit.Minute => value.AddMinutes(count),
                TimeUnit.Hour => value.AddHours(count),
                TimeUnit.Day => value.AddDays(count),
                TimeUnit.Week => value.AddDays(7),
                TimeUnit.Month => value.AddMonths(count),
                _ => value.AddYears(count),
            };
        }
        catch (ArgumentOutOfRangeException)
        {
            return null;
        }
    }

    // The label of a tick: as short as the step allows, in the patterns of the culture. A tick of a day or a month starts a new one, so it names it.
    private static string Label(DateTime tick, bool first, TimeUnit unit, bool spansDays, CultureInfo culture)
    {
        var dates = culture.DateTimeFormat;
        return unit switch
        {
            TimeUnit.Second => tick.ToString(dates.LongTimePattern, culture),
            TimeUnit.Minute or TimeUnit.Hour => spansDays && (first || tick.TimeOfDay == TimeSpan.Zero)
                ? tick.ToString(ShortMonthDay(dates), culture)
                : tick.ToString(dates.ShortTimePattern, culture),
            TimeUnit.Day or TimeUnit.Week => tick.ToString(ShortMonthDay(dates), culture),
            TimeUnit.Month => first || tick.Month == 1 ? tick.ToString(ShortYearMonth(dates), culture) : tick.ToString("MMM", culture),
            _ => tick.ToString("yyyy", culture),
        };
    }

    // The month and day of the culture with the abbreviated month name: "MMMM d" is "MMM d" in English, "d MMMM" is "d MMM" in French.
    internal static string ShortMonthDay(DateTimeFormatInfo dates) => Abbreviate(dates.MonthDayPattern);

    internal static string ShortYearMonth(DateTimeFormatInfo dates) => Abbreviate(dates.YearMonthPattern);

    private static string Abbreviate(string pattern) => pattern.Contains("MMMM", StringComparison.Ordinal) ? pattern.Replace("MMMM", "MMM", StringComparison.Ordinal) : pattern;
}
