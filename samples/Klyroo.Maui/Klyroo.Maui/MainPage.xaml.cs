using Microsoft.AspNetCore.Components.WebView.Maui;
using Microsoft.JSInterop;

namespace Klyroo.Maui;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        // A script can choose the first page, to take a picture of each (build/run-apple-samples.sh).
        if (Environment.GetEnvironmentVariable("KLYROO_SAMPLE_PAGE") is { Length: > 0 } path)
        {
            blazorWebView.StartPath = path;
            Loaded += async (_, _) => await SayWhenDrawnAsync();
        }
        Current = this;
    }

    /// <summary>The page that hosts the web view, for the Android TV key forwarding (see MainActivity).</summary>
    public static MainPage? Current { get; private set; }

    public BlazorWebView WebView => blazorWebView;

    // Writes "KLYROO_SAMPLE drawn" once the page has its title.
    private async Task SayWhenDrawnAsync()
    {
        var drawn = false;
        while (!drawn)
        {
            await Task.Delay(250);
            // False, without running, until the web view has started Blazor.
            await blazorWebView.TryDispatchAsync(async services =>
            {
                var js = services.GetRequiredService<IJSRuntime>();
#pragma warning disable BL0016 // A failed call must stop the sample: the script that waits for the page then reports it.
                drawn = await js.InvokeAsync<bool>("eval", "document.querySelector('main h1') !== null");
#pragma warning restore BL0016
            });
        }
        Console.WriteLine("KLYROO_SAMPLE drawn");
    }
}
