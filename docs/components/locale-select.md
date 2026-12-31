# LocaleSelect

A select of locales that writes the ASP.NET Core culture cookie and reloads the page.

## Examples

### Locale select

Server setup: app.UseRequestLocalization(...) with the same cultures; the default cookie provider reads the cookie. Components follow the culture automatically. In WebAssembly, render KlyCultureMeta in the head and call ApplyServerCultureAsync in the client Program.cs so the client picks the same culture.

```razor demo="LocaleSelectExample"
@using System.Globalization
@inject KlyrooOptions Options
@* Needs app.UseRequestLocalization with the same cultures on the server: the select only writes the culture cookie.
   Without Locales it offers KlyrooOptions.Locales, the twelve built-in ones. *@
<div class="flex flex-col items-center gap-3">
    <KlyLocaleSelect data-testid="locale-select" />
    <p class="text-sm text-(--klyroo-text-muted)">Current UI culture: <code data-testid="locale-current">@CultureInfo.CurrentUICulture.Name</code></p>
    <div class="flex items-center gap-3" data-testid="locale-formats">
        <KlyInputTime Value="@(new TimeOnly(15, 30))" AriaLabel="Time" />
        <KlyCalendar Value="@(new DateOnly(2026, 11, 20))" Size="KlySize.Sm" AriaLabel="Calendar" />
    </div>
    <p class="text-sm text-(--klyroo-text-muted)">Formats of the components: <code data-testid="locale-format-culture">@CultureInfo.CurrentCulture.Name</code></p>
    <p class="text-sm text-(--klyroo-text-muted)">Locale of the components: <code data-testid="locale-resolved">@Options.ResolveLocale(CultureInfo.CurrentUICulture).Code</code></p>
</div>
```

### Locales per subtree

KlyApp Locale sets the texts, the direction and the date and number culture of everything inside it. Arabic is right to left.

```razor demo="LocalePanelsExample"
@* One KlyApp per locale: its texts, its writing direction and the culture of its dates and numbers apply to everything inside.
   Nothing here needs interactivity, so it renders the same in every mode. *@
<div class="grid w-full gap-4 md:grid-cols-3">
    @foreach (var locale in _locales)
    {
        <KlyApp Locale="locale" Toaster="false" Class="flex flex-col gap-3 rounded-lg border border-(--klyroo-border) p-4" data-testid="@($"locale-panel-{locale.Code}")">
            <p class="font-medium">@locale.Name <span class="text-xs text-(--klyroo-text-muted)">(@locale.Code, @locale.DirAttribute)</span></p>
            <KlyFileUpload MaxSize="1536" />
            <KlyCalendar Value="@_date" Size="KlySize.Sm" />
        </KlyApp>
    }
</div>

@code {
    private static readonly KlyLocale[] _locales = [KlyLocales.Fr, KlyLocales.Ar, KlyLocales.Ja];
    private readonly DateOnly _date = new(2026, 3, 5);
}
```

### Switching at runtime

Changing the Locale parameter re-renders the components below in the new language. The buttons need interactivity.

```razor demo="LocaleSwitchExample"
@* Changing the Locale parameter of KlyApp re-renders every component below it, in the new language and direction.
   The buttons need interactivity (they render disabled until the page is interactive); to follow the language of the
   user on every load, rely on the automatic locale and KlyLocaleSelect instead. *@
<div class="flex w-full flex-col gap-4">
    <div class="flex flex-wrap gap-2" role="group" aria-label="Locale">
        @foreach (var locale in _locales)
        {
            <KlyButton Label="@locale.Name" Variant="@(locale == _locale ? KlyButtonVariant.Solid : KlyButtonVariant.Outline)" OnClick="() => Select(locale)" data-testid="@($"locale-switch-{locale.Code}")" />
        }
    </div>
    <KlyApp Locale="_locale" Toaster="false" Class="flex flex-col gap-3 rounded-lg border border-(--klyroo-border) p-4" data-testid="locale-switch-panel">
        <p>Locale: <code data-testid="locale-switch-code">@_locale.Code</code>, direction: <code data-testid="locale-switch-dir">@_locale.DirAttribute</code></p>
        <KlyFileUpload MaxSize="2048" />
        <KlyPagination Total="50" Page="2" />
    </KlyApp>
</div>

@code {
    private static readonly KlyLocale[] _locales = [KlyLocales.En, KlyLocales.Fr, KlyLocales.Ar];
    private KlyLocale _locale = KlyLocales.En;

    private void Select(KlyLocale locale) => _locale = locale;
}
```

