namespace Klyroo.Maui;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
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
