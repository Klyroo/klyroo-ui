namespace Klyroo.Maui.Native;

/// <summary>
/// What the app shows first, from environment variables, so that a script can take a picture of each part (build/run-apple-samples.sh). Without them, the app
/// starts as usual. KLYROO_SAMPLE_PAGE: "controls", "field" (the same page with the focus in its first field), "more" or "modal" (the second page with its modal
/// open). KLYROO_SAMPLE_SCREEN: how many screens to scroll down. KLYROO_SAMPLE_THEME: "light" or "dark". The app writes "KLYROO_SAMPLE drawn" once it is there.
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
        if (name is { Length: > 0 }) page.Loaded += async (_, _) => await ShowAsync(page, focusField: name == "field");
        return page;
    }

    private static async Task ShowAsync(ContentPage page, bool focusField)
    {
        var scroll = page.GetVisualTreeDescendants().OfType<ScrollView>().First();
        // The content has its height once the first layout is done.
        while (scroll.Height <= 0 || scroll.ContentSize.Height <= 0) await Task.Delay(50);
        if (int.TryParse(Environment.GetEnvironmentVariable("KLYROO_SAMPLE_SCREEN"), out var screens) && screens > 0)
        {
            await scroll.ScrollToAsync(0, Math.Max(0, Math.Min(screens * scroll.Height, scroll.ContentSize.Height - scroll.Height)), animated: false);
        }
        if (focusField)
        {
            var field = page.GetVisualTreeDescendants().OfType<Entry>().First();
            await scroll.ScrollToAsync(field, ScrollToPosition.Start, animated: false);
            field.Focus();
        }
        Console.WriteLine("KLYROO_SAMPLE drawn");
    }
}
