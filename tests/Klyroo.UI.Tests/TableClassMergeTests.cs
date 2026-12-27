using Klyroo.UI.Theming;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace Klyroo.UI.Tests;

/// <summary>
/// Merging Tailwind classes costs a parse of every class on a cache miss and a lookup under a lock on a hit: a table must not pay it once per cell.
/// The merger is registered before <c>AddKlyrooUi</c>, which only adds its own when none is there.
/// </summary>
public class TableClassMergeTests : BunitContext
{
    private readonly CountingMerger _merger = new();

    public TableClassMergeTests()
    {
        Services.AddSingleton<IClassMerger>(_merger);
        Services.AddKlyrooUi();
        SetRendererInfo(new RendererInfo("Server", true));
    }

    private sealed record Metric(string Name, double Value);

    private sealed class CountingMerger : IClassMerger
    {
        private readonly TailwindClassMerger _inner = new();

        public int Calls { get; set; }

        public string Merge(params string?[] classes)
        {
            Calls++;
            return _inner.Merge(classes);
        }
    }

    private static readonly RenderFragment Columns = b =>
    {
        b.OpenComponent<KlyColumn<Metric, string>>(0);
        b.AddComponentParameter(1, "Title", "Name");
        b.AddComponentParameter(2, "Field", (Func<Metric, string>)(m => m.Name));
        b.AddComponentParameter(3, "Class", "w-40");
        b.CloseComponent();
        b.OpenComponent<KlyColumn<Metric, double>>(4);
        b.AddComponentParameter(5, "Title", "Value");
        b.AddComponentParameter(6, "Field", (Func<Metric, double>)(m => m.Value));
        b.AddComponentParameter(7, "Numeric", true);
        b.CloseComponent();
    };

    [Fact]
    public void A_table_merges_the_classes_of_a_column_once_per_render_whatever_the_number_of_rows()
    {
        Render<KlyTable<Metric>>(p => p.Add(t => t.Items, [new Metric("a", 1)]).AddChildContent(Columns));
        var oneRow = _merger.Calls;
        _merger.Calls = 0;
        var rows = Enumerable.Range(0, 200).Select(i => new Metric($"m{i}", i)).ToArray();

        var cut = Render<KlyTable<Metric>>(p => p.Add(t => t.Items, rows).AddChildContent(Columns));

        // The second table can only find more of its slots in the caches of the resolver than the first one did.
        Assert.True(_merger.Calls <= oneRow, $"{_merger.Calls} merges for 200 rows, {oneRow} for one row.");
        Assert.Equal(200, cut.FindAll("tbody tr").Count);
        Assert.All(cut.FindAll("tbody tr"), row =>
        {
            Assert.Contains("w-40", row.Children[0].ClassList);
            Assert.Contains("tabular-nums", row.Children[1].ClassList);
        });
    }
}
