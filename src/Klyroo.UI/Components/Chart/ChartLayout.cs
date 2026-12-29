using System.Globalization;
using System.Text;

namespace Klyroo.UI.Internal;

internal readonly record struct ChartTick(double Value, double Position, string Label);

internal readonly record struct ChartLabel(double Position, string Text);

internal readonly record struct ChartLine(double X1, double Y1, double X2, double Y2, bool Zero);

/// <summary>A value as drawn: its row, its center and, on a scatter chart, the radius of its mark.</summary>
internal readonly record struct ChartPoint(int Row, double X, double Y, double R = 4);

internal readonly record struct ChartBar(int Row, double X, double Y, double Width, double Height);

internal readonly record struct ChartHit(int Row, double X, double Y, double Width, double Height);

internal readonly record struct ChartSlice(int Row, string Path, double Value, double Fraction);

/// <summary>A reference line or band to draw, as asked.</summary>
/// <param name="Source">The position of the reference in the list it came from.</param>
/// <param name="OnIndex">On the index axis rather than the value axis.</param>
/// <param name="From">One end: a value, a position on an index axis placed by value, or on a category axis a row number.</param>
/// <param name="To">The other end; the same as <paramref name="From"/> for a line.</param>
/// <param name="Band">A band rather than a line.</param>
internal readonly record struct ChartReferenceInput(int Source, bool OnIndex, double From, double To, bool Band);

/// <summary>A reference as drawn: a rectangle of the plot, of no width or no height for a line.</summary>
/// <param name="Source">The position of the reference among those of the chart.</param>
/// <param name="Band">A band rather than a line.</param>
/// <param name="Across">It spans the plot from left to right (a line or band of the vertical axis); otherwise from top to bottom.</param>
/// <param name="X">The left of the rectangle.</param>
/// <param name="Y">The top of the rectangle.</param>
/// <param name="Width">The width of the rectangle.</param>
/// <param name="Height">The height of the rectangle.</param>
internal readonly record struct ChartReferenceShape(int Source, bool Band, bool Across, double X, double Y, double Width, double Height);

internal sealed class ChartSeriesShape
{
    /// <summary>Line paths, one per run of values without a gap.</summary>
    public List<string> Lines { get; } = [];

    /// <summary>Filled paths of an area chart, one per run.</summary>
    public List<string> Areas { get; } = [];
    public List<ChartPoint> Points { get; } = [];
    public List<ChartBar> Bars { get; } = [];
}

/// <summary>Everything an SVG chart draws, computed from the data: scales, ticks, shapes. No markup, so it can be tested alone.</summary>
internal sealed class ChartLayout
{
    private const double LabelChar = 6.2;
    private const double MaxBar = 56;

    public double Width { get; private init; }
    public double Height { get; private init; }
    public double Left { get; private set; }
    public double Top { get; private set; }
    public double Right { get; private set; }
    public double Bottom { get; private set; }

    /// <summary>Bars lie along the x axis instead of the y axis; the index axis is then vertical.</summary>
    public bool Horizontal { get; private init; }
    public List<ChartTick> ValueTicks { get; } = [];
    public List<ChartLabel> IndexLabels { get; } = [];
    public List<ChartLine> GridLines { get; } = [];
    public List<ChartSeriesShape> Series { get; } = [];
    public List<ChartHit> Hits { get; } = [];
    public List<ChartSlice> Slices { get; } = [];

    /// <summary>The reference lines and bands, in the order they were given; one outside the plot is left out.</summary>
    public List<ChartReferenceShape> References { get; } = [];
    public double CenterX { get; private set; }
    public double CenterY { get; private set; }
    public double Radius { get; private set; }
    public double InnerRadius { get; private set; }

    /// <summary>The value range the axis covers, after rounding out to nice ticks.</summary>
    public double DomainMin { get; private set; }
    public double DomainMax { get; private set; }

    /// <summary>Position along the value axis (y for vertical charts, x for horizontal bars).</summary>
    public double ValuePosition(double value)
    {
        // The direct span, unless it overflows: halving would turn subnormal values into zeros (0 / 0 is NaN).
        var span = DomainMax - DomainMin;
        double t;
        if (double.IsFinite(span))
        {
            t = span > 0 ? (value - DomainMin) / span : 0.5;
        }
        else
        {
            t = (value / 2 - DomainMin / 2) / (DomainMax / 2 - DomainMin / 2);
        }
        // A range that cannot be told apart places every value in the middle, at a coordinate that is always finite.
        if (!double.IsFinite(t)) t = 0.5;
        return Horizontal ? Left + t * (Right - Left) : Bottom - t * (Bottom - Top);
    }

