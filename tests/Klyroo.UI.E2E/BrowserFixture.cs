using System.Text.RegularExpressions;
[assembly: AssemblyFixture(typeof(Klyroo.UI.E2E.BrowserFixture))]

namespace Klyroo.UI.E2E;

/// <summary>
/// One browser for the whole test run. Which one is decided by environment variables, so that the same tests run on a laptop and in CI:
/// <list type="bullet">
/// <item><c>KLYROO_BROWSER</c>: <c>chromium</c> (default), <c>firefox</c> or <c>webkit</c>.</item>
/// <item><c>KLYROO_BROWSER_CHANNEL</c>: a browser installed on the machine (<c>chrome</c>, <c>msedge</c>) instead of the one Playwright downloads.</item>
/// <item><c>KLYROO_BROWSER_EXECUTABLE</c>: the path of a Chromium-based browser (<c>/usr/bin/google-chrome</c>). Wins over the channel.</item>
/// </list>
/// With none of them set, the browser must have been installed for Playwright: <c>pwsh bin/Release/net11.0/playwright.ps1 install --with-deps chromium</c>.
/// </summary>
public sealed class BrowserFixture : IAsyncLifetime
{
    private IPlaywright? _playwright;

    public IBrowser Browser { get; private set; } = default!;

    public async ValueTask InitializeAsync()
    {
        _playwright = await Playwright.CreateAsync();
        var browserType = (Environment.GetEnvironmentVariable("KLYROO_BROWSER") ?? "chromium") switch
        {
            "firefox" => _playwright.Firefox,
            "webkit" => _playwright.Webkit,
            _ => _playwright.Chromium,
        };
        var options = new BrowserTypeLaunchOptions();
        // Firefox has no clipboard permissions to grant: these preferences let a page read and write the clipboard without a prompt, as Chromium does once
        // granted (see GrantClipboardAsync).
        if (browserType == _playwright.Firefox)
        {
            options.FirefoxUserPrefs = new Dictionary<string, object>
            {
                ["dom.events.asyncClipboard.readText"] = true,
                ["dom.events.testing.asyncClipboard"] = true,
                ["dom.events.asyncClipboard.clipboardItem"] = true,
            };
        }
        if (Environment.GetEnvironmentVariable("KLYROO_BROWSER_EXECUTABLE") is { Length: > 0 } executable) options.ExecutablePath = executable;
        else if (Environment.GetEnvironmentVariable("KLYROO_BROWSER_CHANNEL") is { Length: > 0 } channel) options.Channel = channel;
        try
        {
            Browser = await browserType.LaunchAsync(options);
        }
        catch (PlaywrightException e) when (e.Message.Contains("Executable doesn't exist", StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                "No browser for Playwright. Install one: pwsh bin/<Configuration>/net11.0/playwright.ps1 install --with-deps chromium, "
                + "or point the tests at a browser of the machine with KLYROO_BROWSER_EXECUTABLE=/usr/bin/google-chrome (or KLYROO_BROWSER_CHANNEL=chrome).", e);
        }
    }

    /// <summary>
    /// Whether a page of this browser can read what it copied (<c>navigator.clipboard.readText()</c>): Chromium once
    /// <see cref="GrantClipboardAsync"/> granted it, Firefox through the preferences it is launched with. WebKit cannot, so the tests that
    /// read the clipboard check only that the copy was announced there.
    /// </summary>
    public bool CanReadClipboard => Browser.BrowserType.Name is "chromium" or "firefox";

    /// <summary>
    /// Grants clipboard-read and clipboard-write where the browser has them (Chromium). Firefox and WebKit refuse these names, and WebKit only
    /// when the first page opens, which would fail the test: they are not asked.
    /// </summary>
    public async Task GrantClipboardAsync(IBrowserContext context, string? origin = null)
    {
        if (Browser.BrowserType.Name != "chromium") return;
        await context.GrantPermissionsAsync(["clipboard-read", "clipboard-write"], origin is null ? null : new() { Origin = origin });
    }

    /// <summary>
    /// What <see cref="LeavingScript"/> puts before a console error or warning that a document logs once it is being left: such a message is about a
    /// page nobody sees any more, and no test fails on it.
    /// </summary>
    public const string LeavingMarker = "[e2e: document being left]";

