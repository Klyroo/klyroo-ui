using System.Globalization;
using Klyroo.UI.Theming;
using Microsoft.AspNetCore.Components;

namespace Klyroo.UI;

/// <summary>What a <see cref="KlyChatPrompt"/> tells the <see cref="KlyChatPromptSubmit"/> inside it.</summary>
internal sealed record ChatPromptContext(KlyChatStatus Status, bool Disabled);

internal static class ChatValue
{
    public static string Of(KlyChatRole role) => role switch
    {
        KlyChatRole.User => "user",
        KlyChatRole.Assistant => "assistant",
        KlyChatRole.System => "system",
        _ => throw new ArgumentOutOfRangeException(nameof(role), role, null),
    };

    public static string Of(KlyChatStatus status) => status switch
    {
        KlyChatStatus.Idle => "idle",
        KlyChatStatus.Submitted => "submitted",
        KlyChatStatus.Streaming => "streaming",
        KlyChatStatus.Error => "error",
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, null),
    };

    public static string Of(KlyChatSide side) => side == KlyChatSide.Right ? "right" : "left";

    public static string Of(KlyChatMessageVariant variant) => variant switch
    {
        KlyChatMessageVariant.Solid => "solid",
        KlyChatMessageVariant.Outline => "outline",
        KlyChatMessageVariant.Soft => "soft",
        KlyChatMessageVariant.Subtle => "subtle",
        KlyChatMessageVariant.Naked => "naked",
        _ => throw new ArgumentOutOfRangeException(nameof(variant), variant, null),
    };

    public static string Of(KlyChatAttachmentStatus status) => status switch
    {
        KlyChatAttachmentStatus.Idle => "idle",
        KlyChatAttachmentStatus.Uploading => "uploading",
        KlyChatAttachmentStatus.Error => "error",
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, null),
    };

}

/// <summary>Per-instance class overrides of <see cref="KlyChatMessage"/> slots.</summary>
public sealed record ChatMessageUi : IKlySlotOverrides
{
    /// <summary>Classes merged into the <c>root</c> slot of <see cref="KlyChatMessage"/>, after the theme and the app configuration.</summary>
    public string? Root { get; init; }
    /// <summary>Classes merged into the <c>container</c> slot of <see cref="KlyChatMessage"/>, after the theme and the app configuration.</summary>
    public string? Container { get; init; }
    /// <summary>Classes merged into the <c>leading</c> slot of <see cref="KlyChatMessage"/>, after the theme and the app configuration.</summary>
    public string? Leading { get; init; }
    /// <summary>Classes merged into the <c>wrapper</c> slot of <see cref="KlyChatMessage"/>, after the theme and the app configuration.</summary>
    public string? Wrapper { get; init; }
    /// <summary>Classes merged into the <c>header</c> slot of <see cref="KlyChatMessage"/>, after the theme and the app configuration.</summary>
    public string? Header { get; init; }
    /// <summary>Classes merged into the <c>files</c> slot of <see cref="KlyChatMessage"/>, after the theme and the app configuration.</summary>
    public string? Files { get; init; }
    /// <summary>Classes merged into the <c>content</c> slot of <see cref="KlyChatMessage"/>, after the theme and the app configuration.</summary>
    public string? Content { get; init; }
    /// <summary>Classes merged into the <c>text</c> slot of <see cref="KlyChatMessage"/>, after the theme and the app configuration.</summary>
    public string? Text { get; init; }
    /// <summary>Classes merged into the <c>actions</c> slot of <see cref="KlyChatMessage"/>, after the theme and the app configuration.</summary>
    public string? Actions { get; init; }

    string? IKlySlotOverrides.For(string slot) => slot switch
    {
        "root" => Root,
        "container" => Container,
        "leading" => Leading,
        "wrapper" => Wrapper,
        "header" => Header,
        "files" => Files,
        "content" => Content,
        "text" => Text,
        "actions" => Actions,
        _ => null,
    };
}

