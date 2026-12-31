namespace Klyroo.UI.Maui.Tests;

public class ThemeTests
{
    [Theory]
    [InlineData("primary")]
    [InlineData("secondary")]
    [InlineData("success")]
    [InlineData("info")]
    [InlineData("warning")]
    [InlineData("error")]
    [InlineData("neutral")]
    public void Every_built_in_color_resolves(string name)
    {
        var set = KlyMauiTheme.Resolve(name);

        Assert.NotEqual(set.Fill.Light, Colors.Transparent);
        Assert.NotEqual(set.Contrast.Light, set.Fill.Light);
    }

    [Fact]
    public void Primary_is_the_lime_of_the_web_theme_in_both_modes()
    {
        var primary = KlyMauiTheme.Resolve(KlyColor.Primary);

        Assert.Equal(Color.FromArgb("#b6ff00"), primary.Fill.Light);
        Assert.Equal(Color.FromArgb("#b6ff00"), primary.Fill.Dark);
        Assert.Equal(Color.FromArgb("#3b5900"), primary.Text.Light);
    }

    [Fact]
    public void An_unregistered_color_says_how_to_register_it()
    {
        var error = Assert.Throws<InvalidOperationException>(() => KlyMauiTheme.Resolve("brand-unregistered"));

        Assert.Contains("KlyMauiTheme.Register", error.Message);
        Assert.Contains("brand-unregistered", error.Message);
    }

    [Fact]
    public void A_registered_color_resolves_and_is_used_by_a_control()
    {
        var set = new KlyColorSet(KlyThemeColor.FromHex("#ff00ff", "#aa00aa"), KlyThemeColor.FromHex("#880088", "#ff88ff"), KlyThemeColor.FromHex("#ffffff", "#000000"));
        KlyMauiTheme.Register("brand-registered", set);

        Assert.Equal(set, KlyMauiTheme.Resolve("brand-registered"));
        var badge = new KlyBadge { Text = "x", Color = "brand-registered" };
        Assert.Equal("brand-registered", badge.Color.Value);
    }

    [Fact]
    public void A_color_with_no_name_is_refused_and_default_resolves_to_primary()
    {
        Assert.Throws<ArgumentException>(() => new KlyColor(" "));
        Assert.Equal("primary", default(KlyColor).Value);
        Assert.Equal(KlyColor.Primary, default(KlyColor));
    }

    [Fact]
    public void Palettes_and_WCAG_contrast_solver_work_in_KlyMauiTheme()
    {
        try
        {
            KlyMauiTheme.Apply(colors =>
            {
                colors.Primary = KlyPalette.Blue;
                colors.Neutral = KlyPalette.Zinc;
                colors.Add("brand", KlyPalette.Indigo);
            });

            var primary = KlyMauiTheme.Resolve(KlyColor.Primary);
            Assert.NotEqual(Color.FromArgb("#b6ff00"), primary.Fill.Light);
            var brand = KlyMauiTheme.Resolve("brand");
            Assert.NotEqual(Colors.Transparent, brand.Fill.Light);

            // Flat palette cannot meet WCAG contrast rules when AllowLowContrast is false
            var flat = KlyPalette.Custom("flat", Enumerable.Repeat("#808080", 11).ToArray());
            Assert.Throws<InvalidOperationException>(() => KlyMauiTheme.Register("flat-brand", flat));

            KlyMauiTheme.Register("flat-brand", flat, allowLowContrast: true);
            Assert.NotEqual(Colors.Transparent, KlyMauiTheme.Resolve("flat-brand").Fill.Light);
        }
        finally
        {
            KlyMauiTheme.Reset();
        }
    }

    [Fact]
    public void Twelve_locales_and_messages_are_wired_into_KlyMauiTheme()
    {
        try
        {
            Assert.Equal(12, KlyMauiTheme.Locales.Count);
            KlyMauiTheme.Locale = KlyLocales.Fr;
            Assert.Equal("fr", KlyMauiTheme.CurrentLocale.Code);
            Assert.Equal(KlyLocales.Fr.Messages.Close, KlyMauiTheme.Messages.Close);

            KlyMauiTheme.Locale = KlyLocales.Ar;
            Assert.Equal(KlyDirection.Rtl, KlyMauiTheme.CurrentLocale.Dir);
        }
        finally
        {
            KlyMauiTheme.Reset();
        }
    }

    [Fact]
    public void WithAlpha_changes_both_modes_and_keeps_the_hue()
    {
        var tinted = KlyThemeColor.FromHex("#ff0000", "#00ff00").WithAlpha(0.1f);

        Assert.Equal(0.1f, tinted.Light.Alpha, 3);
        Assert.Equal(0.1f, tinted.Dark.Alpha, 3);
        Assert.Equal(1f, tinted.Light.Red);
        Assert.Equal(1f, tinted.Dark.Green);
    }

    [Fact]
    public void Surfaces_follow_the_web_variants()
    {
        var c = KlyMauiTheme.Resolve(KlyColor.Success);

        var solid = Surface.For(KlyButtonVariant.Solid, c);
        Assert.Equal(c.Fill, solid.Background);
        Assert.Equal(c.Contrast, solid.Text);
        Assert.Equal(1, solid.StrokeThickness);

        var soft = Surface.For(KlyButtonVariant.Soft, c);
        Assert.Equal(0.1f, soft.Background.Light.Alpha, 3);
        Assert.Equal(c.Text, soft.Text);
        Assert.Equal(0, soft.StrokeThickness);

        var outline = Surface.For(KlyButtonVariant.Outline, c);
        Assert.Equal(KlyThemeColor.Transparent, outline.Background);
        Assert.Equal(0.75f, outline.Stroke.Light.Alpha, 3);

        var subtle = Surface.For(KlyButtonVariant.Subtle, c);
        Assert.Equal(soft.Background, subtle.Background);
        Assert.Equal(outline.Stroke, subtle.Stroke);

        Assert.Equal(Surface.For(KlyButtonVariant.Ghost, c), Surface.For(KlyButtonVariant.Link, c));
        Assert.Equal(0, Surface.For(KlyButtonVariant.Ghost, c).StrokeThickness);
    }

    [Fact]
    public void Badge_and_alert_variants_map_onto_the_same_surfaces()
    {
        var c = KlyMauiTheme.Resolve(KlyColor.Info);

        Assert.Equal(Surface.For(KlyButtonVariant.Solid, c), Surface.For(KlyVariant.Solid, c));
        Assert.Equal(Surface.For(KlyButtonVariant.Outline, c), Surface.For(KlyVariant.Outline, c));
        Assert.Equal(Surface.For(KlyButtonVariant.Soft, c), Surface.For(KlyVariant.Soft, c));
        Assert.Equal(Surface.For(KlyButtonVariant.Subtle, c), Surface.For(KlyVariant.Subtle, c));
    }

    [Fact]
    public void Text_tokens_keep_the_values_of_the_web_theme()
    {
        Assert.Equal(Color.FromArgb("#374151"), KlyMauiTheme.TextToned.Light);
        Assert.Equal(Color.FromArgb("#cbd5e1"), KlyMauiTheme.TextToned.Dark);
    }
}