    public static ChartLayout Build(
        KlyChartType type,
        bool horizontal,
        bool stacked,
        KlyChartCurve curve,
        IReadOnlyList<string> index,
        IReadOnlyList<IReadOnlyList<double?>> values,
        double width,
        double height,
        bool xAxis,
        bool yAxis,
        bool hasXTitle,
        bool hasYTitle,
        double thickness,
        Func<double, string> format,
        ChartIndexAxis? indexAxis = null,
        IReadOnlyList<IReadOnlyList<double?>?>? sizes = null,
        IReadOnlyList<ChartReferenceInput>? references = null)
    {
        var layout = new ChartLayout
        {
            Width = width,
            Height = height,
            Horizontal = type == KlyChartType.Bar && horizontal,
        };
        if (type == KlyChartType.Donut)
        {
            layout.BuildDonut(values.Count == 0 ? [] : values[0], thickness);
        }
        else
        {
            var axis = indexAxis is { Kind: not ChartIndexKind.Category } && indexAxis.Positions.Count == index.Count ? indexAxis : null;
            var referenced = references ?? [];
            if (type == KlyChartType.Scatter)
            {
                layout.BuildScatter(index, values, sizes, xAxis, yAxis, hasXTitle, hasYTitle, format, axis, referenced);
            }
            else
            {
                layout.BuildCartesian(type, stacked && type != KlyChartType.Line, curve, index, values, xAxis, yAxis, hasXTitle, hasYTitle, format, axis, referenced);
            }
        }
        return layout;
    }

    // ---- Scale

    /// <summary>The most ticks an axis gets; a range that would need more, or whose ticks double precision cannot tell apart, gets its two ends.</summary>
    private const int MaxTicks = 1000;

    /// <summary>Rounds a range out to ticks on 1, 2 or 5 times a power of ten.</summary>
    public static (double Min, double Max, double Step, List<double> Ticks) NiceScale(double min, double max, int target = 5)
    {
        if (!double.IsFinite(min) || !double.IsFinite(max))
        {
            min = 0;
            max = 1;
        }
        if (!(max > min))
        {
            if (min == 0)
            {
                max = 1;
            }
            else
            {
                var pad = Math.Abs(min) * 0.1;
                min = Math.Max(min - pad, -double.MaxValue);
                max = Math.Min(max + pad, double.MaxValue);
            }
        }
        // The difference of two finite doubles can overflow: divide first then.
        var raw = (max - min) / target;
        if (!double.IsFinite(raw))
        {
            raw = max / target - min / target;
        }
        if (raw > 0 && double.IsFinite(raw))
        {
            var magnitude = Math.Pow(10, Math.Floor(Math.Log10(raw)));
            var normal = raw / magnitude;
            var step = (normal <= 1.5 ? 1 : normal <= 3 ? 2 : normal <= 7 ? 5 : 10) * magnitude;
            var first = Math.Floor(min / step + 1e-9);
            var last = Math.Ceiling(max / step - 1e-9);
            var count = last - first;
            if (step > 0 && double.IsFinite(step) && double.IsFinite(count) && count < MaxTicks)
            {
                // An integer counter: a double one stops moving once it passes 2^53.
                var ticks = new List<double>((int)count + 1);
                for (var k = 0; k <= (int)count; k++)
                {
                    ticks.Add(Math.Round((first + k) * step, 10));
                }
                if (ticks.All(double.IsFinite) && ticks.Zip(ticks.Skip(1), (x, y) => y > x).All(ok => ok))
                {
                    return (ticks[0], ticks[^1], step, ticks);
                }
            }
        }
        // Too many ticks, or ticks that cannot be told apart or represented: the two ends of the range.
        var span = max - min;
        return (min, max, double.IsFinite(span) ? span : double.MaxValue, [min, max]);
    }

    // ---- Cartesian charts (line, area, bar)

