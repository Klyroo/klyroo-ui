namespace Klyroo.UI;

/// <summary>Look of a <c>KlyButton</c>.</summary>
public enum KlyButtonVariant
{
    /// <summary>A filled button in the semantic color.</summary>
    Solid,
    /// <summary>A border in the semantic color and no fill.</summary>
    Outline,
    /// <summary>A light tint of the semantic color.</summary>
    Soft,
    /// <summary>A light tint with a border.</summary>
    Subtle,
    /// <summary>No border and no fill until hovered.</summary>
    Ghost,
    /// <summary>Looks like a text link.</summary>
    Link,
}

/// <summary>The <c>type</c> attribute of a <c>KlyButton</c>.</summary>
public enum KlyButtonType
{
    /// <summary>Does nothing by itself, even inside a form (the default).</summary>
    Button,
    /// <summary>Submits the form it belongs to.</summary>
    Submit,
    /// <summary>Resets the form it belongs to.</summary>
    Reset,
}

/// <summary>Look of a <c>KlyCard</c>.</summary>
public enum KlyCardVariant
{
    /// <summary>A border around the card.</summary>
    Outline,
    /// <summary>A tinted background.</summary>
    Soft,
    /// <summary>A tinted background with a border.</summary>
    Subtle,
}

/// <summary>The <c>type</c> attribute of a <c>KlyInput</c>: the kinds of single-line text control the browser offers.</summary>
public enum KlyInputType
{
    /// <summary>Plain text (the default).</summary>
    Text,
    /// <summary>An email address.</summary>
    Email,
    /// <summary>A secret: the browser hides the characters.</summary>
    Password,
    /// <summary>A search term; the browser may add a clear button.</summary>
    Search,
    /// <summary>A telephone number.</summary>
    Tel,
    /// <summary>A web address.</summary>
    Url,
    /// <summary>A number; the value stays text in <c>KlyInput</c>, use <c>KlyInputNumber</c> for a typed number.</summary>
    Number,
    /// <summary>A date picked by the browser (<c>yyyy-MM-dd</c>); <c>KlyInputDate</c> is the typed field.</summary>
    Date,
    /// <summary>A time of day picked by the browser (<c>HH:mm</c>).</summary>
    Time,
    /// <summary>A date and a time without a time zone (<c>datetime-local</c>).</summary>
    DateTimeLocal,
    /// <summary>A month of a year (<c>yyyy-MM</c>).</summary>
    Month,
    /// <summary>A week of a year (<c>yyyy-Www</c>).</summary>
    Week,
}

/// <summary>Direction of a layout.</summary>
public enum KlyOrientation
{
    /// <summary>Along the line of text.</summary>
    Horizontal,
    /// <summary>Top to bottom.</summary>
    Vertical,
}

/// <summary>Look of <c>KlyTabs</c>.</summary>
public enum KlyTabsVariant
{
    /// <summary>The selected tab is a filled pill.</summary>
    Pill,
    /// <summary>The selected tab is marked by an underline.</summary>
    Link,
}

/// <summary>Look of a <c>KlyBlogPost</c> card.</summary>
public enum KlyBlogPostVariant
{
    /// <summary>A border around the card.</summary>
    Outline,
    /// <summary>A tinted background.</summary>
    Soft,
    /// <summary>A tinted background with a border.</summary>
    Subtle,
    /// <summary>A transparent card with the usual padding.</summary>
    Ghost,
    /// <summary>A transparent card that does not clip its content.</summary>
    Naked,
}

/// <summary>State of a <c>KlyChatAttachment</c>.</summary>
public enum KlyChatAttachmentStatus
{
    /// <summary>The file is ready.</summary>
    Idle,
    /// <summary>The file is being uploaded.</summary>
    Uploading,
    /// <summary>The upload failed.</summary>
    Error,
}

/// <summary>Look of a <c>KlyChatAttachment</c>.</summary>
public enum KlyChatAttachmentVariant
{
    /// <summary>A chip with an icon or a small preview, the name and the size.</summary>
    Card,
    /// <summary>The picture alone.</summary>
    Thumbnail,
}