/// <summary>Per-instance class overrides of <see cref="KlyChatMessages"/> slots.</summary>
public sealed record ChatMessagesUi : IKlySlotOverrides
{
    /// <summary>Classes merged into the <c>root</c> slot of <see cref="KlyChatMessages"/>, after the theme and the app configuration.</summary>
    public string? Root { get; init; }
    /// <summary>Classes merged into the <c>viewport</c> slot of <see cref="KlyChatMessages"/>, after the theme and the app configuration.</summary>
    public string? Viewport { get; init; }
    /// <summary>Classes merged into the <c>content</c> slot of <see cref="KlyChatMessages"/>, after the theme and the app configuration.</summary>
    public string? Content { get; init; }
    /// <summary>Classes merged into the <c>indicator</c> slot of <see cref="KlyChatMessages"/>, after the theme and the app configuration.</summary>
    public string? Indicator { get; init; }
    /// <summary>Classes merged into the <c>dot</c> slot of <see cref="KlyChatMessages"/>, after the theme and the app configuration.</summary>
    public string? Dot { get; init; }
    /// <summary>Classes merged into the <c>error</c> slot of <see cref="KlyChatMessages"/>, after the theme and the app configuration.</summary>
    public string? Error { get; init; }
    /// <summary>Classes merged into the <c>jump</c> slot of <see cref="KlyChatMessages"/>, after the theme and the app configuration.</summary>
    public string? Jump { get; init; }
    /// <summary>Classes merged into the <c>jumpIcon</c> slot of <see cref="KlyChatMessages"/>, after the theme and the app configuration.</summary>
    public string? JumpIcon { get; init; }
    /// <summary>Classes merged into the <c>status</c> slot of <see cref="KlyChatMessages"/>, after the theme and the app configuration.</summary>
    public string? Status { get; init; }

    string? IKlySlotOverrides.For(string slot) => slot switch
    {
        "root" => Root,
        "viewport" => Viewport,
        "content" => Content,
        "indicator" => Indicator,
        "dot" => Dot,
        "error" => Error,
        "jump" => Jump,
        "jumpIcon" => JumpIcon,
        "status" => Status,
        _ => null,
    };
}

/// <summary>Per-instance class overrides of <see cref="KlyChatPrompt"/> slots.</summary>
public sealed record ChatPromptUi : IKlySlotOverrides
{
    /// <summary>Classes merged into the <c>root</c> slot of <see cref="KlyChatPrompt"/>, after the theme and the app configuration.</summary>
    public string? Root { get; init; }
    /// <summary>Classes merged into the <c>form</c> slot of <see cref="KlyChatPrompt"/>, after the theme and the app configuration.</summary>
    public string? Form { get; init; }
    /// <summary>Classes merged into the <c>attachments</c> slot of <see cref="KlyChatPrompt"/>, after the theme and the app configuration.</summary>
    public string? Attachments { get; init; }
    /// <summary>Classes merged into the <c>row</c> slot of <see cref="KlyChatPrompt"/>, after the theme and the app configuration.</summary>
    public string? Row { get; init; }
    /// <summary>Classes merged into the <c>textarea</c> slot of <see cref="KlyChatPrompt"/>, after the theme and the app configuration.</summary>
    public string? Textarea { get; init; }
    /// <summary>Classes merged into the <c>trailing</c> slot of <see cref="KlyChatPrompt"/>, after the theme and the app configuration.</summary>
    public string? Trailing { get; init; }
    /// <summary>Classes merged into the <c>footer</c> slot of <see cref="KlyChatPrompt"/>, after the theme and the app configuration.</summary>
    public string? Footer { get; init; }

    string? IKlySlotOverrides.For(string slot) => slot switch
    {
        "root" => Root,
        "form" => Form,
        "attachments" => Attachments,
        "row" => Row,
        "textarea" => Textarea,
        "trailing" => Trailing,
        "footer" => Footer,
        _ => null,
    };
}

/// <summary>Per-instance class overrides of <see cref="KlyChatPromptSubmit"/> slots.</summary>
public sealed record ChatPromptSubmitUi : IKlySlotOverrides
{
    /// <summary>Classes merged into the <c>base</c> slot of <see cref="KlyChatPromptSubmit"/>, after the theme and the app configuration.</summary>
    public string? Base { get; init; }
    /// <summary>Classes merged into the <c>icon</c> slot of <see cref="KlyChatPromptSubmit"/>, after the theme and the app configuration.</summary>
    public string? Icon { get; init; }
    /// <summary>Classes merged into the <c>stopIcon</c> slot of <see cref="KlyChatPromptSubmit"/>, after the theme and the app configuration.</summary>
    public string? StopIcon { get; init; }

