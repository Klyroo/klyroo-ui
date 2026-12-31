using Klyroo.UI.Theming;

namespace Klyroo.UI.Tests;

/// <summary>
/// Every styled component resolves its slots in each <c>OnParametersSet</c>: a page of a thousand badges does it a thousand times per render.
/// The theme part depends only on the theme and the variants, and the whole result on those plus the classes of the instance, so a render that
/// changes none of them must not pay for it again.
/// </summary>
public class SlotResolutionCostTests : KlyrooTestContext
{
    private sealed class UnstyledContext() : KlyrooTestContext(o => o.Unstyled = true);

    private sealed class Probe : KlyComponentBase
    {
        private static readonly Dictionary<string, string?> Selection = new() { ["variant"] = "soft", ["size"] = "md" };

        public SlotSet Resolve() => ResolveSlots(Options.Badge, Selection, null, "base");

        public SlotSet ResolveSpan() => ResolveSlots(Options.Badge, null, "base", ("variant", "soft"), ("size", "md"));
    }

    private static long BytesPerCall(Func<SlotSet> resolve)
    {
        for (var i = 0; i < 20; i++) resolve();
        var before = GC.GetAllocatedBytesForCurrentThread();
        for (var i = 0; i < 1000; i++) resolve();
        return (GC.GetAllocatedBytesForCurrentThread() - before) / 1000;
    }

    [Fact]
    public void Resolving_the_slots_of_a_component_again_with_the_same_variants_allocates_nothing()
    {
        var probe = Render<Probe>().Instance;

        var bytes = BytesPerCall(probe.Resolve);

        Xunit.TestContext.Current.TestOutputHelper?.WriteLine($"no instance classes: {bytes} B per call");
        Assert.True(bytes == 0, $"{bytes} B per call");
    }

    [Fact]
    public void Resolving_the_slots_with_the_span_overload_allocates_nothing()
    {
        var probe = Render<Probe>().Instance;

        var bytes = BytesPerCall(probe.ResolveSpan);

        Xunit.TestContext.Current.TestOutputHelper?.WriteLine($"span overload: {bytes} B per call");
        Assert.True(bytes == 0, $"{bytes} B per call");
    }

    [Fact]
    public void Resolving_the_slots_of_a_component_again_with_the_same_classes_allocates_nothing()
    {
        var probe = Render<Probe>(p => p.Add(x => x.Class, "mt-2 rounded-none")).Instance;

        var bytes = BytesPerCall(probe.Resolve);

        Xunit.TestContext.Current.TestOutputHelper?.WriteLine($"with instance classes: {bytes} B per call");
        Assert.True(bytes == 0, $"{bytes} B per call");
    }

    [Fact]
    public void The_slots_follow_a_change_of_the_classes_of_the_instance()
    {
        var cut = Render<Probe>(p => p.Add(x => x.Class, "mt-2"));
        var first = cut.Instance.Resolve()["base"];
        cut.Render(p => p.Add(x => x.Class, "mt-4"));
        var second = cut.Instance.Resolve()["base"];

        Assert.Contains("mt-2", first.Split(' '));
        Assert.Contains("mt-4", second.Split(' '));
        Assert.DoesNotContain("mt-2", second.Split(' '));
    }

    [Fact]
    public void Unstyled_mode_omits_theme_classes_while_keeping_Ui_and_Class_overrides()
    {
        using var ctx = new UnstyledContext();

        var plain = ctx.Render<KlyBadge>(p => p.Add(b => b.Label, "Tag"));
        Assert.Equal("", plain.Find("span").ClassName);

        var custom = ctx.Render<KlyBadge>(p => p.Add(b => b.Label, "Tag").Add(b => b.Class, "my-badge").Add(b => b.Ui, new BadgeUi { Base = "px-3" }));
        Assert.Contains("px-3", custom.Find("span").ClassList);
        Assert.Contains("my-badge", custom.Find("span").ClassList);
        Assert.DoesNotContain("inline-flex", custom.Find("span").ClassList);
    }

    [Fact]
    public void Default_KlyColor_resolves_to_primary()
    {
        KlyColor d = default;
        Assert.Equal("primary", d.Value);
        Assert.Equal("primary", d.ToString());
        Assert.Equal(KlyColor.Primary, d);
        Assert.Equal(KlyColor.Primary.GetHashCode(), d.GetHashCode());
    }
}