/// <summary>Which side of a collapsible block carries the chevron.</summary>
public enum KlyChatChevron
{
    /// <summary>The chevron is at the end of the header.</summary>
    Trailing,
    /// <summary>The chevron is at the start of the header.</summary>
    Leading,
}

/// <summary>Look of a message bubble. <see cref="Naked"/> has no surface at all.</summary>
public enum KlyChatMessageVariant
{
    /// <summary>A filled bubble in the semantic color.</summary>
    Solid,
    /// <summary>A border and no fill.</summary>
    Outline,
    /// <summary>A light tint of the color.</summary>
    Soft,
    /// <summary>A light tint with a border.</summary>
    Subtle,
    /// <summary>No surface.</summary>
    Naked,
}

/// <summary>Who wrote a <c>KlyChatMessage</c>.</summary>
public enum KlyChatRole
{
    /// <summary>Written by the person using the chat.</summary>
    User,
    /// <summary>Written by the model or the agent.</summary>
    Assistant,
    /// <summary>A notice from the app, such as an instruction or a status.</summary>
    System,
}

/// <summary>Which side of the conversation a message sits on.</summary>
public enum KlyChatSide
{
    /// <summary>At the start of the line.</summary>
    Left,
    /// <summary>At the end of the line.</summary>
    Right,
}

/// <summary>
/// Where a conversation is: nothing pending, the request sent and no answer yet, the answer arriving, or failed.
/// </summary>
public enum KlyChatStatus
{
    /// <summary>Nothing is pending.</summary>
    Idle,
    /// <summary>The request is sent and no answer has started.</summary>
    Submitted,
    /// <summary>The answer is arriving.</summary>
    Streaming,
    /// <summary>The request failed.</summary>
    Error,
}

/// <summary>Look of a <c>KlyChatTool</c>.</summary>
public enum KlyChatToolVariant
{
    /// <summary>One line of text.</summary>
    Inline,
    /// <summary>A bordered block.</summary>
    Card,
}

/// <summary>The element a <c>KlyDashboardNavbar</c> renders as.</summary>
public enum KlyDashboardNavbarElement
{
    /// <summary>A <c>header</c>: the banner landmark of the page when it sits outside any sectioning element, so a page has one.</summary>
    Header,
    /// <summary>A <c>div</c>, for the second navbar of a page, such as the one of a detail panel next to a list.</summary>
    Div,
}

/// <summary>Edge of the screen a <c>KlyDrawer</c> is docked to.</summary>
public enum KlyDrawerDirection
{
    /// <summary>The bottom edge.</summary>
    Bottom,
    /// <summary>The top edge.</summary>
    Top,
    /// <summary>The left edge.</summary>
    Left,
    /// <summary>The right edge.</summary>
    Right,
}

/// <summary>What a toolbar button or a slash-menu item does to the editor.</summary>
public enum KlyEditorAction
{
    /// <summary>Bold text.</summary>
    Bold,
    /// <summary>Italic text.</summary>
    Italic,
    /// <summary>Struck-through text.</summary>
    Strike,
    /// <summary>Underlined text.</summary>
    Underline,
    /// <summary>Inline code.</summary>
    Code,
    /// <summary>A plain paragraph.</summary>
    Paragraph,
    /// <summary>A heading; the level comes from <c>Level</c> (1 to 6).</summary>
    Heading,
    /// <summary>A list with bullets.</summary>
    BulletList,
    /// <summary>A list with numbers.</summary>
    OrderedList,
    /// <summary>A list of items with a checkbox each.</summary>
    TaskList,
    /// <summary>A quotation block.</summary>
    Blockquote,
    /// <summary>A block of code.</summary>
    CodeBlock,
    /// <summary>A horizontal divider.</summary>
    HorizontalRule,
    /// <summary>Sets or removes the link of the selection; the toolbar asks for the address in a small field.</summary>
    Link,
    /// <summary>Inserts an image from an http or https address; the toolbar asks for the address in a small field.</summary>
    Image,
    /// <summary>Removes the formatting of the selection.</summary>
    ClearFormatting,
    /// <summary>Undoes the last change.</summary>
    Undo,
    /// <summary>Redoes the change that was undone.</summary>
    Redo,
    /// <summary>Moves the block holding the selection up. Alt and the up arrow does the same in the text.</summary>
    MoveUp,
    /// <summary>Moves the block holding the selection down. Alt and the down arrow does the same in the text.</summary>
    MoveDown,
}