### Extending a locale

KlyLocales.Extend keeps every message you do not override.

```razor demo="LocaleExtendExample"
@* KlyLocales.Extend derives a locale and overrides only the messages you list; the others are kept. *@
<KlyApp Locale="_canadian" Toaster="false" Class="flex w-full flex-col gap-3" data-testid="locale-extend">
    <p>Locale: <code data-testid="locale-extend-code">@_canadian.Code</code></p>
    <KlyFileUpload MaxSize="1536" />
</KlyApp>

@code {
    private static readonly KlyLocale _canadian = KlyLocales.Extend(KlyLocales.Fr, code: "fr-CA", name: "Français (Canada)",
        messages: m => m with { DropFiles = "Glissez-déposez vos fichiers ici ou cliquez pour parcourir" });
}
```

## API

### `KlyLocaleSelect`

Select of the available locales. Choosing one writes the culture cookie and reloads the page.

#### Parameters

| Name | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `AriaLabel` | `string` |  | Accessible name of the select. Defaults to the built-in text. |
| `Class` | `string` |  | Classes added to the root element, merged last so they win over the theme. |
| `Color` | `KlyColor?` |  | Semantic color of the locale select: a built-in KlyColor or the name of a color you defined. When not set, Color applies, else the default of the component. Values: `primary`, `secondary`, `success`, `info`, `warning`, `error`, `neutral`. |
| `CookieName` | `string` | `".AspNetCore.Culture"` | The cookie to write. The default is the one the ASP.NET Core request localization middleware reads. |
| `CookiePath` | `string` | `"/"` | The path of the cookie. It must cover every page that is localized. The default "/" makes the culture one for the whole origin: a language chosen in an app applies to the other apps of that origin, such as the ones served below a path base. It has to stay "/" for that to work, because a server keeps the last of two cookies of the same name and the cookie of another path could win. |
| `Locales` | `IReadOnlyList<KlyLocale>` |  | The locales to offer, shown by Name (with Flag when set). Defaults to Locales . Each code must be a culture the server supports. |
| `Reload` | `bool?` |  | Reloads the page after the choice is saved. In a browser it is on by default (the server renders the page in the new culture). In a Blazor Hybrid web view it is off by default: the culture of a .NET process is read at start, so set it to true to apply the choice right away (the culture of the process is changed and the web view reloads, losing the state of the page), or leave it off and let the choice apply at the next start. |
| `Size` | `KlySize?` |  | Size of the select, from Xs to Xl . Values: `Xs`, `Sm`, `Md`, `Lg`, `Xl`. |
| `Ui` | `LocaleSelectUi` |  | Per-instance class overrides of the slots of the locale select, see LocaleSelectUi . They are merged after the theme and the Class parameter wins on the root slot. |
| `Value` | `string` |  | The selected locale code. Defaults to the code of the locale in effect (the enclosing KlyApp , or the one matching the current UI culture). In WebAssembly the client has its own culture: pass the value when it can differ from the server's. |
| `Variant` | `KlyFieldVariant` | `KlyFieldVariant.Outline` | Look of the field: Outline , Soft , Subtle , Ghost or None . Values: `Outline`, `Soft`, `Subtle`, `Ghost`, `None`. |

#### Events

| Name | Type | Description |
| :--- | :--- | :--- |
| `OnLocaleChange` | `EventCallback<string>` | Raised with the code of the chosen locale in a Blazor Hybrid web view, after it was saved. A browser has no use for it: the page reloads. |

#### Ui slots

`Ui` takes a `LocaleSelectUi` with one class string per slot, merged after the theme.

| Slot | Styles |
| :--- | :--- |
| `Root` | Classes merged into the root slot of KlyLocaleSelect , after the theme and the app configuration. |

### `KlyLocale`


#### Parameters