    private void BuildCartesian(
        KlyChartType type, bool stacked, KlyChartCurve curve, IReadOnlyList<string> index, IReadOnlyList<IReadOnlyList<double?>> values,
        bool xAxis, bool yAxis, bool hasXTitle, bool hasYTitle, Func<double, string> format, ChartIndexAxis? axis, IReadOnlyList<ChartReferenceInput> references)
    {
        var n = index.Count;
        var k = values.Count;
        for (var s = 0; s < k; s++)
        {
            Series.Add(new ChartSeriesShape());
        }

        // Extents of every value along the value axis. Stacked segments sit on the running totals of their row;
        // "edge" is the end of the segment that carries the value (where a line or the top of an area goes).
        var lo = new double[k, n];
        var hi = new double[k, n];
        var edge = new double[k, n];
        var positive = new double[n];
        var negative = new double[n];
        double min = double.PositiveInfinity, max = double.NegativeInfinity;
        for (var s = 0; s < k; s++)
        {
            for (var i = 0; i < n; i++)
            {
                var v = values[s][i] ?? (stacked ? 0 : double.NaN);
                // A row the index axis cannot place is not drawn, so it does not stretch the value axis either.
                if (double.IsNaN(v) || double.IsInfinity(v) || axis is not null && axis.Positions[i] is null)
                {
                    lo[s, i] = hi[s, i] = edge[s, i] = double.NaN;
                    continue;
                }
                if (stacked)
                {
                    if (v >= 0)
                    {
                        lo[s, i] = positive[i];
                        hi[s, i] = positive[i] += v;
                        edge[s, i] = hi[s, i];
                    }
                    else
                    {
                        hi[s, i] = negative[i];
                        lo[s, i] = negative[i] += v;
                        edge[s, i] = lo[s, i];
                    }
                }
                else
                {
                    edge[s, i] = v;
                    lo[s, i] = type == KlyChartType.Line ? v : Math.Min(0, v);
                    hi[s, i] = type == KlyChartType.Line ? v : Math.Max(0, v);
                }
                min = Math.Min(min, lo[s, i]);
                max = Math.Max(max, hi[s, i]);
            }
        }
        // A reference line of the value axis stretches it, so a target above every value is still drawn.
        foreach (var reference in references.Where(r => !r.OnIndex))
        {
            foreach (var v in new[] { reference.From, reference.To }.Where(double.IsFinite))
            {
                min = Math.Min(min, v);
                max = Math.Max(max, v);
            }
        }
        if (double.IsInfinity(min))
        {
            min = 0;
            max = 1;
        }
        else if (type != KlyChartType.Line)
        {
            min = Math.Min(min, 0);
            max = Math.Max(max, 0);
        }
        var scale = NiceScale(min, max);
        DomainMin = scale.Min;
        DomainMax = scale.Max;

        var tickLabels = scale.Ticks.Select(format).ToList();
        var valueLabelWidth = tickLabels.Max(t => t.Length) * LabelChar + 10;
        var indexTexts = axis is null ? index : axis.Ticks.Select(t => t.Label).ToList();
        var indexLabelWidth = indexTexts.Count == 0 ? 0 : Math.Min(160, indexTexts.Max(t => t.Length) * LabelChar + 10);

        const double titleSpace = 18;
        if (Horizontal)
        {
            Left = (xAxis ? indexLabelWidth : 0) + 8 + (hasXTitle ? titleSpace : 0);
            Bottom = Height - ((yAxis ? 22 : 6) + (hasYTitle ? titleSpace : 0));
        }
        else
        {
            Left = (yAxis ? valueLabelWidth : 0) + 8 + (hasYTitle ? titleSpace : 0);
            Bottom = Height - ((xAxis ? 22 : 6) + (hasXTitle ? titleSpace : 0));
        }
        Top = 10;
        Right = Width - 14;

        foreach (var tick in scale.Ticks)
        {
            var position = ValuePosition(tick);
            ValueTicks.Add(new ChartTick(tick, position, format(tick)));
            var zero = tick == 0 && scale.Min < 0;
            GridLines.Add(Horizontal ? new ChartLine(position, Top, position, Bottom, zero) : new ChartLine(Left, position, Right, position, zero));
        }

        if (n == 0)
        {
            AddReferences(references, null, [], []);
            return;
        }

        // Position of each row along the index axis, the band each row owns (where the pointer finds it) and the room of a group of bars.
        var span = Horizontal ? Bottom - Top : Right - Left;
        var start = Horizontal ? Top : Left;
        var centers = new double[n];
        var bands = new (double From, double To)[n];
        var bars = new (double From, double To)[n];
        IReadOnlyList<int> rows;
        if (axis is not null)
        {
            rows = PlaceByValue(type, axis, start, span, centers, bands, bars, indexTexts);
        }
        else
        {
            rows = Enumerable.Range(0, n).ToList();
            PlaceCategories(type, index, start, span, centers, bands);
            bars = bands;
        }

        foreach (var i in rows)
        {
            var (from, to) = bands[i];
            Hits.Add(Horizontal ? new ChartHit(i, Left, from, Right - Left, to - from) : new ChartHit(i, from, Top, to - from, Bottom - Top));
        }
        AddReferences(references, axis is null ? null : _place, centers, bands);

        if (type == KlyChartType.Bar)
        {
            BuildBars(stacked, lo, hi, values, bars, rows);
            return;
        }

        // On a time axis, two neighbors farther apart than the gap are not joined.
        Func<int, int, bool>? breaks = axis?.Gap is { } gap ? (a, b) => axis.Positions[b]!.Value - axis.Positions[a]!.Value > gap : null;
        for (var s = 0; s < k; s++)
        {
            BuildLine(type == KlyChartType.Area, curve, Series[s], s, rows, centers, lo, hi, edge, stacked, breaks);
        }
    }

