using Deque.AxeCore.Commons;

namespace Klyroo.UI.E2E;

/// <summary>How the checks run axe on a page whose sidebar is open as the panel of a phone.</summary>
internal static class AxePanelOptions
{
    /// <summary>
    /// Firefox 159 (Playwright build 1572) crashes its content process (SIGSEGV, "Page crashed") when axe-core computes the
    /// <c>aria-labelledby</c> name of the open sidebar panel in a page that runs the .NET WebAssembly runtime, in rule
    /// <c>aria-dialog-name</c>. Every step of that computation succeeds on its own (the labelling element, its text, its visibility),
    /// and a fresh page with the same markup does not crash: the browser dies, no script fails. In Firefox the rule is left out of the
    /// panel checks; Chromium and WebKit still run it on the same panel, and Firefox runs every other rule.
    /// </summary>
    public static AxeRunOptions? For(IPage page) =>
        page.Context.Browser?.BrowserType.Name == "firefox"
            ? new AxeRunOptions { Rules = new Dictionary<string, RuleOptions> { ["aria-dialog-name"] = new() { Enabled = false } } }
            : null;
}
