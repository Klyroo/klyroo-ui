namespace Klyroo.UI.Internal;

/// <summary>
/// The addresses the link components put in <c>href</c>. They often come from data (a customer's web site, a link a user stored), and Blazor does not
/// filter attribute values, so an address that would run script when clicked (<c>javascript:</c>, <c>vbscript:</c>) or open a document of its own
/// (<c>data:</c>) is left out: the element is drawn without an address. Relative addresses and every other scheme (<c>https:</c>, <c>mailto:</c>,
/// <c>tel:</c>, an app scheme) are kept as they are. <see cref="KlyrooOptions.AllowUnsafeLinks"/> turns the filter off.
/// </summary>
internal static class SafeLinks
{
    /// <summary><paramref name="href"/>, or <see langword="null"/> when it is refused.</summary>
    public static string? Filter(string? href)
    {
        if (string.IsNullOrEmpty(href)) return href;
        // A browser drops tabs and line breaks anywhere in an address, and leading spaces and control characters, before it reads the scheme:
        // "java\tscript:" and " javascript:" are javascript: too.
        Span<char> scheme = stackalloc char[16];
        var length = 0;
        foreach (var ch in href)
        {
            if (ch <= ' ' || ch == '\u007F') continue;
            if (ch == ':') return IsRefused(scheme[..length]) ? null : href;
            // No scheme before the first '/', '?' or '#': a relative address. A scheme is short: past 16 characters it is none of the refused ones.
            if (ch is '/' or '?' or '#' or '\\' || length == scheme.Length) return href;
            scheme[length++] = char.ToLowerInvariant(ch);
        }
        return href;
    }

    private static bool IsRefused(ReadOnlySpan<char> scheme) => scheme is "javascript" or "vbscript" or "data";
}