    // ---- Scatter

    /// <summary>The smallest and the largest radius of a mark of a scatter chart. Without sizes every mark has the smallest.</summary>
    internal const double MinRadius = 4;
    private const double MaxRadius = 28;

    private void BuildScatter(
        IReadOnlyList<string> index, IReadOnlyList<IReadOnlyList<double?>> values, IReadOnlyList<IReadOnlyList<double?>?>? sizes,
        bool xAxis, bool yAxis, bool hasXTitle, bool hasYTitle, Func<double, string> format, ChartIndexAxis? axis, IReadOnlyList<ChartReferenceInput> references)
    {
        var n = index.Count;
        var k = values.Count;
        for (var s = 0; s < k; s++)
        {
            Series.Add(new ChartSeriesShape());
        }
        bool Placed(int i) => axis is null || axis.Positions[i] is not null;

        // The value axis fits the values: a scatter chart shows a relation, not an amount, so it need not start at zero.
        var present = new List<double>();
        for (var s = 0; s < k; s++)
        {
            for (var i = 0; i < n; i++)
            {
                if (values[s][i] is { } v && double.IsFinite(v) && Placed(i)) present.Add(v);
            }
        }
        present.AddRange(references.Where(r => !r.OnIndex).SelectMany(r => new[] { r.From, r.To }).Where(double.IsFinite));
        var scale = present.Count == 0 ? NiceScale(0, 1) : NiceScale(present.Min(), present.Max());
        DomainMin = scale.Min;
        DomainMax = scale.Max;

        var valueLabelWidth = scale.Ticks.Select(format).Max(t => t.Length) * LabelChar + 10;
        Left = (yAxis ? valueLabelWidth : 0) + 8 + (hasYTitle ? 18 : 0);
        Bottom = Height - ((xAxis ? 22 : 6) + (hasXTitle ? 18 : 0));
        Top = 10;
        Right = Width - 14;
        foreach (var tick in scale.Ticks)
        {
            var position = ValuePosition(tick);
            ValueTicks.Add(new ChartTick(tick, position, format(tick)));
            GridLines.Add(new ChartLine(Left, position, Right, position, tick == 0 && scale.Min < 0));
        }
        if (n == 0)
        {
            AddReferences(references, null, [], []);
            return;
        }

        var span = Right - Left;
        var centers = new double[n];
        var bands = new (double From, double To)[n];
        IReadOnlyList<int> rows;
        if (axis is not null)
        {
            rows = PlaceByValue(KlyChartType.Scatter, axis, Left, span, centers, bands, new (double From, double To)[n], axis.Ticks.Select(t => t.Label).ToList());
            // A grid across as well as up: the position of a mark is read on both axes.
            foreach (var label in IndexLabels)
            {
                GridLines.Add(new ChartLine(label.Position, Top, label.Position, Bottom, false));
            }
        }
        else
        {
            rows = Enumerable.Range(0, n).ToList();
            PlaceCategories(KlyChartType.Scatter, index, Left, span, centers, bands);
        }
        AddReferences(references, axis is null ? null : _place, centers, bands);

        // The area of a bubble follows its size: the radius grows with the square root, from the smallest mark to one that still leaves the plot readable.
        var largest = Math.Clamp(Math.Min(Right - Left, Bottom - Top) / 10, MinRadius * 2, MaxRadius);
        var known = sizes?.Where(z => z is not null).SelectMany(z => z!).Where(z => z is > 0 && double.IsFinite(z.Value)).Select(z => Math.Sqrt(z!.Value)).ToList() ?? [];
        var (low, high) = known.Count == 0 ? (0.0, 0.0) : (known.Min(), known.Max());
        double Radius(int s, int i)
        {
            if (sizes is null || s >= sizes.Count || sizes[s] is not { } own || i >= own.Count || own[i] is not { } size || !(size > 0) || !double.IsFinite(size)) return MinRadius;
            var root = Math.Sqrt(size);
            // Equal sizes all get the middle radius; otherwise the smallest size gets a third of the largest bubble.
            var t = high > low ? (root - low) / (high - low) : 0.5;
            return largest / 3 + t * (largest - largest / 3);
        }

        var hits = new List<(ChartHit Hit, double Y)>();
        foreach (var i in rows)
        {
            double x0 = double.MaxValue, y0 = double.MaxValue, x1 = double.MinValue, y1 = double.MinValue;
            for (var s = 0; s < k; s++)
            {
                if (values[s][i] is not { } v || !double.IsFinite(v)) continue;
                var y = ValuePosition(v);
                var r = Radius(s, i);
                Series[s].Points.Add(new ChartPoint(i, centers[i], y, r));
                x0 = Math.Min(x0, centers[i] - r);
                x1 = Math.Max(x1, centers[i] + r);
                y0 = Math.Min(y0, y - r);
                y1 = Math.Max(y1, y + r);
            }
            if (x0 <= x1) hits.Add((new ChartHit(i, x0, y0, x1 - x0, y1 - y0), (y0 + y1) / 2));
        }
        // The arrow keys go through the marks from left to right, and from top to bottom where they share a position.
        Hits.AddRange(hits.OrderBy(h => h.Hit.X + h.Hit.Width / 2).ThenBy(h => h.Y).Select(h => h.Hit));
    }