/// <summary>Where the editor toolbar shows.</summary>
public enum KlyEditorToolbarLayout
{
    /// <summary>Always visible, above the text.</summary>
    Fixed,
    /// <summary>Floats above the selection while some text is selected.</summary>
    Bubble,
}

/// <summary>Look of a <c>KlyEmpty</c> placeholder.</summary>
public enum KlyEmptyVariant
{
    /// <summary>A border around the placeholder.</summary>
    Outline,
    /// <summary>A tinted background.</summary>
    Soft,
    /// <summary>A tinted background with a border.</summary>
    Subtle,
    /// <summary>No surface.</summary>
    Naked,
}

/// <summary>Whether a <c>KlyAlert</c> is a live region, and how urgently it is announced.</summary>
public enum KlyAlertLive
{
    /// <summary>No live region: the alert is read in its place, like any content.</summary>
    None,
    /// <summary>A polite announcement (<c>role="status"</c>) that waits for the user to be idle.</summary>
    Polite,
    /// <summary>An assertive announcement (<c>role="alert"</c>) that interrupts.</summary>
    Assertive,
}

/// <summary>The kind of control of a <c>KlyAuthField</c>.</summary>
public enum KlyAuthFieldType
{
    /// <summary>A text input (the default).</summary>
    Text,
    /// <summary>An email address; the form checks its shape.</summary>
    Email,
    /// <summary>A secret with a button that shows it.</summary>
    Password,
    /// <summary>A search term.</summary>
    Search,
    /// <summary>A telephone number.</summary>
    Tel,
    /// <summary>A web address.</summary>
    Url,
    /// <summary>A number.</summary>
    Number,
    /// <summary>A date.</summary>
    Date,
    /// <summary>A time of day.</summary>
    Time,
    /// <summary>A date and a time without a time zone.</summary>
    DateTimeLocal,
    /// <summary>A month of a year.</summary>
    Month,
    /// <summary>A week of a year.</summary>
    Week,
    /// <summary>A checkbox; its value is <c>"true"</c> or <c>"false"</c>.</summary>
    Checkbox,
    /// <summary>A select over the field's items.</summary>
    Select,
    /// <summary>A one-time code of the configured length.</summary>
    Otp,
}

/// <summary>What a <c>KlyCalendar</c> selects.</summary>
public enum KlyCalendarMode
{
    /// <summary>One date, bound with <c>Value</c>.</summary>
    Single,
    /// <summary>Any number of dates, bound with <c>Values</c>.</summary>
    Multiple,
    /// <summary>A start and an end date, bound with <c>Range</c>.</summary>
    Range,
}

/// <summary>Corner of its content where a <c>KlyChip</c> sits.</summary>
public enum KlyChipPosition
{
    /// <summary>Top end corner.</summary>
    TopRight,
    /// <summary>Top start corner.</summary>
    TopLeft,
    /// <summary>Bottom end corner.</summary>
    BottomRight,
    /// <summary>Bottom start corner.</summary>
    BottomLeft,
}

/// <summary>The alignment of a column of a <c>KlyTable</c>.</summary>
public enum KlyColumnAlign
{
    /// <summary>At the start of the cell.</summary>
    Start,
    /// <summary>At the end of the cell.</summary>
    End,
}

/// <summary>The width below which <c>KlyContentToc</c> collapses behind its title.</summary>
public enum KlyContentTocBreakpoint
{
    /// <summary>1024px.</summary>
    Lg,
    /// <summary>1280px.</summary>
    Xl,
    /// <summary>1536px.</summary>
    Xxl,
}

