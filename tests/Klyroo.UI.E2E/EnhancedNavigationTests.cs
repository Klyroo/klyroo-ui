namespace Klyroo.UI.E2E;

/// <summary>
/// Elements of the library after an enhanced navigation, on the statically rendered page <c>/enhanced/{step}</c> of the test app. Its elements are bound
/// (their component renders <c>data-kly-seq</c>) but no circuit ever hears them, so the sequence the server renders stays the first one while each
/// change the user makes is reported with a higher one. An enhanced navigation keeps the elements and merges the next page into them: the state that
/// page renders must win over what the user did before, as CONTRIBUTING.md asks (<c>refresh()</c> calls <c>reporter.adopt()</c>).
/// </summary>
public class EnhancedNavigationTests(BrowserFixture fixture, HostApp app) : IClassFixture<HostApp>, IAsyncLifetime
{
    private IBrowserContext _context = default!;
    private IPage _page = default!;

    public async ValueTask InitializeAsync()
    {
        _context = await fixture.Browser.NewContextAsync(new() { BaseURL = app.BaseUrl });
        _page = await _context.NewPageAsync();
        await _page.GotoAsync("enhanced/1");
        // The script of the library has defined its elements and the enhanced navigation of Blazor is running.
        await _page.WaitForFunctionAsync("() => !!customElements.get('kly-modal') && !!window.Blazor");
    }

    public async ValueTask DisposeAsync() => await _context.DisposeAsync();

    /// <summary>Follows the link to the other step: an enhanced navigation (the document stays, the page is merged into it), then the elements refresh.</summary>
    private async Task GoToStep(int step, bool open = false)
    {
        // A full load would start from a new document and prove nothing: the marker set here must still be there.
        await _page.EvaluateAsync("() => window.__sameDocument = true");
        await _page.GetByTestId(open ? $"step-{step}-open" : $"step-{step}").ClickAsync();
        await Assertions.Expect(_page.GetByTestId("step")).ToHaveTextAsync($"Step {step}");
        Assert.True(await _page.EvaluateAsync<bool>("() => window.__sameDocument === true"), "The link did a full page load, not an enhanced navigation.");
        // The elements refresh on enhancedload, after the merge.
        await _page.EvaluateAsync("() => new Promise(r => requestAnimationFrame(() => requestAnimationFrame(r)))");
    }

    [Fact]
    public async Task A_dialog_the_next_page_renders_open_opens_after_the_user_opened_and_closed_it()
    {
        var dialog = _page.Locator("[data-testid=modal-section] dialog");
        await _page.GetByTestId("modal-trigger").ClickAsync();
        await Assertions.Expect(dialog).ToBeVisibleAsync();
        await _page.GetByTestId("modal-close").ClickAsync();
        await Assertions.Expect(dialog).ToBeHiddenAsync();

        await GoToStep(2, open: true);
        await Assertions.Expect(dialog).ToBeVisibleAsync();

        await _page.GetByTestId("modal-close").ClickAsync();
        await Assertions.Expect(dialog).ToBeHiddenAsync();
        await GoToStep(1);
        await Assertions.Expect(dialog).ToBeHiddenAsync();
    }

    [Fact]
    public async Task A_popover_the_next_page_renders_open_opens_after_the_user_opened_and_closed_it()
    {
        var panel = _page.GetByTestId("popover-panel");
        await _page.GetByTestId("popover-trigger").ClickAsync();
        await Assertions.Expect(panel).ToBeVisibleAsync();
        await _page.Keyboard.PressAsync("Escape");
        await Assertions.Expect(panel).ToBeHiddenAsync();

        await GoToStep(2, open: true);
        await Assertions.Expect(panel).ToBeVisibleAsync();
    }