    // ---- Reference lines and bands

    // The position of a value of an index axis placed by value, once the rows are placed.
    private Func<double, double>? _place;

    /// <summary>
    /// Places the references on the plot: a value at its position on the value axis, an index at its position on an axis placed by value (<paramref name="place"/>) or,
    /// on a category axis, at the middle of its row (a line) or over the slots of its rows (a band). What falls outside the plot is clipped, a line outside it left out.
    /// </summary>
    private void AddReferences(IReadOnlyList<ChartReferenceInput> references, Func<double, double>? place, double[] centers, (double From, double To)[] bands)
    {
        foreach (var r in references)
        {
            double a, b;
            if (!r.OnIndex)
            {
                if (!double.IsFinite(r.From) || !double.IsFinite(r.To)) continue;
                a = ValuePosition(r.From);
                b = ValuePosition(r.To);
            }
            else if (place is not null)
            {
                a = place(r.From);
                b = place(r.To);
            }
            else
            {
                var from = (int)r.From;
                var to = (int)r.To;
                if (from < 0 || to < 0 || from >= centers.Length || to >= centers.Length) continue;
                if (!r.Band)
                {
                    a = b = centers[from];
                }
                else
                {
                    a = bands[Math.Min(from, to)].From;
                    b = bands[Math.Max(from, to)].To;
                }
            }
            if (!double.IsFinite(a) || !double.IsFinite(b)) continue;
            var (lo, hi) = (Math.Min(a, b), Math.Max(a, b));
            // A value of the index runs across the chart, unless the bars lie down; a value of the value axis the other way round.
            var alongX = r.OnIndex != Horizontal;
            var (min, max) = alongX ? (Left, Right) : (Top, Bottom);
            if (hi < min - 0.5 || lo > max + 0.5) continue;
            lo = Math.Clamp(lo, min, max);
            hi = Math.Clamp(hi, min, max);
            References.Add(alongX
                ? new ChartReferenceShape(r.Source, r.Band, false, lo, Top, hi - lo, Bottom - Top)
                : new ChartReferenceShape(r.Source, r.Band, true, Left, lo, Right - Left, hi - lo));
        }
    }

