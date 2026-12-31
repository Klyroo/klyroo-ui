namespace Klyroo.UI.Maui;

/// <summary>A container with the Klyroo.UI card look. Put any view in <see cref="Border.Content"/>; the padding is 16 and can be changed with <see cref="Border.Padding"/>.</summary>
public class KlyCard : Border
{
    /// <summary>Identifies <see cref="Variant"/>.</summary>
    public static readonly BindableProperty VariantProperty = BindableProperty.Create(nameof(Variant), typeof(KlyCardVariant), typeof(KlyCard), KlyCardVariant.Outline, propertyChanged: (b, _, _) => ((KlyCard)b).ApplyStyle());

    /// <summary>Creates a card.</summary>
    public KlyCard()
    {
        Padding = new Thickness(16);
        this.SetRadius(KlyMauiTheme.RadiusOf(2));
        ApplyStyle();
    }

    /// <summary>Look of the card: <c>Outline</c>, <c>Soft</c> or <c>Subtle</c>.</summary>
    public KlyCardVariant Variant { get => (KlyCardVariant)GetValue(VariantProperty); set => SetValue(VariantProperty, value); }

    private void ApplyStyle()
    {
        var tint = KlyMauiTheme.BackgroundElevated.WithAlpha(0.5f);
        this.Apply(Variant switch
        {
            KlyCardVariant.Outline => new Surface(KlyMauiTheme.Background, KlyMauiTheme.Border, 1, KlyMauiTheme.Text),
            KlyCardVariant.Soft => new Surface(tint, KlyThemeColor.Transparent, 0, KlyMauiTheme.Text),
            KlyCardVariant.Subtle => new Surface(tint, KlyMauiTheme.Border, 1, KlyMauiTheme.Text),
            _ => throw new ArgumentOutOfRangeException(nameof(Variant), Variant, null),
        });
    }
}
