using System.Buffers;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;

namespace Klyroo.UI.Theming;

/// <summary>
/// Resolves the classes of every slot of a theme for a given selection of variant values.
/// Results are cached per selection, since a component re-renders far more often than its variants change.
/// </summary>
internal sealed class ThemeResolver(IClassMerger merger)
{
    private const int MaxCachedSelectionsPerTheme = 512;

    // The key of a selection is the value of each variant the theme reads, in the order of their names, each followed by a separator.
    private const char Separator = '\u001F';
    private const char Unset = '\u001E';

    // Keyed weakly: the resolver lives as long as the app, a theme only as long as what holds it (its options, or a component that builds its own).
    private readonly ConditionalWeakTable<ComponentTheme, ThemeCache> _cache = new();

    /// <summary>What the resolver keeps about a frozen theme: the variants it reads, their defaults, and the slots resolved per selection.</summary>
    private sealed class ThemeCache
    {
        public ThemeCache(ComponentTheme theme)
        {
            Defaults = new Dictionary<string, string>(theme.DefaultVariants, StringComparer.Ordinal);
            // Only these variants change the classes (Compute reads nothing else), so a selection key covers them and no other.
            Names = [.. theme.Variants.Keys.Concat(Defaults.Keys).Concat(theme.CompoundVariants.SelectMany(c => c.When.Keys)).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
            Lookup = Sets.GetAlternateLookup<ReadOnlySpan<char>>();
        }

        public Dictionary<string, string> Defaults { get; }
        public string[] Names { get; }
        public ConcurrentDictionary<string, SlotSet> Sets { get; } = new(StringComparer.Ordinal);
        public ConcurrentDictionary<string, SlotSet>.AlternateLookup<ReadOnlySpan<char>> Lookup { get; }
        public SlotSet? UnstyledSet { get; set; }
    }

    public IReadOnlyDictionary<string, string> Resolve(ComponentTheme theme, IReadOnlyDictionary<string, string?> selection, bool unstyled = false) =>
        ResolveSet(theme, selection, unstyled).Classes;

    /// <summary>
    /// The classes of every slot for <paramref name="selection"/>. A selection seen before returns the same <see cref="SlotSet"/> and allocates nothing:
    /// its key is written on the stack and looked up as a span.
    /// </summary>
    public SlotSet ResolveSet(ComponentTheme theme, IReadOnlyDictionary<string, string?> selection, bool unstyled = false)
    {
        // From here the theme is read-only: the cache below would otherwise serve classes computed before a later change.
        theme.Freeze();
        var cache = _cache.GetValue(theme, static t => new ThemeCache(t));
        if (unstyled)
        {
            return GetUnstyledSet(theme, cache);
        }

        char[]? rented = null;
        Span<char> buffer = stackalloc char[256];
        var length = 0;
        try
        {
            foreach (var name in cache.Names)
            {
                var value = selection.TryGetValue(name, out var chosen) && chosen is not null ? chosen : cache.Defaults.GetValueOrDefault(name);
                AppendKeyPart(ref buffer, ref rented, ref length, value);
            }

            var key = buffer[..length];
            if (cache.Lookup.TryGetValue(key, out var cached))
            {
                return cached;
            }

            var resolved = new SlotSet(Compute(theme, Effective(cache.Defaults, selection)));
            // Custom colors or sizes could make the selection space unbounded: stop caching past a limit.
            if (cache.Sets.Count < MaxCachedSelectionsPerTheme)
            {
                cache.Sets.TryAdd(key.ToString(), resolved);
            }
            return resolved;
        }
        finally
        {
            if (rented is not null) ArrayPool<char>.Shared.Return(rented);
        }
    }

