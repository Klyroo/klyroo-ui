namespace Klyroo.UI;

public sealed partial record KlyMessages
{
    /// <summary>Placeholder and accessible name of the search field of <c>KlyCommandPalette</c>.</summary>
    public string SearchCommands { get; init; } = "Search commands";
    /// <summary>Text shown by <c>KlyCommandPalette</c> when no command matches the search.</summary>
    public string NoCommandResults { get; init; } = "No results found";

    /// <summary>Announced to screen readers after filtering; <c>{0}</c> is the number of results.</summary>
    public string CommandResults { get; init; } = "{0} results available";
    /// <summary>Accessible name of the "Esc" button that closes a <c>KlyCommandPalette</c> opened with <c>CloseOnSelect</c> (a content search, a dashboard search). It starts with the visible text of the button, so a voice control user can say it (WCAG 2.5.3).</summary>
    public string CommandPaletteClose { get; init; } = "Esc to close";
    /// <summary>Accessible name of the menu of <c>KlyContextMenu</c>.</summary>
    public string ContextMenu { get; init; } = "Context menu";
    /// <summary>Accessible name of <c>KlyColorModeButton</c> and <c>KlyColorModeSwitch</c>.</summary>
    public string ToggleColorMode { get; init; } = "Toggle dark mode";
    /// <summary>Accessible name of <c>KlyColorModeSelect</c>.</summary>
    public string ColorMode { get; init; } = "Color mode";
    /// <summary>Label of the light option of <c>KlyColorModeSelect</c>.</summary>
    public string ColorModeLight { get; init; } = "Light";
    /// <summary>Label of the dark option of <c>KlyColorModeSelect</c>.</summary>
    public string ColorModeDark { get; init; } = "Dark";
    /// <summary>Label of the option of <c>KlyColorModeSelect</c> that follows the system setting.</summary>
    public string ColorModeSystem { get; init; } = "System";

    /// <summary>Label of the cancel button of the dialog opened by <c>IKlyOverlayService.ConfirmAsync</c>.</summary>
    public string Cancel { get; init; } = "Cancel";
    /// <summary>Label of the confirm button of the dialog opened by <c>IKlyOverlayService.ConfirmAsync</c>.</summary>
    public string Confirm { get; init; } = "Confirm";
}
