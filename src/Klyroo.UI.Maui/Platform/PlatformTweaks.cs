namespace Klyroo.UI.Maui;

/// <summary>What the shared code cannot say: details of the native views, applied when a control gets its handler.</summary>
internal static class PlatformTweaks
{
    /// <summary>The frame of a field draws the border and the padding, so the native text view must draw neither.</summary>
    public static void RemoveNativeFieldChrome(View control)
    {
#if ANDROID
        if (control.Handler?.PlatformView is Android.Widget.EditText editText)
        {
            // An EditText draws an underline from its background tint, and carries a padding of its own.
            editText.BackgroundTintList = Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
            editText.SetPadding(0, 0, 0, 0);
        }
#elif IOS || MACCATALYST
        // An Entry, a Picker, a DatePicker and a TimePicker are text fields with a rounded border of their own; an Editor starts its text 5 points further in.
        if (control.Handler?.PlatformView is UIKit.UITextField textField) textField.BorderStyle = UIKit.UITextBorderStyle.None;
        else if (control.Handler?.PlatformView is UIKit.UITextView textView) textView.TextContainer.LineFragmentPadding = 0;
#endif
    }
}
