namespace Klyroo.UI;

public static partial class KlyLocales
{
    /// <summary>English.</summary>
    public static KlyLocale En => field ??= new("en", "English", KlyDirection.Ltr, new KlyMessages());
}
