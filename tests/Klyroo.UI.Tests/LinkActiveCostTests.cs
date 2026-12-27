using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace Klyroo.UI.Tests;

/// <summary>Whether a link is the current page costs two address parses: a link pays it once per render, not once per attribute that shows it.</summary>
public class LinkActiveCostTests : KlyrooTestContext
{
    [Fact]
    public void A_link_compares_its_address_with_the_page_once_per_render()
    {
        Services.GetRequiredService<NavigationManager>().NavigateTo("/docs/theming");
        var cut = Render<KlyLink>(p => p.Add(x => x.Href, "/docs").Add(x => x.Label, "Docs"));
        Assert.Equal("page", cut.Find("a").GetAttribute("aria-current"));

        LinkMatcher.Calls = 0;
        cut.Render();

        Assert.Equal(1, LinkMatcher.Calls);
    }
}