    // Firefox and WebKit stop the network activity of a document as soon as a navigation away from it starts, before the next document arrives: its
    // pending fetches fail and its WebSocket closes, and the framework of the page (Blazor, SignalR, the .NET runtime) logs that and throws, while the
    // navigation is still under way (pagehide comes only when the next document commits). Chromium reports nothing of a document it is leaving.
    // This script runs first in every document of a context made by NewContextAsync. It wraps console.error and console.warn from the start, because
    // the frameworks keep a reference to them (the .NET runtime logs through its own copy of console.error). From beforeunload on (or pagehide, when
    // there was none) the wrappers put the marker before the message, and uncaught errors and unhandled rejections are cancelled (preventDefault),
    // which keeps the browser from reporting them as page errors. Before that the messages go through unchanged (the location Playwright reports for
    // them is the wrapper's; the text is the page's). A navigation that leaves the document in place (a download, a 204, a cancelled one) gives it back
    // on the next input of the user (a trusted pointerdown or keydown), or on a return from the back-forward cache.
    private const string LeavingScript = $$"""
        (() => {
          const marker = '{{LeavingMarker}} ';
          let leaving = false;
          for (const level of ['error', 'warn']) {
            const original = console[level];
            console[level] = function (...args) {
              if (leaving) {
                if (typeof args[0] === 'string') args[0] = marker + args[0]; else args.unshift(marker.trim());
              }
              return Reflect.apply(original, console, args);
            };
          }
          const leave = () => { leaving = true; };
          const stay = (event) => { if (event.isTrusted) leaving = false; };
          const cancel = (event) => { if (leaving) event.preventDefault(); };
          addEventListener('beforeunload', leave, true);
          addEventListener('pagehide', leave, true);
          addEventListener('pageshow', (event) => { if (event.persisted) stay(event); }, true);
          addEventListener('pointerdown', stay, true);
          addEventListener('keydown', stay, true);
          addEventListener('error', cancel, true);
          addEventListener('unhandledrejection', cancel, true);
        })();
        """;

    // WebKit now and then never fires "load" when a preloaded font is revalidated (a 304) and used by the page: navigations then time out. A page with
    // no Klyroo code does the same. The templates run in Development here, where ASP.NET Core serves the static files with "no-cache"; a published app
    // serves its fonts as immutable and is not concerned. A route turns the HTTP cache of the context off, so no font is revalidated.
    private static readonly Regex FontFile = new(@"\.woff2(\?|$)");

    /// <summary>
    /// A context of the browser whose documents mark what they log once they are being left (see <see cref="LeavingMarker"/>): the tests that
    /// watch the console make their contexts here.
    /// </summary>
    public async Task<IBrowserContext> NewContextAsync(BrowserNewContextOptions? options = null)
    {
        var context = await Browser.NewContextAsync(options);
        await context.AddInitScriptAsync(LeavingScript);
        if (Browser.BrowserType.Name == "webkit") await context.RouteAsync(FontFile, route => route.ContinueAsync());
        return context;
    }

    // What WebKit reports itself, so that no script of the page can mark it: the fetch of a file of the WebAssembly runtime that a navigation cut
    // short (a page error, with the stack of the fetch), and the ResizeObserver notice it logs as an error where Chromium does not (the observations
    // it names are delivered on the next frame).
    private static readonly Regex BrowserNotice = new(
        @"^Fetch API cannot load \S+/_framework/\S+ due to access control checks\.$"
        + @"|^:? ?ResizeObserver loop completed with undelivered notifications\.$",
        RegexOptions.CultureInvariant);

    // What blazor.web.js throws, outside of any script of the page, when a call from .NET to the browser ends after its circuit was freed: the page is
    // being left, or WebAssembly took over. Its beginInvokeJSFromDotNet answers the freed circuit, and answers it again from its own catch. Nobody waits
    // for that answer any more. The leaving script misses it when WebAssembly takes over, or when Firefox reports the rejection after the document is gone.
    private const string FreedCircuit = "The circuit associated with this dispatcher is no longer available.";

    /// <summary>
    /// Whether a console error or page error is one no test fails on: a message of a document being left (<see cref="LeavingMarker"/>), the
    /// late answer of <see cref="FreedCircuit"/>, or one of the notices of <see cref="BrowserNotice"/> (never in Chromium). Any other error still fails a test.
    /// </summary>
    public bool IsIgnoredError(string text) =>
        text.StartsWith(LeavingMarker, StringComparison.Ordinal)
        || text.Contains(FreedCircuit, StringComparison.Ordinal)
        || (Browser.BrowserType.Name != "chromium" && BrowserNotice.IsMatch(text.Split('\n', 2)[0].Trim()));

    public async ValueTask DisposeAsync()
    {
        if (Browser is not null) await Browser.DisposeAsync();
        _playwright?.Dispose();
        TemplateApp.CleanUp();
    }
}