| Name | Type | Description |
| :--- | :--- | :--- |
| `Code` | `string` |  |
| `Culture` | `CultureInfo` |  |
| `Dir` | `KlyDirection` | Values: `Ltr`, `Rtl`, `Auto`. |
| `DirAttribute` | `string` |  |
| `Flag` | `string` |  |
| `Messages` | `KlyMessages` |  |
| `Name` | `string` |  |

### `KlyMessages`


#### Parameters

| Name | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `AllDay` | `string` | `"All day"` |  |
| `AuthFormIncompleteCode` | `string` | `"Enter all {0} characters."` |  |
| `AuthFormInvalidEmail` | `string` | `"Enter a valid email address."` |  |
| `AuthFormRequired` | `string` | `"{0} is required."` |  |
| `AuthFormSeparator` | `string` | `"or"` |  |
| `AuthFormShowPassword` | `string` | `"Show password"` |  |
| `AuthFormSubmit` | `string` | `"Continue"` |  |
| `Breadcrumb` | `string` | `"Breadcrumb"` |  |
| `Brightness` | `string` | `"Brightness"` |  |
| `Cancel` | `string` | `"Cancel"` |  |
| `CarouselRoleDescription` | `string` | `"carousel"` |  |
| `CarouselSlideRoleDescription` | `string` | `"slide"` |  |
| `ChartArea` | `string` | `"Area chart"` |  |
| `ChartBar` | `string` | `"Bar chart"` |  |
| `ChartBarHorizontal` | `string` | `"Horizontal bar chart"` |  |
| `ChartDonut` | `string` | `"Donut chart"` |  |
| `ChartHint` | `string` | `"Chart values. Use the arrow keys to move between points."` |  |
| `ChartHintSelect` | `string` | `"Press Enter to select the point."` |  |
| `ChartIndex` | `string` | `"Category"` |  |
| `ChartLegend` | `string` | `"Legend"` |  |
| `ChartLine` | `string` | `"Line chart"` |  |
| `ChartRange` | `string` | `"{0} ({1} to {2})"` |  |
| `ChartReference` | `string` | `"Reference"` |  |
| `ChartReferenceBand` | `string` | `"{0} from {1} to {2}"` |  |
| `ChartReferenceLine` | `string` | `"{0} at {1}"` |  |
| `ChartReferences` | `string` | `"Reference lines: {0}."` |  |
| `ChartScatter` | `string` | `"Scatter chart"` |  |
| `ChartSizeOf` | `string` | `"Size of {0}"` |  |
| `ChartSlice` | `string` | `"{0} {1} ({2})"` |  |
| `ChartSummary` | `string` | `"{0} with {1} data points from {2} to {3}. Series: {4}."` |  |
| `ChartSummaryDonut` | `string` | `"{0}. Slices: {1}."` |  |
| `ChartTable` | `string` | `"Data table"` |  |
| `ChartValue` | `string` | `"Value"` |  |
| `ChatAssistant` | `string` | `"Assistant"` |  |
| `ChatAttachmentFailed` | `string` | `"failed"` |  |
| `ChatAttachmentUploading` | `string` | `"uploading"` |  |
| `ChatConversation` | `string` | `"Conversation"` |  |
| `ChatError` | `string` | `"Something went wrong. Try again."` |  |
| `ChatJumpToLatest` | `string` | `"Jump to latest"` |  |
| `ChatPromptLabel` | `string` | `"Message"` |  |
| `ChatPromptPlaceholder` | `string` | `"Type a message..."` |  |
| `ChatRemoveAttachment` | `string` | `"Remove {0}"` |  |
| `ChatResponding` | `string` | `"Assistant is responding"` |  |
| `ChatRetry` | `string` | `"Retry"` |  |
| `ChatSend` | `string` | `"Send"` |  |
| `ChatStop` | `string` | `"Stop"` |  |
| `ChatSystem` | `string` | `"System"` |  |
| `ChatThinking` | `string` | `"Thinking..."` |  |
| `ChatThought` | `string` | `"Thought"` |  |
| `ChatThoughtFor` | `string` | `"Thought for {0} seconds"` |  |
| `ChatToolFailed` | `string` | `"failed"` |  |
| `ChatToolRunning` | `string` | `"running"` |  |
| `ChatUser` | `string` | `"You"` |  |
| `ChooseDate` | `string` | `"Choose date"` |  |
| `Close` | `string` | `"Close"` |  |
| `CollapseSidebar` | `string` | `"Collapse sidebar"` |  |
| `ColorMode` | `string` | `"Color mode"` |  |
| `ColorModeDark` | `string` | `"Dark"` |  |
| `ColorModeLight` | `string` | `"Light"` |  |
| `ColorModeSystem` | `string` | `"System"` |  |
| `CommandPaletteClose` | `string` | `"Esc to close"` |  |
| `CommandResults` | `string` | `"{0} results available"` |  |
| `Confirm` | `string` | `"Confirm"` |  |
| `ContentNavigation` | `string` | `"Documentation"` |  |
| `ContentNext` | `string` | `"Next"` |  |
| `ContentPrevious` | `string` | `"Previous"` |  |
| `ContentSearch` | `string` | `"Search documentation"` |  |
| `ContentSearchButton` | `string` | `"Search"` |  |
| `ContentSearchError` | `string` | `"The search could not be loaded."` |  |
| `ContentSearchLoading` | `string` | `"Loading the search index..."` |  |
| `ContentSearchPlaceholder` | `string` | `"Search the documentation..."` |  |
| `ContentSearchRetry` | `string` | `"Try again"` |  |
| `ContentSurround` | `string` | `"Previous and next pages"` |  |
| `ContentToc` | `string` | `"On this page"` |  |
| `ContextMenu` | `string` | `"Context menu"` |  |
| `CopyValue` | `string` | `"Copy {0}"` |  |
| `DashboardSearch` | `string` | `"Search"` |  |
| `DashboardSearchButton` | `string` | `"Search"` |  |
| `DashboardSearchPlaceholder` | `string` | `"Type a command or search..."` |  |
| `DayCount` | `Func<int, string>` |  |  |
| `DayPeriod` | `string` | `"AM/PM"` |  |
| `DaysOverdue` | `Func<int, string>` |  |  |
| `Details` | `string` | `"Details"` |  |
| `DropFiles` | `string` | `"Drop files here or click to browse"` |  |
| `Duration` | `Func<int, string>` |  |  |
| `EditorAddressRefused` | `string` | `"This address is not accepted."` |  |
| `EditorBlockquote` | `string` | `"Quote"` |  |
| `EditorBold` | `string` | `"Bold"` |  |
| `EditorBulletList` | `string` | `"Bulleted list"` |  |
| `EditorClearFormatting` | `string` | `"Clear formatting"` |  |
| `EditorCode` | `string` | `"Code"` |  |
| `EditorCodeBlock` | `string` | `"Code block"` |  |
| `EditorDescriptionBlockquote` | `string` | `"Quote a passage"` |  |
| `EditorDescriptionBulletList` | `string` | `"A simple list of points"` |  |
| `EditorDescriptionCodeBlock` | `string` | `"Monospaced code"` |  |
| `EditorDescriptionHeading1` | `string` | `"Big section heading"` |  |
| `EditorDescriptionHeading2` | `string` | `"Medium section heading"` |  |
| `EditorDescriptionHeading3` | `string` | `"Small section heading"` |  |
| `EditorDescriptionHorizontalRule` | `string` | `"A horizontal line"` |  |
| `EditorDescriptionOrderedList` | `string` | `"A list with numbers"` |  |
| `EditorDescriptionParagraph` | `string` | `"Plain paragraph"` |  |
| `EditorDragHandle` | `string` | `"Drag to move block"` |  |
| `EditorEmojiMenu` | `string` | `"Emoji"` |  |
| `EditorHeading` | `string` | `"Heading {0}"` |  |
| `EditorHorizontalRule` | `string` | `"Divider"` |  |
| `EditorImage` | `string` | `"Image"` |  |
| `EditorImageUrl` | `string` | `"Image address"` |  |
| `EditorItalic` | `string` | `"Italic"` |  |
| `EditorLabel` | `string` | `"Rich text editor"` |  |
| `EditorLink` | `string` | `"Link"` |  |
| `EditorLinkApply` | `string` | `"Apply"` |  |
| `EditorLinkRemove` | `string` | `"Remove link"` |  |
| `EditorLinkUrl` | `string` | `"Link address"` |  |
| `EditorMentionMenu` | `string` | `"Mentions"` |  |
| `EditorMoveDown` | `string` | `"Move block down"` |  |
| `EditorMoveUp` | `string` | `"Move block up"` |  |
| `EditorNoResults` | `string` | `"No results"` |  |
| `EditorOrderedList` | `string` | `"Numbered list"` |  |
| `EditorParagraph` | `string` | `"Paragraph"` |  |
| `EditorRedo` | `string` | `"Redo"` |  |
| `EditorSchemesOnly` | `string` | `"Only {0} addresses are accepted."` |  |
| `EditorStrike` | `string` | `"Strikethrough"` |  |
| `EditorSuggestionMenu` | `string` | `"Commands"` |  |
| `EditorSuggestionText` | `string` | `"Text"` |  |
| `EditorTaskItem` | `string` | `"Task: {0}"` |  |
| `EditorTaskList` | `string` | `"Task list"` |  |
| `EditorToolbar` | `string` | `"Formatting"` |  |
| `EditorUnderline` | `string` | `"Underline"` |  |
| `EditorUndo` | `string` | `"Undo"` |  |
| `ErrorBackHome` | `string` | `"Back to home"` |  |
| `ErrorForbidden` | `string` | `"Access denied"` |  |
| `ErrorForbiddenMessage` | `string` | `"You do not have permission to view this page."` |  |
| `ErrorNotFound` | `string` | `"Page not found"` |  |
| `ErrorNotFoundMessage` | `string` | `"The page you are looking for does not exist or has moved."` |  |
| `ErrorServer` | `string` | `"Something went wrong"` |  |
| `ErrorServerMessage` | `string` | `"An unexpected error occurred. Please try again later."` |  |
| `ErrorUnauthorized` | `string` | `"Sign in required"` |  |
| `ErrorUnauthorizedMessage` | `string` | `"You need to sign in to view this page."` |  |
| `FileNotAccepted` | `string` | `"{0} is not an accepted file type."` |  |
| `FileSizeBytes` | `string` | `"{0} B"` |  |
| `FileSizeGigabytes` | `string` | `"{0} GB"` |  |
| `FileSizeKilobytes` | `string` | `"{0} KB"` |  |
| `FileSizeMegabytes` | `string` | `"{0} MB"` |  |
| `FileTooLarge` | `string` | `"{0} is larger than {1}."` |  |
| `FirstPage` | `string` | `"First page"` |  |
| `FooterLinks` | `string` | `"Footer"` |  |
| `FormSummaryTitle` | `string` | `"Please fix the following errors"` |  |
| `GoToSlide` | `string` | `"Go to slide {0}"` |  |
| `HeaderMenu` | `string` | `"Menu"` |  |
| `HeaderNavigation` | `string` | `"Main menu"` |  |
| `HexColor` | `string` | `"Hex color"` |  |
| `HideDetails` | `string` | `"Hide details"` |  |
| `Hours` | `string` | `"Hours"` |  |
| `Hue` | `string` | `"Hue"` |  |
| `ImageAlt` | `string` | `"Image {0}"` |  |
| `InDays` | `Func<int, string>` |  |  |
| `InputMenuNoResults` | `string` | `"No results"` |  |
| `InputMenuSuggestions` | `string` | `"Suggestions"` |  |
| `InputNumberDecrement` | `string` | `"Decrease"` |  |
| `InputNumberIncrement` | `string` | `"Increase"` |  |
| `InputRatingValue` | `string` | `"{0} out of {1}"` |  |
| `InputTagsRemove` | `string` | `"Remove {0}"` |  |
| `LastPage` | `string` | `"Last page"` |  |
| `LoadMore` | `string` | `"Load more"` |  |
| `Loading` | `string` | `"Loading"` |  |
| `LoadingMore` | `string` | `"Loading more..."` |  |
| `LocaleSelectLabel` | `string` | `"Language"` |  |
| `MaximumSize` | `string` | `"Maximum size {0}"` |  |
| `Meter` | `string` | `"Meter"` |  |
| `Minutes` | `string` | `"Minutes"` |  |
| `ModifierKey` | `string` | `"Ctrl"` |  |
| `MoreAvatars` | `string` | `"{0} more"` |  |
| `NextMonth` | `string` | `"Next month"` |  |
| `NextPage` | `string` | `"Next page"` |  |
| `NextSlide` | `string` | `"Next slide"` |  |
| `NoCommandResults` | `string` | `"No results found"` |  |
| `NoData` | `string` | `"No data"` |  |
| `NoMoreItems` | `string` | `"No more items"` |  |
| `Notifications` | `string` | `"Notifications"` |  |
| `OpenHeaderMenu` | `string` | `"Open menu"` |  |
| `OpenSidebar` | `string` | `"Open sidebar"` |  |
| `OpensInNewTab` | `string` | `"(opens in a new tab)"` |  |
| `Page` | `string` | `"Page"` |  |
| `PageAnchors` | `string` | `"On this page"` |  |
| `PageLinks` | `string` | `"Links"` |  |
| `Pagination` | `string` | `"Pagination"` |  |
| `PauseSlides` | `string` | `"Pause automatic slide show"` |  |
| `PinInputCharacter` | `string` | `"Character {0} of {1}"` |  |
| `PlaySlides` | `string` | `"Start automatic slide show"` |  |
| `PreviousMonth` | `string` | `"Previous month"` |  |
| `PreviousPage` | `string` | `"Previous page"` |  |
| `PreviousSlide` | `string` | `"Previous slide"` |  |
| `PricingDiscountedPrice` | `string` | `"Now"` |  |
| `PricingFeatures` | `string` | `"Features"` |  |
| `PricingIncluded` | `string` | `"Included"` |  |
| `PricingNotIncluded` | `string` | `"Not included"` |  |
| `PricingOriginalPrice` | `string` | `"Original price"` |  |
| `Progress` | `string` | `"Progress"` |  |
| `ReadMore` | `string` | `"Read more"` |  |
| `RemoteOptionsError` | `string` | `"The options could not be loaded."` |  |
| `RemoteOptionsLoading` | `string` | `"Loading..."` |  |
| `RemoteOptionsMinLength` | `string` | `"Type at least {0} characters to search."` |  |
| `RemoteOptionsRetry` | `string` | `"Retry"` |  |
| `RemoveFile` | `string` | `"Remove {0}"` |  |
| `ResizePanels` | `string` | `"Resize panels"` |  |
| `ResizeSidebar` | `string` | `"Resize sidebar"` |  |
| `Saturation` | `string` | `"Saturation"` |  |
| `SearchCommands` | `string` | `"Search commands"` |  |
| `SelectMenuCreate` | `string` | `"Create "{0}""` |  |
| `SelectMenuNoResults` | `string` | `"No results"` |  |
| `SelectMenuSearch` | `string` | `"Search"` |  |
| `ShowDetails` | `string` | `"Show details"` |  |
| `ShowLess` | `string` | `"Show less"` |  |
| `ShowMore` | `Func<int, string>` |  |  |
| `SidebarLabel` | `string` | `"Sidebar"` |  |
| `SkipToContent` | `string` | `"Skip to content"` |  |
| `SlideControls` | `string` | `"Choose a slide"` |  |
| `SlideOf` | `string` | `"{0} of {1}"` |  |
| `SliderMaximum` | `string` | `"Maximum"` |  |
| `SliderMinimum` | `string` | `"Minimum"` |  |
| `SortAscending` | `string` | `"Sort ascending"` |  |
| `SortDescending` | `string` | `"Sort descending"` |  |
| `StepCompleted` | `string` | `"completed"` |  |
| `TimeAm` | `string` | `"AM"` |  |
| `TimePm` | `string` | `"PM"` |  |
| `Today` | `string` | `"Today"` |  |
| `ToggleColorMode` | `string` | `"Toggle dark mode"` |  |
| `Tomorrow` | `string` | `"Tomorrow"` |  |
| `TooManyFiles` | `string` | `"At most {0} files are allowed."` |  |
| `Unscheduled` | `string` | `"Unscheduled"` |  |
