using Microsoft.Maui.Controls.PlatformConfiguration.AndroidSpecific;
using AndroidPlatform = Microsoft.Maui.Controls.PlatformConfiguration.Android;

namespace Klyroo.Maui;

public partial class App : Microsoft.Maui.Controls.Application
{
    public App()
    {
        InitializeComponent();

        // The page gets smaller when the keyboard opens, so that the field in use stays visible. MAUI replaces a WindowSoftInputMode set on MainActivity with this value.
        On<AndroidPlatform>().UseWindowSoftInputModeAdjust(WindowSoftInputModeAdjust.Resize);
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        // The first page and the theme can come from the environment, so that a script can take a picture of each page (build/run-apple-samples.sh).
        UserAppTheme = Environment.GetEnvironmentVariable("KLYROO_SAMPLE_THEME") switch
        {
            "light" => AppTheme.Light,
            "dark" => AppTheme.Dark,
            _ => AppTheme.Unspecified,
        };
        return new Window(new MainPage()) { Title = "Klyroo.Maui" };
    }
}