    // One even slot per row, in the order of the data; the labels are the rows, thinned so they do not overlap.
    private void PlaceCategories(KlyChartType type, IReadOnlyList<string> index, double start, double span, double[] centers, (double From, double To)[] bands)
    {
        var n = index.Count;
        double spacing;
        if (type == KlyChartType.Bar)
        {
            spacing = span / n;
            for (var i = 0; i < n; i++)
            {
                centers[i] = start + spacing * (i + 0.5);
                bands[i] = (start + spacing * i, start + spacing * (i + 1));
            }
        }
        else
        {
            var pad = Math.Min(24, span / (2 * n));
            spacing = n > 1 ? (span - 2 * pad) / (n - 1) : span;
            for (var i = 0; i < n; i++)
            {
                centers[i] = n > 1 ? start + pad + spacing * i : start + span / 2;
            }
            for (var i = 0; i < n; i++)
            {
                var from = i == 0 ? start : (centers[i - 1] + centers[i]) / 2;
                var to = i == n - 1 ? start + span : (centers[i] + centers[i + 1]) / 2;
                bands[i] = (from, to);
            }
        }

        // Index labels, thinned so they do not overlap.
        var needed = Horizontal ? 16 : Math.Min(index.Max(t => t.Length), 24) * LabelChar + 8;
        var every = Math.Max(1, (int)Math.Ceiling(needed / Math.Max(spacing, 1)));
        for (var i = 0; i < n; i += every)
        {
            IndexLabels.Add(new ChartLabel(centers[i], index[i]));
        }
    }

    /// <summary>The scale of an index axis placed by value: from the lowest to the highest value of the axis, inside a padding that leaves room for the end bars.</summary>
    private Func<double, double> IndexScale(ChartIndexAxis axis, double start, double span, double pad) =>
        value => start + pad + (axis.Max > axis.Min ? (value - axis.Min) / (axis.Max - axis.Min) : 0.5) * (span - 2 * pad);

    // Each row at its value: neighbors far apart stay far apart. The labels are the ticks of the axis. Returns the rows that have a position, in order.
    private List<int> PlaceByValue(
        KlyChartType type, ChartIndexAxis axis, double start, double span, double[] centers, (double From, double To)[] bands, (double From, double To)[] bars,
        IReadOnlyList<string> tickTexts)
    {
        var rows = axis.Order.Where(i => i < centers.Length).ToList();
        var range = axis.Max - axis.Min;
        double pad;
        double width = 0;
        if (type == KlyChartType.Bar)
        {
            // The bars of a row are as wide as the closest two rows allow, and the ends keep half of that so the first and last bars fit.
            var gap = 1.0;
            for (var j = 1; j < rows.Count; j++)
            {
                var d = range > 0 ? (axis.Positions[rows[j]]!.Value - axis.Positions[rows[j - 1]]!.Value) / range : 0;
                if (d > 0) gap = Math.Min(gap, d);
            }
            pad = span * gap / (2 * (1 + gap));
            width = (span - 2 * pad) * gap;
        }
        else
        {
            pad = Math.Min(24, span / 8);
        }
        var place = IndexScale(axis, start, span, pad);
        _place = place;
        for (var i = 0; i < centers.Length; i++)
        {
            centers[i] = axis.Positions[i] is { } p ? place(p) : double.NaN;
        }
        for (var j = 0; j < rows.Count; j++)
        {
            var i = rows[j];
            var from = j == 0 ? start : (centers[rows[j - 1]] + centers[i]) / 2;
            var to = j == rows.Count - 1 ? start + span : (centers[i] + centers[rows[j + 1]]) / 2;
            bands[i] = (from, to);
            bars[i] = (centers[i] - width / 2, centers[i] + width / 2);
        }

        // The ticks inside the axis, thinned when their labels would overlap.
        var ticks = axis.Ticks.Select(t => (Position: place(t.Value), t.Label)).Where(t => t.Position >= start - 0.5 && t.Position <= start + span + 0.5).ToList();
        var spacing = ticks.Count > 1 ? Math.Abs(ticks[1].Position - ticks[0].Position) : span;
        var needed = Horizontal ? 16 : Math.Min(tickTexts.Count == 0 ? 0 : tickTexts.Max(t => t.Length), 24) * LabelChar + 8;
        var every = Math.Max(1, (int)Math.Ceiling(needed / Math.Max(spacing, 1)));
        for (var j = 0; j < ticks.Count; j += every)
        {
            IndexLabels.Add(new ChartLabel(ticks[j].Position, ticks[j].Label));
        }
        return rows;
    }

    private void BuildBars(bool stacked, double[,] lo, double[,] hi, IReadOnlyList<IReadOnlyList<double?>> values, (double From, double To)[] bands, IReadOnlyList<int> rows)
    {
        var k = values.Count;
        foreach (var i in rows)
        {
            var (from, to) = bands[i];
            var group = (to - from) * 0.7;
            var each = Math.Max(1, Math.Min(MaxBar, stacked ? group : group / Math.Max(k, 1) - 2));
            var total = stacked ? each : each * k + 2 * (k - 1);
            var origin = (from + to) / 2 - total / 2;
            for (var s = 0; s < k; s++)
            {
                if (double.IsNaN(lo[s, i]) || values[s][i] is null)
                {
                    continue;
                }
                var u0 = stacked ? origin : origin + s * (each + 2);
                var a = ValuePosition(lo[s, i]);
                var b = ValuePosition(hi[s, i]);
                // A bar of value 0 would vanish; keep a visible sliver so its value stays reachable.
                var size = Math.Max(Math.Abs(a - b), 1);
                Series[s].Bars.Add(Horizontal
                    ? new ChartBar(i, Math.Min(a, b), u0, size, each)
                    : new ChartBar(i, u0, Math.Min(a, b), each, size));
            }
        }
    }

