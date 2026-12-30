using Klyroo.UI.Maui;

namespace Klyroo.Maui.Native;

public class App : Application
{
    protected override Window CreateWindow(IActivationState? activationState)
    {
        UserAppTheme = SampleStart.Theme;
        // The bar in the colors of the theme, in light and dark mode, instead of the color of the MAUI template.
        var navigation = new NavigationPage(SampleStart.CreatePage());
        navigation.SetAppThemeColor(NavigationPage.BarBackgroundColorProperty, KlyTheme.Background.Light, KlyTheme.Background.Dark);
        navigation.SetAppThemeColor(NavigationPage.BarTextColorProperty, KlyTheme.TextHighlighted.Light, KlyTheme.TextHighlighted.Dark);
        return new Window(navigation) { Title = "Klyroo.UI.Maui" };
    }
}
