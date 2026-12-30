namespace Klyroo.Maui.Native;

/// <summary>
/// What the app shows first, from environment variables, so that a script can take a picture of each part (build/run-apple-samples.sh). Without them, the app
/// starts as usual. KLYROO_SAMPLE_PAGE: "controls", "more" or "modal" (the second page with its modal open). KLYROO_SAMPLE_SCREEN: how many screens to scroll down.
/// KLYROO_SAMPLE_THEME: "light" or "dark".
/// </summary>
internal static class SampleStart
{
    public static AppTheme Theme => Environment.GetEnvironmentVariable("KLYROO_SAMPLE_THEME") switch
    {
        "light" => AppTheme.Light,
        "dark" => AppTheme.Dark,
        _ => AppTheme.Unspecified,
    };

    public static ContentPage CreatePage()
    {
        var name = Environment.GetEnvironmentVariable("KLYROO_SAMPLE_PAGE");
        ContentPage page = name is "more" or "modal" ? new Showcase2Page(openModal: name == "modal") : new ShowcasePage();
        if (int.TryParse(Environment.GetEnvironmentVariable("KLYROO_SAMPLE_SCREEN"), out var screens) && screens > 0)
        {
            page.Loaded += async (_, _) =>
            {
                // The content has its full height once the first layout is done.
                await Task.Delay(500);
                if (page.GetVisualTreeDescendants().OfType<ScrollView>().FirstOrDefault() is { } scroll)
                {
                    await scroll.ScrollToAsync(0, Math.Min(screens * scroll.Height, scroll.ContentSize.Height - scroll.Height), animated: false);
                }
            };
        }
        return page;
    }
}
