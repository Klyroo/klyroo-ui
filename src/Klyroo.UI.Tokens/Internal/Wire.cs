namespace Klyroo.UI.Internal;

/// <summary>The text an enum takes in rendered markup: HTML attribute values and tag names, always the same lowercase or kebab-case spelling.</summary>
internal static class Wire
{
    public static string Of(KlyPlacement placement) => placement switch
    {
        KlyPlacement.Top => "top",
        KlyPlacement.TopStart => "top-start",
        KlyPlacement.TopEnd => "top-end",
        KlyPlacement.Right => "right",
        KlyPlacement.RightStart => "right-start",
        KlyPlacement.RightEnd => "right-end",
        KlyPlacement.Bottom => "bottom",
        KlyPlacement.BottomStart => "bottom-start",
        KlyPlacement.BottomEnd => "bottom-end",
        KlyPlacement.Left => "left",
        KlyPlacement.LeftStart => "left-start",
        KlyPlacement.LeftEnd => "left-end",
        _ => throw new ArgumentOutOfRangeException(nameof(placement), placement, null),
    };

    public static string Of(KlySurface surface) => surface switch
    {
        KlySurface.Plain => "plain",
        KlySurface.Muted => "muted",
        KlySurface.Bordered => "bordered",
        KlySurface.Elevated => "elevated",
        _ => throw new ArgumentOutOfRangeException(nameof(surface), surface, null),
    };

    public static string Of(KlyButtonType type) => type switch
    {
        KlyButtonType.Button => "button",
        KlyButtonType.Submit => "submit",
        KlyButtonType.Reset => "reset",
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, null),
    };

    public static string Of(KlyInputType type) => type switch
    {
        KlyInputType.Text => "text",
        KlyInputType.Email => "email",
        KlyInputType.Password => "password",
        KlyInputType.Search => "search",
        KlyInputType.Tel => "tel",
        KlyInputType.Url => "url",
        KlyInputType.Number => "number",
        KlyInputType.Date => "date",
        KlyInputType.Time => "time",
        KlyInputType.DateTimeLocal => "datetime-local",
        KlyInputType.Month => "month",
        KlyInputType.Week => "week",
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, null),
    };

    public static string Of(KlyElement element) => element switch
    {
        KlyElement.Div => "div",
        KlyElement.Section => "section",
        KlyElement.Article => "article",
        KlyElement.Aside => "aside",
        KlyElement.Header => "header",
        KlyElement.Footer => "footer",
        KlyElement.Main => "main",
        KlyElement.Nav => "nav",
        _ => throw new ArgumentOutOfRangeException(nameof(element), element, null),
    };

    public static string Of(KlyDirection direction) => direction switch
    {
        KlyDirection.Ltr => "ltr",
        KlyDirection.Rtl => "rtl",
        KlyDirection.Auto => "auto",
        _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, null),
    };
}