/// <summary>What a <c>KlyDateTile</c> says beside its calendar tile.</summary>
public enum KlyDateTileMode
{
    /// <summary>The date in the long format of the culture, or the title.</summary>
    Date,
    /// <summary>The days until the date, or since it (today, tomorrow, in 5 days, 3 days overdue), with the title as a caption.</summary>
    Countdown,
    /// <summary>The start and end dates with the number of days, with the title as a caption. Without an end date the tile shows the date.</summary>
    Range,
}

/// <summary>The direction of the change shown beside a <c>KlyStat</c> value. It only chooses the color of the badge.</summary>
public enum KlyDeltaDirection
{
    /// <summary>Success color.</summary>
    Up,
    /// <summary>Error color.</summary>
    Down,
    /// <summary>Neutral color.</summary>
    Flat,
}

/// <summary>
/// The HTML element a layout component renders its box as (the <c>As</c> parameter). Layout components render a
/// generic box by default; pick a landmark element when the box is one, keeping to one <c>main</c> and one top-level <c>header</c> per page.
/// </summary>
public enum KlyElement
{
    /// <summary>A generic box with no meaning of its own.</summary>
    Div,
    /// <summary>A thematic section of a page.</summary>
    Section,
    /// <summary>A self-contained piece of content.</summary>
    Article,
    /// <summary>A complementary landmark, such as a sidebar.</summary>
    Aside,
    /// <summary>A header: the banner landmark of the page when it sits outside any sectioning element.</summary>
    Header,
    /// <summary>A footer: the content-info landmark of the page when it sits outside any sectioning element.</summary>
    Footer,
    /// <summary>The main landmark. A page has only one.</summary>
    Main,
    /// <summary>A navigation landmark.</summary>
    Nav,
}

/// <summary>The layout of a <c>KlyList</c>.</summary>
public enum KlyListVariant
{
    /// <summary>A bullet or an icon before each item.</summary>
    Plain,
    /// <summary>A numbered list that marks done items and the current one.</summary>
    Steps,
    /// <summary>A checklist: numbered items that mark done ones and the current one.</summary>
    Checks,
}

/// <summary>What a <c>KlyMenuItem</c> is.</summary>
public enum KlyMenuItemKind
{
    /// <summary>An action, or a link when <c>Href</c> is set.</summary>
    Item,
    /// <summary>A line between two groups of items.</summary>
    Separator,
    /// <summary>A non-interactive title of a group of items.</summary>
    Heading,
}

/// <summary>The drawing of a <c>KlyMeter</c>.</summary>
public enum KlyMeterLayout
{
    /// <summary>A horizontal bar.</summary>
    Bar,
    /// <summary>A ring with the value in its center.</summary>
    Ring,
    /// <summary>Discrete levels, the ones up to <c>CurrentLevel</c> highlighted.</summary>
    Scale,
}

/// <summary>How an overlay service presents the overlay it opens.</summary>
public enum KlyOverlayKind
{
    /// <summary>A centered modal dialog (<c>KlyModal</c>).</summary>
    Modal,
    /// <summary>A panel on an edge of the screen (<c>KlySlideover</c>).</summary>
    Slideover,
}

/// <summary>
/// Where a floating panel (<c>KlyTooltip</c>, <c>KlyPopover</c>, <c>KlyDropdownMenu</c>) sits against its trigger:
/// a side, optionally aligned to the start or the end of that side. The browser flips it when there is no room.
/// </summary>
public enum KlyPlacement
{
    /// <summary>Above the trigger, centered.</summary>
    Top,
    /// <summary>Above the trigger, aligned to its start edge.</summary>
    TopStart,
    /// <summary>Above the trigger, aligned to its end edge.</summary>
    TopEnd,
    /// <summary>After the trigger on the right, centered.</summary>
    Right,
    /// <summary>On the right of the trigger, aligned to its top.</summary>
    RightStart,
    /// <summary>On the right of the trigger, aligned to its bottom.</summary>
    RightEnd,
    /// <summary>Below the trigger, centered.</summary>
    Bottom,
    /// <summary>Below the trigger, aligned to its start edge.</summary>
    BottomStart,
    /// <summary>Below the trigger, aligned to its end edge.</summary>
    BottomEnd,
    /// <summary>On the left of the trigger, centered.</summary>
    Left,
    /// <summary>On the left of the trigger, aligned to its top.</summary>
    LeftStart,
    /// <summary>On the left of the trigger, aligned to its bottom.</summary>
    LeftEnd,
}

