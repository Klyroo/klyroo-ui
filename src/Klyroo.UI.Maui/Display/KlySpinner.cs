namespace Klyroo.UI.Maui;

/// <summary>
/// The activity indicator of the platform in the colors of the theme, for a short wait of unknown length, with an optional text. It turns only while it is on screen.
/// Prefer <see cref="KlySkeleton"/> when the shape of the content is known and <see cref="KlyProgress"/> when the progress is.
/// </summary>
public class KlySpinner : HorizontalStackLayout
{
    /// <summary>Identifies <see cref="Label"/>.</summary>
    public static readonly BindableProperty LabelProperty = BindableProperty.Create(nameof(Label), typeof(string), typeof(KlySpinner), null, propertyChanged: (b, _, _) => ((KlySpinner)b).Refresh());
    /// <summary>Identifies <see cref="AccessibleName"/>.</summary>
    public static readonly BindableProperty AccessibleNameProperty = BindableProperty.Create(nameof(AccessibleName), typeof(string), typeof(KlySpinner), null, propertyChanged: (b, _, _) => ((KlySpinner)b).Refresh());
    /// <summary>Identifies <see cref="Color"/>.</summary>
    public static readonly BindableProperty ColorProperty = BindableProperty.Create(nameof(Color), typeof(KlyColor), typeof(KlySpinner), KlyColor.Primary, propertyChanged: (b, _, _) => ((KlySpinner)b).ApplyStyle());
    /// <summary>Identifies <see cref="Size"/>.</summary>
    public static readonly BindableProperty SizeProperty = BindableProperty.Create(nameof(Size), typeof(KlySize), typeof(KlySpinner), KlySize.Md, propertyChanged: (b, _, _) => ((KlySpinner)b).ApplyStyle());

    private readonly ActivityIndicator _indicator = new() { VerticalOptions = LayoutOptions.Center };
    private readonly Label _label = DisplayParts.NewLabel(14, KlyMauiTheme.TextMuted);

    /// <summary>Creates a spinner.</summary>
    public KlySpinner()
    {
        Spacing = 8;
        HorizontalOptions = LayoutOptions.Start;
        _label.VerticalOptions = LayoutOptions.Center;
        // The description of the control says it once.
        AutomationProperties.SetIsInAccessibleTree(_indicator, false);
        AutomationProperties.SetIsInAccessibleTree(_label, false);
        Add(_indicator);
        Add(_label);
        HandlerChanged += (_, _) => _indicator.IsRunning = Handler is not null;
        ApplyStyle();
        Refresh();
    }

    /// <summary>Text shown next to the indicator. Without it only the indicator shows.</summary>
    public string? Label { get => (string?)GetValue(LabelProperty); set => SetValue(LabelProperty, value); }

    /// <summary>What a screen reader says for the spinner. Defaults to <see cref="Label"/>, else <c>Loading</c>.</summary>
    public string? AccessibleName { get => (string?)GetValue(AccessibleNameProperty); set => SetValue(AccessibleNameProperty, value); }

    /// <summary>Semantic color of the indicator.</summary>
    public KlyColor Color { get => (KlyColor)GetValue(ColorProperty); set => SetValue(ColorProperty, value); }

    /// <summary>Size of the indicator, from <c>Xs</c> (16) to <c>Xl</c> (40).</summary>
    public KlySize Size { get => (KlySize)GetValue(SizeProperty); set => SetValue(SizeProperty, value); }

    private void ApplyStyle()
    {
        _indicator.SetThemeColor(ActivityIndicator.ColorProperty, KlyMauiTheme.Resolve(Color).Text);
        var (side, text) = Size switch
        {
            KlySize.Xs => (16d, 12d),
            KlySize.Sm => (20d, 14d),
            KlySize.Md => (24d, 14d),
            KlySize.Lg => (32d, 16d),
            KlySize.Xl => (40d, 18d),
            _ => throw new ArgumentOutOfRangeException(nameof(Size), Size, null),
        };
        _indicator.WidthRequest = side;
        _indicator.HeightRequest = side;
        _label.FontSize = text;
    }

    private void Refresh()
    {
        _label.Text = Label;
        _label.IsVisible = !string.IsNullOrEmpty(Label);
        SemanticProperties.SetDescription(this, AccessibleName ?? Label ?? "Loading");
    }
}