    /// <summary>
    /// Zero-allocation span overload: resolves the classes of every slot for <paramref name="selection"/> without allocating a dictionary on the caller side.
    /// </summary>
    public SlotSet ResolveSet(ComponentTheme theme, ReadOnlySpan<(string Variant, string? Value)> selection, bool unstyled = false)
    {
        theme.Freeze();
        var cache = _cache.GetValue(theme, static t => new ThemeCache(t));
        if (unstyled)
        {
            return GetUnstyledSet(theme, cache);
        }

        char[]? rented = null;
        Span<char> buffer = stackalloc char[256];
        var length = 0;
        try
        {
            foreach (var name in cache.Names)
            {
                string? chosen = null;
                for (var i = selection.Length - 1; i >= 0; i--)
                {
                    if (string.Equals(selection[i].Variant, name, StringComparison.Ordinal))
                    {
                        chosen = selection[i].Value;
                        break;
                    }
                }
                var value = chosen ?? cache.Defaults.GetValueOrDefault(name);
                AppendKeyPart(ref buffer, ref rented, ref length, value);
            }

            var key = buffer[..length];
            if (cache.Lookup.TryGetValue(key, out var cached))
            {
                return cached;
            }

            var resolved = new SlotSet(Compute(theme, Effective(cache.Defaults, selection)));
            if (cache.Sets.Count < MaxCachedSelectionsPerTheme)
            {
                cache.Sets.TryAdd(key.ToString(), resolved);
            }
            return resolved;
        }
        finally
        {
            if (rented is not null) ArrayPool<char>.Shared.Return(rented);
        }
    }

    private static SlotSet GetUnstyledSet(ComponentTheme theme, ThemeCache cache)
    {
        var empty = cache.UnstyledSet;
        if (empty is not null)
        {
            return empty;
        }
        var dict = new Dictionary<string, string>(theme.Slots.Count, StringComparer.Ordinal);
        foreach (var slot in theme.Slots.Keys)
        {
            dict[slot] = "";
        }
        empty = new SlotSet(dict);
        cache.UnstyledSet = empty;
        return empty;
    }

    private static void AppendKeyPart(ref Span<char> buffer, ref char[]? rented, ref int length, string? value)
    {
        var needed = (value?.Length ?? 1) + 1;
        if (length + needed > buffer.Length)
        {
            var larger = ArrayPool<char>.Shared.Rent(Math.Max(buffer.Length * 2, length + needed));
            buffer[..length].CopyTo(larger);
            if (rented is not null) ArrayPool<char>.Shared.Return(rented);
            rented = larger;
            buffer = larger;
        }
        if (value is null)
        {
            buffer[length++] = Unset;
        }
        else
        {
            value.CopyTo(buffer[length..]);
            length += value.Length;
        }
        buffer[length++] = Separator;
    }

    /// <summary>Merges per-instance overrides on top of resolved theme classes.</summary>
    public string Merge(params string?[] classes) => merger.Merge(classes);

    private static Dictionary<string, string> Effective(Dictionary<string, string> defaults, IReadOnlyDictionary<string, string?> selection)
    {
        var effective = new Dictionary<string, string>(defaults, StringComparer.Ordinal);
        foreach (var (variant, value) in selection)
        {
            if (value is not null)
            {
                effective[variant] = value;
            }
        }
        return effective;
    }

    private static Dictionary<string, string> Effective(Dictionary<string, string> defaults, ReadOnlySpan<(string Variant, string? Value)> selection)
    {
        var effective = new Dictionary<string, string>(defaults, StringComparer.Ordinal);
        foreach (var (variant, value) in selection)
        {
            if (value is not null)
            {
                effective[variant] = value;
            }
        }
        return effective;
    }

    private IReadOnlyDictionary<string, string> Compute(ComponentTheme theme, Dictionary<string, string> effective)
    {
        var parts = theme.Slots.ToDictionary(s => s.Key, s => new List<string?> { s.Value }, StringComparer.Ordinal);

        foreach (var (variant, values) in theme.Variants)
        {
            if (effective.TryGetValue(variant, out var value) && values.TryGetValue(value, out var slotClasses))
            {
                Add(parts, slotClasses);
            }
        }

        foreach (var compound in theme.CompoundVariants)
        {
            if (compound.When.All(c => effective.TryGetValue(c.Key, out var v) && v == c.Value))
            {
                Add(parts, compound.Classes);
            }
        }

        return parts.ToDictionary(p => p.Key, p => merger.Merge([.. p.Value]), StringComparer.Ordinal);
    }

    private static void Add(Dictionary<string, List<string?>> parts, SlotClasses classes)
    {
        foreach (var (slot, value) in classes)
        {
            parts[slot].Add(value);
        }
    }
}
