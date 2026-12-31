namespace Klyroo.UI.Internal;

/// <summary>The items of one heading, or items with none (<see cref="Label"/> is null) that are listed as they are.</summary>
internal sealed record SelectSection<TValue>(string? Label, IReadOnlyList<IKlySelectItem<TValue>> Items);

internal static class SelectSections
{
    /// <summary>
    /// Splits items by <see cref="KlySelectItem{TValue}.Group"/>: the items without a group first, in their order and with no heading,
    /// then each group in the order of its first item, with all its items. Items with no group at all are one section with no
    /// heading, so a list that does not use groups renders exactly as it always did.
    /// </summary>
    public static IReadOnlyList<SelectSection<TValue>> Of<TValue>(IReadOnlyList<IKlySelectItem<TValue>> items)
    {
        if (!items.Any(i => !string.IsNullOrEmpty(i.Group))) return [new SelectSection<TValue>(null, items)];

        var loose = new List<IKlySelectItem<TValue>>();
        var groups = new List<SelectSection<TValue>>();
        var lists = new Dictionary<string, List<IKlySelectItem<TValue>>>(StringComparer.Ordinal);
        foreach (var item in items)
        {
            if (string.IsNullOrEmpty(item.Group)) loose.Add(item);
            else if (lists.TryGetValue(item.Group, out var list)) list.Add(item);
            else
            {
                list = [item];
                lists[item.Group] = list;
                groups.Add(new SelectSection<TValue>(item.Group, list));
            }
        }
        return loose.Count == 0 ? groups : [new SelectSection<TValue>(null, loose), .. groups];
    }
}