    string? IKlySlotOverrides.For(string slot) => slot switch
    {
        "base" => Base,
        "icon" => Icon,
        "stopIcon" => StopIcon,
        _ => null,
    };
}

/// <summary>Per-instance class overrides of <see cref="KlyChatPalette"/> slots.</summary>
public sealed record ChatPaletteUi : IKlySlotOverrides
{
    /// <summary>Classes merged into the <c>root</c> slot of <see cref="KlyChatPalette"/>, after the theme and the app configuration.</summary>
    public string? Root { get; init; }
    /// <summary>Classes merged into the <c>content</c> slot of <see cref="KlyChatPalette"/>, after the theme and the app configuration.</summary>
    public string? Content { get; init; }
    /// <summary>Classes merged into the <c>prompt</c> slot of <see cref="KlyChatPalette"/>, after the theme and the app configuration.</summary>
    public string? Prompt { get; init; }

    string? IKlySlotOverrides.For(string slot) => slot switch
    {
        "root" => Root,
        "content" => Content,
        "prompt" => Prompt,
        _ => null,
    };
}

/// <summary>Per-instance class overrides of <see cref="KlyChatAttachment"/> slots.</summary>
public sealed record ChatAttachmentUi : IKlySlotOverrides
{
    /// <summary>Classes merged into the <c>root</c> slot of <see cref="KlyChatAttachment"/>, after the theme and the app configuration.</summary>
    public string? Root { get; init; }
    /// <summary>Classes merged into the <c>leading</c> slot of <see cref="KlyChatAttachment"/>, after the theme and the app configuration.</summary>
    public string? Leading { get; init; }
    /// <summary>Classes merged into the <c>leadingIcon</c> slot of <see cref="KlyChatAttachment"/>, after the theme and the app configuration.</summary>
    public string? LeadingIcon { get; init; }
    /// <summary>Classes merged into the <c>image</c> slot of <see cref="KlyChatAttachment"/>, after the theme and the app configuration.</summary>
    public string? Image { get; init; }
    /// <summary>Classes merged into the <c>wrapper</c> slot of <see cref="KlyChatAttachment"/>, after the theme and the app configuration.</summary>
    public string? Wrapper { get; init; }
    /// <summary>Classes merged into the <c>name</c> slot of <see cref="KlyChatAttachment"/>, after the theme and the app configuration.</summary>
    public string? Name { get; init; }
    /// <summary>Classes merged into the <c>description</c> slot of <see cref="KlyChatAttachment"/>, after the theme and the app configuration.</summary>
    public string? Description { get; init; }
    /// <summary>Classes merged into the <c>remove</c> slot of <see cref="KlyChatAttachment"/>, after the theme and the app configuration.</summary>
    public string? Remove { get; init; }
    /// <summary>Classes merged into the <c>removeIcon</c> slot of <see cref="KlyChatAttachment"/>, after the theme and the app configuration.</summary>
    public string? RemoveIcon { get; init; }

    string? IKlySlotOverrides.For(string slot) => slot switch
    {
        "root" => Root,
        "leading" => Leading,
        "leadingIcon" => LeadingIcon,
        "image" => Image,
        "wrapper" => Wrapper,
        "name" => Name,
        "description" => Description,
        "remove" => Remove,
        "removeIcon" => RemoveIcon,
        _ => null,
    };
}

