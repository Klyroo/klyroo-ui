using Android.App;
using Android.Content.PM;
using Android.Content.Res;
using Android.Views;
using AndroidX.Core.Content;
using Google.Android.Material.AppBar;

namespace Klyroo.Maui.Native;

[Activity(
    Theme = "@style/Maui.SplashTheme",
    MainLauncher = true,
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density | ConfigChanges.Keyboard | ConfigChanges.KeyboardHidden)]
public class MainActivity : MauiAppCompatActivity
{
    // The activity is not created again when the theme changes (ConfigChanges.UiMode), so the strip behind the status bar would keep the color it started with.
    public override void OnConfigurationChanged(Configuration newConfig)
    {
        base.OnConfigurationChanged(newConfig);
        if (Window?.DecorView is ViewGroup root) Paint(root, new Android.Graphics.Color(ContextCompat.GetColor(this, Resource.Color.colorPrimary)));
    }

    private static void Paint(ViewGroup group, Android.Graphics.Color color)
    {
        for (var i = 0; i < group.ChildCount; i++)
        {
            if (group.GetChildAt(i) is AppBarLayout bar) bar.SetBackgroundColor(color);
            else if (group.GetChildAt(i) is ViewGroup inner) Paint(inner, color);
        }
    }
}
