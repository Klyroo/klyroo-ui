using Bunit;

namespace Klyroo.UI.Tests;

/// <summary>
/// Addresses often come from data (a customer's web site, a link a user stored). Blazor does not filter attribute values, so an address that runs
/// script when clicked (<c>javascript:</c>, <c>vbscript:</c>) or opens a document of its own (<c>data:</c>) must not reach <c>href</c>.
/// A browser drops tabs and line breaks anywhere in an address, and leading spaces and control characters, before it reads the scheme.
/// </summary>
public class UnsafeLinkTests : KlyrooTestContext
{
    public static TheoryData<string> Refused() =>
    [
        "javascript:alert(1)",
        "  JavaScript:alert(1)",
        "java\tscript:alert(1)",
        "java\nscript:alert(1)",
        "\u0001javascript:alert(1)",
        "vbscript:msgbox(1)",
        "data:text/html,<script>alert(1)</script>",
    ];

    public static TheoryData<string> Kept() =>
    [
        "/customers/42",
        "customers/42?tab=orders",
        "https://example.com/a:b",
        "mailto:sales@example.com",
        "tel:+33123456789",
        "#orders",
        "./javascript:notes",
    ];

    private static void NoScriptHref<T>(IRenderedComponent<T> cut) where T : Microsoft.AspNetCore.Components.IComponent
    {
        foreach (var element in cut.FindAll("[href]"))
        {
            var href = new string(element.GetAttribute("href")!.Where(c => c > ' ' && c != '\u007F').ToArray());
            Assert.False(href.StartsWith("javascript:", StringComparison.OrdinalIgnoreCase)
                || href.StartsWith("vbscript:", StringComparison.OrdinalIgnoreCase)
                || href.StartsWith("data:", StringComparison.OrdinalIgnoreCase), $"href=\"{href}\" in {cut.Markup}");
        }
    }

    [Theory]
    [MemberData(nameof(Refused))]
    public void A_link_component_draws_no_script_address(string href)
    {
        NoScriptHref(Render<KlyLink>(p => p.Add(x => x.Href, href).Add(x => x.Label, "Site")));
        NoScriptHref(Render<KlyButton>(p => p.Add(x => x.Href, href)));
        NoScriptHref(Render<KlyBreadcrumb>(p => p.Add(x => x.Items, [new KlyBreadcrumbItem("Acme") { Href = href }, new KlyBreadcrumbItem("Now")])));
        NoScriptHref(Render<KlyNavigationMenu>(p => p.Add(x => x.Items, [new KlyNavigationItem("Acme") { Href = href }])));
        NoScriptHref(Render<KlyList>(p => p.Add(x => x.Items, [new KlyListItem("Acme") { Href = href }])));
        NoScriptHref(Render<KlyFacts>(p => p.Add(x => x.Items, [new KlyFact("Site") { Value = "acme", Href = href }])));
        NoScriptHref(Render<KlyTree>(p => p.Add(x => x.Items, [new KlyTreeItem("Acme") { Href = href }])));
    }

    [Theory]
    [MemberData(nameof(Kept))]
    public void Other_addresses_stay_as_they_are(string href)
    {
        Assert.Equal(href, Render<KlyLink>(p => p.Add(x => x.Href, href).Add(x => x.Label, "Site")).Find("a").GetAttribute("href"));
        Assert.Equal(href, Render<KlyBreadcrumb>(p => p.Add(x => x.Items, [new KlyBreadcrumbItem("Acme") { Href = href }, new KlyBreadcrumbItem("Now")])).Find("a").GetAttribute("href"));
    }

    [Fact]
    public void A_refused_address_leaves_a_link_that_cannot_be_followed()
    {
        var link = Render<KlyLink>(p => p.Add(x => x.Href, "javascript:alert(1)").Add(x => x.Label, "Site")).Find("a");

        Assert.False(link.HasAttribute("href"));
        Assert.Equal("Site", link.TextContent);
    }
}