/// <summary>Per-instance class overrides of <see cref="KlyChatReasoning"/> slots.</summary>
public sealed record ChatReasoningUi : IKlySlotOverrides
{
    /// <summary>Classes merged into the <c>root</c> slot of <see cref="KlyChatReasoning"/>, after the theme and the app configuration.</summary>
    public string? Root { get; init; }
    /// <summary>Classes merged into the <c>trigger</c> slot of <see cref="KlyChatReasoning"/>, after the theme and the app configuration.</summary>
    public string? Trigger { get; init; }
    /// <summary>Classes merged into the <c>leading</c> slot of <see cref="KlyChatReasoning"/>, after the theme and the app configuration.</summary>
    public string? Leading { get; init; }
    /// <summary>Classes merged into the <c>leadingIcon</c> slot of <see cref="KlyChatReasoning"/>, after the theme and the app configuration.</summary>
    public string? LeadingIcon { get; init; }
    /// <summary>Classes merged into the <c>chevronIcon</c> slot of <see cref="KlyChatReasoning"/>, after the theme and the app configuration.</summary>
    public string? ChevronIcon { get; init; }
    /// <summary>Classes merged into the <c>label</c> slot of <see cref="KlyChatReasoning"/>, after the theme and the app configuration.</summary>
    public string? Label { get; init; }
    /// <summary>Classes merged into the <c>content</c> slot of <see cref="KlyChatReasoning"/>, after the theme and the app configuration.</summary>
    public string? Content { get; init; }
    /// <summary>Classes merged into the <c>body</c> slot of <see cref="KlyChatReasoning"/>, after the theme and the app configuration.</summary>
    public string? Body { get; init; }

    string? IKlySlotOverrides.For(string slot) => slot switch
    {
        "root" => Root,
        "trigger" => Trigger,
        "leading" => Leading,
        "leadingIcon" => LeadingIcon,
        "chevronIcon" => ChevronIcon,
        "label" => Label,
        "content" => Content,
        "body" => Body,
        _ => null,
    };
}

/// <summary>Per-instance class overrides of <see cref="KlyChatShimmer"/> slots.</summary>
public sealed record ChatShimmerUi : IKlySlotOverrides
{
    /// <summary>Classes merged into the <c>base</c> slot of <see cref="KlyChatShimmer"/>, after the theme and the app configuration.</summary>
    public string? Base { get; init; }

    string? IKlySlotOverrides.For(string slot) => slot == "base" ? Base : null;
}

/// <summary>Per-instance class overrides of <see cref="KlyChatTool"/> slots.</summary>
public sealed record ChatToolUi : IKlySlotOverrides
{
    /// <summary>Classes merged into the <c>root</c> slot of <see cref="KlyChatTool"/>, after the theme and the app configuration.</summary>
    public string? Root { get; init; }
    /// <summary>Classes merged into the <c>trigger</c> slot of <see cref="KlyChatTool"/>, after the theme and the app configuration.</summary>
    public string? Trigger { get; init; }
    /// <summary>Classes merged into the <c>leading</c> slot of <see cref="KlyChatTool"/>, after the theme and the app configuration.</summary>
    public string? Leading { get; init; }
    /// <summary>Classes merged into the <c>leadingIcon</c> slot of <see cref="KlyChatTool"/>, after the theme and the app configuration.</summary>
    public string? LeadingIcon { get; init; }
    /// <summary>Classes merged into the <c>chevronIcon</c> slot of <see cref="KlyChatTool"/>, after the theme and the app configuration.</summary>
    public string? ChevronIcon { get; init; }
    /// <summary>Classes merged into the <c>label</c> slot of <see cref="KlyChatTool"/>, after the theme and the app configuration.</summary>
    public string? Label { get; init; }
    /// <summary>Classes merged into the <c>suffix</c> slot of <see cref="KlyChatTool"/>, after the theme and the app configuration.</summary>
    public string? Suffix { get; init; }
    /// <summary>Classes merged into the <c>content</c> slot of <see cref="KlyChatTool"/>, after the theme and the app configuration.</summary>
    public string? Content { get; init; }
    /// <summary>Classes merged into the <c>body</c> slot of <see cref="KlyChatTool"/>, after the theme and the app configuration.</summary>
    public string? Body { get; init; }
    /// <summary>Classes merged into the <c>actions</c> slot of <see cref="KlyChatTool"/>, after the theme and the app configuration.</summary>
    public string? Actions { get; init; }

    string? IKlySlotOverrides.For(string slot) => slot switch
    {
        "root" => Root,
        "trigger" => Trigger,
        "leading" => Leading,
        "leadingIcon" => LeadingIcon,
        "chevronIcon" => ChevronIcon,
        "label" => Label,
        "suffix" => Suffix,
        "content" => Content,
        "body" => Body,
        "actions" => Actions,
        _ => null,
    };
}
