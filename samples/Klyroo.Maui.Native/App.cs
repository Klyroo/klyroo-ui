using Klyroo.UI.Maui;
using Microsoft.Maui.Controls.PlatformConfiguration.AndroidSpecific;
using AndroidPlatform = Microsoft.Maui.Controls.PlatformConfiguration.Android;

namespace Klyroo.Maui.Native;

public class App : Microsoft.Maui.Controls.Application
{
    // On Android the pages get smaller when the keyboard opens, instead of moving up as a whole. MAUI replaces a WindowSoftInputMode set on MainActivity.
    public App() => On<AndroidPlatform>().UseWindowSoftInputModeAdjust(WindowSoftInputModeAdjust.Resize);

    protected override Window CreateWindow(IActivationState? activationState)
    {
        UserAppTheme = SampleStart.Theme;
        // The bar in the colors of the theme, in light and dark mode, instead of the color of the MAUI template.
        var navigation = new NavigationPage(SampleStart.CreatePage());
        navigation.SetAppThemeColor(NavigationPage.BarBackgroundColorProperty, KlyMauiTheme.Background.Light, KlyMauiTheme.Background.Dark);
        navigation.SetAppThemeColor(NavigationPage.BarTextColorProperty, KlyMauiTheme.TextHighlighted.Light, KlyMauiTheme.TextHighlighted.Dark);
        return new Window(navigation) { Title = "Klyroo.UI.Maui" };
    }
}
