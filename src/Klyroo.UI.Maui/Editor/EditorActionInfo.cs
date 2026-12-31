namespace Klyroo.UI.Maui;

/// <summary>Names and icons of the editor actions: the English labels of the web editor, and its Lucide icons.</summary>
internal static class EditorActionInfo
{
    public static string Label(KlyEditorAction action, int level) => action switch
    {
        KlyEditorAction.Bold => "Bold",
        KlyEditorAction.Italic => "Italic",
        KlyEditorAction.Strike => "Strikethrough",
        KlyEditorAction.Underline => "Underline",
        KlyEditorAction.Code => "Code",
        KlyEditorAction.Paragraph => "Paragraph",
        KlyEditorAction.Heading => $"Heading {level}",
        KlyEditorAction.BulletList => "Bulleted list",
        KlyEditorAction.OrderedList => "Numbered list",
        KlyEditorAction.TaskList => "Task list",
        KlyEditorAction.Blockquote => "Quote",
        KlyEditorAction.CodeBlock => "Code block",
        KlyEditorAction.HorizontalRule => "Divider",
        KlyEditorAction.Link => "Link",
        KlyEditorAction.Image => "Image",
        KlyEditorAction.ClearFormatting => "Clear formatting",
        KlyEditorAction.Undo => "Undo",
        KlyEditorAction.Redo => "Redo",
        KlyEditorAction.MoveUp => "Move block up",
        KlyEditorAction.MoveDown => "Move block down",
        _ => throw new ArgumentOutOfRangeException(nameof(action), action, null),
    };

    public static string IconName(KlyEditorAction action, int level) => action switch
    {
        KlyEditorAction.Bold => "bold",
        KlyEditorAction.Italic => "italic",
        KlyEditorAction.Strike => "strikethrough",
        KlyEditorAction.Underline => "underline",
        KlyEditorAction.Code => "code",
        KlyEditorAction.Paragraph => "pilcrow",
        KlyEditorAction.Heading => level switch { 1 => "heading-1", 2 => "heading-2", 3 => "heading-3", _ => "heading-4" },
        KlyEditorAction.BulletList => "list",
        KlyEditorAction.OrderedList => "list-ordered",
        KlyEditorAction.TaskList => "list-todo",
        KlyEditorAction.Blockquote => "quote",
        KlyEditorAction.CodeBlock => "square-code",
        KlyEditorAction.HorizontalRule => "minus",
        KlyEditorAction.Link => "link",
        KlyEditorAction.Image => "image",
        KlyEditorAction.ClearFormatting => "remove-formatting",
        KlyEditorAction.Undo => "undo-2",
        KlyEditorAction.Redo => "redo-2",
        KlyEditorAction.MoveUp => KlyIconNames.ArrowUp,
        KlyEditorAction.MoveDown => KlyIconNames.ArrowDown,
        _ => "",
    };

    /// <summary>Buttons that stay pressed while the selection has the format.</summary>
    public static bool IsToggle(KlyEditorAction action) => action is
        KlyEditorAction.Bold or KlyEditorAction.Italic or KlyEditorAction.Strike or KlyEditorAction.Underline or KlyEditorAction.Code or KlyEditorAction.Heading or
        KlyEditorAction.BulletList or KlyEditorAction.OrderedList or KlyEditorAction.TaskList or KlyEditorAction.Blockquote or KlyEditorAction.CodeBlock or KlyEditorAction.Link;
}