    private void BuildLine(
        bool area, KlyChartCurve curve, ChartSeriesShape shape, int s, IReadOnlyList<int> rows, double[] centers, double[,] lo, double[,] hi, double[,] edge, bool stacked,
        Func<int, int, bool>? breaks)
    {
        var upper = new List<(double X, double Y)>();
        var lower = new List<(double X, double Y)>();
        var baseline = ValuePosition(Math.Clamp(0, DomainMin, DomainMax));

        void Flush()
        {
            if (upper.Count == 0)
            {
                return;
            }
            shape.Lines.Add(CurvePath(upper, curve));
            if (area)
            {
                lower.Reverse();
                shape.Areas.Add(CurvePath(upper, curve) + " L" + CurvePath(lower, curve)[1..] + " Z");
            }
            upper.Clear();
            lower.Clear();
        }

        var previous = -1;
        foreach (var i in rows)
        {
            if (double.IsNaN(edge[s, i]))
            {
                Flush();
                previous = -1;
                continue;
            }
            if (previous >= 0 && breaks is not null && breaks(previous, i))
            {
                Flush();
            }
            previous = i;
            var y = ValuePosition(edge[s, i]);
            upper.Add((centers[i], y));
            // Stacked: the other end of the segment, where the running total stood before this value.
            lower.Add((centers[i], stacked ? ValuePosition(edge[s, i] == hi[s, i] ? lo[s, i] : hi[s, i]) : baseline));
            shape.Points.Add(new ChartPoint(i, centers[i], y));
        }
        Flush();
    }

    // ---- Paths

    internal static string N(double value)
    {
        Span<char> text = stackalloc char[24];
        return TryWrite(value, text, out var written) ? new string(text[..written]) : Slow(value);
    }

    /// <summary>A coordinate inside an interpolated string, written in place: a path has several, for each point of each series.</summary>
    internal readonly struct Coordinate(double value) : ISpanFormattable
    {
        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        {
            if (TryWrite(value, destination, out charsWritten)) return true;
            var text = Slow(value);
            if (!text.TryCopyTo(destination)) return false;
            charsWritten = text.Length;
            return true;
        }

        public string ToString(string? format, IFormatProvider? formatProvider) => N(value);

        public override string ToString() => N(value);
    }

    private static string Slow(double value) => Math.Round(value, 2).ToString("0.##", CultureInfo.InvariantCulture);

    // The text of Slow for the size of a drawing, from the whole number of hundredths: a chart writes thousands of coordinates, and reading a custom format costs more than the digits.
    private static bool TryWrite(double value, Span<char> text, out int written)
    {
        written = 0;
        if (!(Math.Abs(value) < 1e9) || text.Length < 16) return false;
        // The value is rounded first, as Slow does: rounding value * 100 instead gives the other neighbor for some halves.
        var hundredths = (long)Math.Round(Math.Round(value, 2) * 100);
        if (double.IsNegative(value)) text[written++] = '-';
        hundredths = Math.Abs(hundredths);
        var (whole, rest) = Math.DivRem(hundredths, 100);
        whole.TryFormat(text[written..], out var digits, default, CultureInfo.InvariantCulture);
        written += digits;
        if (rest == 0) return true;
        text[written++] = '.';
        text[written++] = (char)('0' + rest / 10);
        if (rest % 10 != 0) text[written++] = (char)('0' + rest % 10);
        return true;
    }

