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

    // The first line of what Firefox and WebKit log when a navigation cuts short a fetch of the Blazor scripts or the WebAssembly runtime (the runtime
    // reports a file it could not download with the status 0 of an aborted request, or as aborted in Firefox), the call of a Blazor Server circuit
    // that Firefox cancels when the page closes its connection, and the ResizeObserver notice WebKit logs as an error where Chromium does not (the
    // observations it names are delivered on the next frame).
    private static readonly Regex AbortedLoad = new(
        @"^(Unhandled Promise Rejection: )?TypeError: (NetworkError when attempting to fetch resource\.|Load failed)$"
        + @"|^Fetch API cannot load \S+/_framework/\S+ due to access control checks\.$"
        + @"|^(Error in mono_download_assets: |Unhandled Promise Rejection: )?Error: download '\S+/_framework/\S+' for \S+ failed 0 TypeError: (Load failed|NetworkError when attempting to fetch resource\.)$"
        + @"|^(Error in mono_download_assets: |MONO_WASM: )?(AbortError: )?The operation was aborted\.$"
        + @"|^Error: Invocation canceled due to the underlying connection being closed\.$"
        + @"|^:? ?ResizeObserver loop completed with undelivered notifications\.$",
        RegexOptions.CultureInvariant);

    /// <summary>
    /// Whether a console error or page error is a load that a navigation cut short, or WebKit's ResizeObserver notice. Chromium logs neither;
    /// Firefox and WebKit report the fetch of <c>blazor.web.js</c> or of the runtime as failed when the page goes away while it runs. Any other
    /// error still fails a test.
    /// </summary>
    public bool IsAbortedLoad(string text) =>
        Browser.BrowserType.Name != "chromium" && AbortedLoad.IsMatch(text.Split('\n', 2)[0].Trim());

    public async ValueTask DisposeAsync()
    {
        if (Browser is not null) await Browser.DisposeAsync();
        _playwright?.Dispose();
        TemplateApp.CleanUp();
    }
}
