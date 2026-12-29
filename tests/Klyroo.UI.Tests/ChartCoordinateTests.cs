using System.Globalization;
using Klyroo.UI.Internal;

namespace Klyroo.UI.Tests;

/// <summary>A coordinate of a drawing is written without a format string; its text is the one <c>0.##</c> gives.</summary>
public class ChartCoordinateTests
{
    private static string Expected(double value) => Math.Round(value, 2).ToString("0.##", CultureInfo.InvariantCulture);

    [Theory]
    [InlineData(0)]
    [InlineData(-0.001)]
    [InlineData(0.005)]
    [InlineData(0.015)]
    [InlineData(1.005)]
    [InlineData(2.675)]
    [InlineData(-12.5)]
    [InlineData(99.999)]
    [InlineData(100)]
    [InlineData(640.10)]
    [InlineData(999_999_999.994)]
    [InlineData(1e9)]
    [InlineData(-1e15)]
    [InlineData(1e300)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void A_coordinate_has_the_text_of_its_format(double value)
    {
        Assert.Equal(Expected(value), ChartLayout.N(value));
        Assert.Equal(Expected(value), $"{new ChartLayout.Coordinate(value)}");
        Assert.Equal("M" + Expected(value) + "Z", string.Create(null, stackalloc char[4], $"M{new ChartLayout.Coordinate(value)}Z"));
    }

    [Fact]
    public void Any_coordinate_has_the_text_of_its_format()
    {
        Assert.Equal(Expected(-0.0), ChartLayout.N(-0.0));
        var random = new Random(7);
        for (var i = 0; i < 200_000; i++)
        {
            var value = (random.NextDouble() - 0.5) * Math.Pow(10, random.Next(0, 11));
            // halves of a hundredth, where the rounding decides
            if (i % 4 == 0) value = Math.Round(value * 200) / 200;
            Assert.Equal(Expected(value), ChartLayout.N(value));
        }
    }
}