    [Fact]
    public async Task The_sizes_the_next_page_renders_replace_the_ones_the_user_dragged_to()
    {
        var handle = _page.Locator("[data-testid=splitter] [role=separator]");
        var first = _page.Locator("[data-testid=splitter] > [data-kly-panel]").First;
        await handle.FocusAsync();
        await _page.Keyboard.PressAsync("ArrowRight");
        await _page.Keyboard.PressAsync("ArrowRight");
        await Assertions.Expect(handle).ToHaveAttributeAsync("aria-valuenow", "60");

        await GoToStep(2);
        await Assertions.Expect(handle).ToHaveAttributeAsync("aria-valuenow", "30");
        Assert.Equal("30", await first.EvaluateAsync<string>("e => e.style.flexGrow"));
    }

    [Fact]
    public async Task The_text_the_next_page_renders_replaces_the_text_the_user_typed()
    {
        var input = _page.GetByTestId("input");
        await Assertions.Expect(input).ToHaveValueAsync("from step 1");
        await input.FillAsync("typed by the user");
        // Leaving the field reports the text (the report no circuit receives).
        await _page.GetByTestId("step").ClickAsync();

        await GoToStep(2);
        await Assertions.Expect(input).ToHaveValueAsync("from step 2");
    }

    [Fact]
    public async Task Tabs_tree_accordion_collapsible_and_select_show_what_the_next_page_renders()
    {
        await _page.GetByRole(AriaRole.Tab, new() { Name = "Tab C" }).ClickAsync();
        await _page.GetByRole(AriaRole.Treeitem, new() { Name = "three" }).ClickAsync();
        await _page.GetByRole(AriaRole.Button, new() { Name = "Item C" }).ClickAsync();
        await _page.GetByRole(AriaRole.Button, new() { Name = "Details" }).ClickAsync();
        await Assertions.Expect(_page.GetByTestId("collapsible-content")).ToBeVisibleAsync();
        await _page.GetByTestId("select").ClickAsync();
        await _page.GetByRole(AriaRole.Option, new() { Name = "Choice C" }).ClickAsync();

        await GoToStep(2);
        await Assertions.Expect(_page.GetByRole(AriaRole.Tab, new() { Name = "Tab B" })).ToHaveAttributeAsync("aria-selected", "true");
        await Assertions.Expect(_page.GetByRole(AriaRole.Tab, new() { Name = "Tab C" })).ToHaveAttributeAsync("aria-selected", "false");
        // The tab the server selected is the one the Tab key reaches.
        await Assertions.Expect(_page.GetByRole(AriaRole.Tab, new() { Name = "Tab B" })).ToHaveAttributeAsync("tabindex", "0");
        await Assertions.Expect(_page.GetByRole(AriaRole.Treeitem, new() { Name = "two" })).ToHaveAttributeAsync("aria-selected", "true");
        await Assertions.Expect(_page.GetByRole(AriaRole.Button, new() { Name = "Item B" })).ToHaveAttributeAsync("aria-expanded", "true");
        await Assertions.Expect(_page.GetByRole(AriaRole.Button, new() { Name = "Item C" })).ToHaveAttributeAsync("aria-expanded", "false");
        await Assertions.Expect(_page.GetByTestId("collapsible-content")).ToBeVisibleAsync();
        // The select shows its label from an attribute (CSS content), not as text.
        await Assertions.Expect(_page.Locator("[data-testid=select-section] [data-slot=label]")).ToHaveAttributeAsync("data-label", "Choice B");

        // Back to step 1, without touching anything in between: the elements still follow the server.
        await GoToStep(1);
        await Assertions.Expect(_page.GetByRole(AriaRole.Tab, new() { Name = "Tab A" })).ToHaveAttributeAsync("aria-selected", "true");
        await Assertions.Expect(_page.GetByRole(AriaRole.Treeitem, new() { Name = "one" })).ToHaveAttributeAsync("aria-selected", "true");
        await Assertions.Expect(_page.GetByRole(AriaRole.Button, new() { Name = "Item A" })).ToHaveAttributeAsync("aria-expanded", "true");
        await Assertions.Expect(_page.GetByTestId("collapsible-content")).ToBeHiddenAsync();
        await Assertions.Expect(_page.Locator("[data-testid=select-section] [data-slot=label]")).ToHaveAttributeAsync("data-label", "Choice A");
    }
}