    /// <summary>An SVG path through the points: straight, stepped or a smooth monotone curve.</summary>
    public static string CurvePath(IReadOnlyList<(double X, double Y)> points, KlyChartCurve curve)
    {
        if (points.Count == 0)
        {
            return "";
        }
        var sb = new StringBuilder();
        sb.Append('M').Append(N(points[0].X)).Append(' ').Append(N(points[0].Y));
        if (points.Count == 1)
        {
            // A single value still needs a segment to take a stroke.
            sb.Append("h0");
            return sb.ToString();
        }
        if (curve == KlyChartCurve.Monotone && points.Count > 2)
        {
            var t = Tangents(points);
            for (var i = 0; i < points.Count - 1; i++)
            {
                var (x0, y0) = points[i];
                var (x1, y1) = points[i + 1];
                var dx = (x1 - x0) / 3;
                sb.Append(" C").Append(N(x0 + dx)).Append(' ').Append(N(y0 + dx * t[i]))
                  .Append(' ').Append(N(x1 - dx)).Append(' ').Append(N(y1 - dx * t[i + 1]))
                  .Append(' ').Append(N(x1)).Append(' ').Append(N(y1));
            }
            return sb.ToString();
        }
        for (var i = 1; i < points.Count; i++)
        {
            var (x, y) = points[i];
            if (curve == KlyChartCurve.Step)
            {
                var mid = (points[i - 1].X + x) / 2;
                sb.Append(" L").Append(N(mid)).Append(' ').Append(N(points[i - 1].Y))
                  .Append(" L").Append(N(mid)).Append(' ').Append(N(y));
            }
            sb.Append(" L").Append(N(x)).Append(' ').Append(N(y));
        }
        return sb.ToString();
    }

    // Monotone cubic tangents (Fritsch and Carlson), as in d3's monotoneX.
    private static double[] Tangents(IReadOnlyList<(double X, double Y)> p)
    {
        var n = p.Count;
        var t = new double[n];
        double Slope(int i) => p[i + 1].X == p[i].X ? 0 : (p[i + 1].Y - p[i].Y) / (p[i + 1].X - p[i].X);
        for (var i = 1; i < n - 1; i++)
        {
            double s0 = Slope(i - 1), s1 = Slope(i);
            double h0 = p[i].X - p[i - 1].X, h1 = p[i + 1].X - p[i].X;
            var q = h0 + h1 == 0 ? 0 : (s0 * h1 + s1 * h0) / (h0 + h1);
            t[i] = (Math.Sign(s0) + Math.Sign(s1)) * Math.Min(Math.Min(Math.Abs(s0), Math.Abs(s1)), 0.5 * Math.Abs(q));
        }
        t[0] = EndTangent(p[0], p[1], t[1]);
        t[n - 1] = EndTangent(p[n - 1], p[n - 2], t[n - 2]);
        return t;
    }

    private static double EndTangent((double X, double Y) a, (double X, double Y) b, double inner)
    {
        var h = b.X - a.X;
        return h == 0 ? inner : (3 * (b.Y - a.Y) / h - inner) / 2;
    }

    // ---- Donut

    private void BuildDonut(IReadOnlyList<double?> values, double thickness)
    {
        CenterX = Width / 2;
        CenterY = Height / 2;
        Radius = Math.Max(10, Math.Min(Width, Height) / 2 - 6);
        InnerRadius = Math.Max(0, Radius - Math.Max(thickness, 1));
        var amounts = values.Select(v => v is > 0 && double.IsFinite(v.Value) ? v.Value : 0).ToArray();
        var total = amounts.Sum();
        var angle = -Math.PI / 2;
        for (var i = 0; i < amounts.Length; i++)
        {
            if (total <= 0 || amounts[i] <= 0)
            {
                continue;
            }
            var fraction = amounts[i] / total;
            var sweep = fraction * Math.PI * 2;
            Slices.Add(new ChartSlice(i, SlicePath(angle, sweep), amounts[i], fraction));
            angle += sweep;
        }
    }

    private string SlicePath(double start, double sweep) =>
        // A slice that is the whole ring is drawn as two halves: one arc cannot start and end on the same point.
        sweep >= Math.PI * 2 - 1e-6 ? Ring(start, Math.PI) + " " + Ring(start + Math.PI, Math.PI) : Ring(start, sweep);

    private string Ring(double start, double sweep)
    {
        var end = start + sweep;
        var large = sweep > Math.PI ? 1 : 0;
        string P(double r, double a) => $"{N(CenterX + r * Math.Cos(a))} {N(CenterY + r * Math.Sin(a))}";
        var outer = $"M{P(Radius, start)} A{N(Radius)} {N(Radius)} 0 {large} 1 {P(Radius, end)}";
        if (InnerRadius <= 0.5)
        {
            return outer + $" L{N(CenterX)} {N(CenterY)} Z";
        }
        return outer + $" L{P(InnerRadius, end)} A{N(InnerRadius)} {N(InnerRadius)} 0 {large} 0 {P(InnerRadius, start)} Z";
    }
}