/// <summary>Animation of an indeterminate <c>KlyProgress</c>.</summary>
public enum KlyProgressAnimation
{
    /// <summary>The bar slides across the track and starts again.</summary>
    Carousel,
    /// <summary>The bar moves back and forth.</summary>
    Swing,
}

/// <summary>Line style of a <c>KlySeparator</c>.</summary>
public enum KlySeparatorType
{
    /// <summary>A continuous line.</summary>
    Solid,
    /// <summary>A dashed line.</summary>
    Dashed,
    /// <summary>A dotted line.</summary>
    Dotted,
}

/// <summary>The surface treatment of a read-only block such as <c>KlyFacts</c> or <c>KlyStat</c>: border, background and padding.</summary>
public enum KlySurface
{
    /// <summary>No border, background or padding.</summary>
    Plain,
    /// <summary>A muted background with padding.</summary>
    Muted,
    /// <summary>A border and padding.</summary>
    Bordered,
    /// <summary>A border, an elevated background, padding and a shadow.</summary>
    Elevated,
}

/// <summary>The layout of a <c>KlyText</c>.</summary>
public enum KlyTextVariant
{
    /// <summary>Plain paragraphs.</summary>
    Default,
    /// <summary>A block quote: a start border, italic text and a footer with the author and meta text.</summary>
    Quote,
}

/// <summary>The layout of a <c>KlyTimeline</c>.</summary>
public enum KlyTimelineLayout
{
    /// <summary>Events along a line, vertical or horizontal.</summary>
    Default,
    /// <summary>Events in a row that wraps, each with a marker and no connecting line.</summary>
    Pipeline,
    /// <summary>Compact lines that start with the date and time of each event.</summary>
    Log,
    /// <summary>An agenda: events grouped by day, each with a time column, a length, all-day events and a group of events without a date.</summary>
    Schedule,
}

/// <summary>The state of an event of a <c>KlyTimeline</c>.</summary>
public enum KlyTimelineState
{
    /// <summary>The event happened.</summary>
    Done,
    /// <summary>The event is happening now.</summary>
    Current,
    /// <summary>The event has not happened yet.</summary>
    Upcoming,
}

/// <summary>The element a <c>KlyPageAside</c> renders as.</summary>
public enum KlyPageAsideElement
{
    /// <summary>An <c>aside</c>: a complementary landmark. Name it with <c>aria-label</c> when the page has more than one.</summary>
    Aside,
    /// <summary>A <c>div</c>, inside another landmark.</summary>
    Div,
}

/// <summary>Look of a <c>KlyPageCard</c>.</summary>
public enum KlyPageCardVariant
{
    /// <summary>A border around the card.</summary>
    Outline,
    /// <summary>A tinted background.</summary>
    Soft,
    /// <summary>A tinted background with a border.</summary>
    Subtle,
    /// <summary>A subtle card with a glow that fades in on hover.</summary>
    Spotlight,
}

/// <summary>Characters a <c>KlyPinInput</c> accepts.</summary>
public enum KlyPinInputType
{
    /// <summary>Digits only.</summary>
    Numeric,
    /// <summary>Letters and digits.</summary>
    Alphanumeric,
}

/// <summary>Edge of the screen a <c>KlySlideover</c> comes from.</summary>
public enum KlySlideoverSide
{
    /// <summary>The right edge.</summary>
    Right,
    /// <summary>The left edge.</summary>
    Left,
    /// <summary>The top edge.</summary>
    Top,
    /// <summary>The bottom edge.</summary>
    Bottom,
}

/// <summary>Look of a <c>KlyToggle</c> and of the buttons of a <c>KlyToggleGroup</c>.</summary>
public enum KlyToggleVariant
{
    /// <summary>A border around the button.</summary>
    Outline,
    /// <summary>A tinted background when pressed.</summary>
    Soft,
    /// <summary>No border and no background until hovered or pressed.</summary>
    Ghost,
}
