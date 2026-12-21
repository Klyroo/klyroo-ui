namespace Klyroo.UI.Tests;

/// <summary>An app that puts script addresses in its links on purpose turns the filter off in <c>AddKlyrooUi</c>.</summary>
public class UnsafeLinkOptOutTests() : KlyrooTestContext(o => o.AllowUnsafeLinks = true)
{
    [Fact]
    public void With_the_filter_off_an_address_is_drawn_as_given()
    {
        Assert.Equal("javascript:void(0)", Render<KlyLink>(p => p.Add(x => x.Href, "javascript:void(0)").Add(x => x.Label, "Site")).Find("a").GetAttribute("href"));
    }
}
