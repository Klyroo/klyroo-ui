namespace Klyroo.UI.Maui;

/// <summary>How <see cref="KlyChart{TItem, TIndex}"/> places its rows along the index axis (<c>IndexScale</c>).</summary>
public enum KlyChartIndexScale
{
    /// <summary>One even slot per row, in the order of the data, each labeled with its index.</summary>
    Category,

    /// <summary>Each row at its number (an index of a built-in numeric type) on a linear scale rounded out to nice ticks, joined from the lowest to the highest.</summary>
    Linear,

    /// <summary>
    /// Each row at its date and time (<see cref="DateTime"/>, <see cref="DateTimeOffset"/> or <see cref="DateOnly"/>, nullable or not) on a time scale: a missing day
    /// leaves a wider gap, and the ticks fall on whole minutes, hours, days, weeks, months or years labeled for the culture of the chart.
    /// </summary>
    Time,
}

/// <summary>
/// A reference line or band on the value axis of a <see cref="KlyChart{TItem, TIndex}"/> (<c>References</c>): a target, a threshold, a normal range. A band is drawn
/// behind the series and a line, dashed, over them, with its label; the value axis stretches to include it, and the description of the chart names it.
/// </summary>
public sealed record KlyChartReference
{
    /// <summary>A line at a value.</summary>
    /// <param name="value">The value the line marks.</param>
    /// <param name="label">The text beside the line, also its name for a screen reader.</param>
    public KlyChartReference(double value, string? label = null)
    {
        From = value;
        To = value;
        Label = label;
    }

    /// <summary>A band from one value to another.</summary>
    /// <param name="from">One end of the band.</param>
    /// <param name="to">The other end of the band.</param>
    /// <param name="label">The text in the band, also its name for a screen reader.</param>
    public KlyChartReference(double from, double to, string? label = null)
    {
        From = from;
        To = to;
        IsBand = true;
        Label = label;
    }

    /// <summary>The value of a line, or one end of a band.</summary>
    public double From { get; init; }

    /// <summary>The value of a line, or the other end of a band.</summary>
    public double To { get; init; }

    /// <summary>Whether it is a band from <see cref="From"/> to <see cref="To"/> rather than a line.</summary>
    public bool IsBand { get; init; }

    /// <summary>The text beside the line or in the band, and its name in the description of the chart.</summary>
    public string? Label { get; init; }

    /// <summary>The color of the line or band. Defaults to neutral.</summary>
    public KlyColor? Color { get; init; }
}

/// <summary>
/// A reference line or band on the index axis of a <see cref="KlyChart{TItem, TIndex}"/> (<c>IndexReferences</c>): a release date, a weekend. On an axis placed by
/// value it stands at its value and the axis stretches to include it; on a category axis it stands at the row whose index equals it, and one that matches no row is left out.
/// </summary>
/// <typeparam name="TIndex">The type of the index of the chart.</typeparam>
public sealed record KlyChartIndexReference<TIndex>
{
    /// <summary>A line at an index.</summary>
    /// <param name="at">The index the line marks.</param>
    /// <param name="label">The text beside the line, also its name for a screen reader.</param>
    public KlyChartIndexReference(TIndex at, string? label = null)
    {
        From = at;
        To = at;
        Label = label;
    }

    /// <summary>A band from one index to another.</summary>
    /// <param name="from">One end of the band.</param>
    /// <param name="to">The other end of the band.</param>
    /// <param name="label">The text in the band, also its name for a screen reader.</param>
    public KlyChartIndexReference(TIndex from, TIndex to, string? label = null)
    {
        From = from;
        To = to;
        IsBand = true;
        Label = label;
    }

    /// <summary>The index of a line, or one end of a band.</summary>
    public TIndex From { get; init; }

    /// <summary>The index of a line, or the other end of a band.</summary>
    public TIndex To { get; init; }

    /// <summary>Whether it is a band from <see cref="From"/> to <see cref="To"/> rather than a line.</summary>
    public bool IsBand { get; init; }

    /// <summary>The text beside the line or in the band, and its name in the description of the chart.</summary>
    public string? Label { get; init; }

    /// <summary>The color of the line or band. Defaults to neutral.</summary>
    public KlyColor? Color { get; init; }
}
