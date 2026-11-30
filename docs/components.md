# Components

149 components in 11 families, each shown live above its code, with its parameters, events and slots. The same examples run in full, with their state, on [klyroo.xyz](https://klyroo.xyz/components); the [API reference](api-reference.md) lists every public type.

## Elements

- [Button](components/button.md)\
  A button, or a link styled as one, in every color and variant.
- [Badge](components/badge.md)\
  A short label for a status, a count or a category.
- [Avatar](components/avatar.md)\
  An image of a person, falling back to initials when there is none or it fails to load.
- [Card](components/card.md)\
  A surface grouping a header, a body and a footer.
- [Alert](components/alert.md)\
  A callout that draws attention to a message.
- [Kbd](components/kbd.md)\
  A keyboard key or shortcut, in four variants and five sizes.
- [Separator](components/separator.md)\
  A line between sections, optionally with a label or an icon, horizontal or vertical.
- [Skeleton](components/skeleton.md)\
  A pulsing placeholder for content that is loading. Mark the loading region with aria-busy.
- [InfiniteScroll](components/infinite-scroll.md)\
  A sentinel that asks for the next items when it comes into view, with a button and a link for keyboards, screen readers and pages without .NET.
- [Chip](components/chip.md)\
  A small dot or count placed on a corner of another element.
- [Link](components/link.md)\
  An anchor that knows whether it points at the current page and says so with aria-current.
- [Icon](components/icon.md)\
  Any Iconify icon by name (i-ph-house, mdi:home, a bare Lucide name), bundled into the app at build time, with the Lucide icons that components use built in.
- [Container](components/container.md)\
  A centered wrapper with a maximum width and responsive padding.
- [Progress](components/progress.md)\
  A determinate or indeterminate progress bar, with optional step labels.
- [Banner](components/banner.md)\
  An announcement bar. Its close button remembers the dismissal per Id in the browser, static pages included.
- [Empty](components/empty.md)\
  An empty state with an icon, a title, a description and actions.
- [User](components/user.md)\
  An avatar with a name and a description, optionally a link.
- [AvatarGroup](components/avatar-group.md)\
  A stack of avatars with a +N avatar for the overflow.
- [Image](components/image.md)\
  An img with the width, height, srcset, sizes and loading a provider fills in.
- [FieldGroup](components/field-group.md)\
  Attaches buttons and fields to each other: the children lose the inner radii, with CSS only.

## Form

- [Input](components/input.md)\
  A single-line text field.
- [Textarea](components/textarea.md)\
  A multi-line text field that can grow with its content.
- [Checkbox](components/checkbox.md)\
  A native checkbox with a label and a description.
- [Switch](components/switch.md)\
  An on/off toggle built on a native checkbox, correct even without interactivity.
- [RadioGroup](components/radio-group.md)\
  A set of native radio buttons in a fieldset.
- [Select](components/select.md)\
  A select-only combobox with keyboard navigation and typeahead; it posts through a hidden input.
- [FormField](components/form-field.md)\
  Label, description, hint and validation message wired to the control inside.
- [Calendar](components/calendar.md)\
  A month grid following the WAI-ARIA date picker pattern: arrow keys, Page Up/Down, Home and End, in single, multiple or range mode.
- [InputDate](components/input-date.md)\
  A date field typed in segments with a calendar popover. The value is always posted as yyyy-MM-dd.
- [InputTime](components/input-time.md)\
  A time field made of spinbutton segments, with a 12 or 24 hour clock taken from the culture. Posts HH:mm.
- [ColorPicker](components/color-picker.md)\
  A saturation and brightness area, a hue slider and a hex field. The value is a #rrggbb string.
- [FileUpload](components/file-upload.md)\
  A drop zone around a native file input, with a file list, remove buttons and size, count and type limits.
- [SelectMenu](components/select-menu.md)\
  A select with a filter field inside its list, for one or several values. Each value posts through a hidden input.
- [InputMenu](components/input-menu.md)\
  A text field with a list of suggestions: free text, or restricted to the suggestions.
- [InputNumber](components/input-number.md)\
  A numeric field with increment and decrement buttons, formatted for a culture.
- [InputTags](components/input-tags.md)\
  A field that turns typed values into removable tags; each tag posts as its own entry.
- [PinInput](components/pin-input.md)\
  One box per character, with auto-advance and paste support.
- [Slider](components/slider.md)\
  A native range input for one value, or two thumbs for a range.
- [CheckboxGroup](components/checkbox-group.md)\
  A fieldset of native checkboxes bound to a list of values.
- [Toggle](components/toggle.md)\
  A button that stays pressed. Works in the browser without being bound.
- [ToggleGroup](components/toggle-group.md)\
  Toggle buttons where one or several can be pressed, with arrow key navigation.
- [Listbox](components/listbox.md)\
  An always visible list of options for one or several values, with typeahead.
- [InputRating](components/input-rating.md)\
  A star rating built on radio buttons, with an optional half step and a read-only display.
- [Form](components/form.md)\
  A thin wrapper over EditForm: validation summary and a busy state while submitting.

## Overlay

- [Modal](components/modal.md)\
  A native modal dialog: the page becomes inert and focus stays inside.
- [Popover](components/popover.md)\
  A non-modal panel anchored to a button.
- [Tooltip](components/tooltip.md)\
  A short hint shown on hover and keyboard focus.
- [DropdownMenu](components/dropdown-menu.md)\
  A menu of actions and links, navigable with the keyboard.
- [Toast](components/toast.md)\
  Brief notifications, raised from .NET through IToastService.
- [Drawer](components/drawer.md)\
  A sheet docked to the bottom, top, left or right edge, on the native modal dialog.
- [Slideover](components/slideover.md)\
  A full-height panel that slides in from any edge, for details and forms.
- [ContextMenu](components/context-menu.md)\
  A menu opened at the pointer by right click, long press, Shift+F10 or the ContextMenu key.
- [CommandPalette](components/command-palette.md)\
  A searchable list of commands, filtered in the browser as you type.
- [ColorModeButton](components/color-mode-button.md)\
  A button that switches between light and dark.
- [ColorModeSwitch](components/color-mode-switch.md)\
  A switch that is on in dark mode.
- [ColorModeSelect](components/color-mode-select.md)\
  A select of System, Light and Dark.
- [ColorModeAvatar](components/color-mode-avatar.md)\
  An avatar with one image per color mode.
- [ColorModeImage](components/color-mode-image.md)\
  An image with one source per color mode.

## Navigation

- [Tabs](components/tabs.md)\
  WAI-ARIA tabs with automatic activation.
- [Accordion](components/accordion.md)\
  Stacked headings that reveal their section.
- [Breadcrumb](components/breadcrumb.md)\
  The path to the current page, as a nav landmark with an ordered list.
- [Pagination](components/pagination.md)\
  Page links or buttons with ellipses, siblings and first/last controls.
- [Stepper](components/stepper.md)\
  Steps of a process with a current and completed state.
- [Timeline](components/timeline.md)\
  A chronological list of events.
- [NavigationMenu](components/navigation-menu.md)\
  Links with an active state taken from the address; sub-items open in a panel or a collapsible group.
- [Collapsible](components/collapsible.md)\
  A button that shows or hides a region, handled in the browser.
- [Tree](components/tree.md)\
  A WAI-ARIA tree view with arrow-key navigation and optional selection.
- [Marquee](components/marquee.md)\
  Content that scrolls endlessly; pure CSS, paused on hover and by reduced-motion preferences.
- [ScrollArea](components/scroll-area.md)\
  A styled scroll container that stays reachable with the keyboard.
- [Splitter](components/splitter.md)\
  Resizable panels, with the mouse or the arrow keys.
- [ContentNavigation](components/content-navigation.md)\
  The navigation of a documentation site: a tree of pages with collapsible groups, icons and badges.
- [ContentSearch](components/content-search.md)\
  A documentation search: a command palette in a modal over a list of pages and their headings, opened by a shortcut.
- [ContentSearchButton](components/content-search-button.md)\
  A button that opens the search and shows its shortcut.
- [ContentSurround](components/content-surround.md)\
  Links to the previous and the next page, with their titles and descriptions.
- [ContentToc](components/content-toc.md)\
  A table of contents that follows the heading being read, and collapses behind its title on small screens.

## Data

- [Table](components/table.md)\
  A data table with sortable columns.
- [Carousel](components/carousel.md)\
  Slides in a scroll-snap viewport with previous and next buttons, a slide picker and optional autoplay that can be paused.
- [Chart](components/chart.md)\
  A line, area, bar or donut chart drawn as SVG by the server, with a tooltip, a legend and a data table.

## Blocks

- [Heading](components/heading.md)\
  A section heading with a count.
- [Text](components/text.md)\
  Paragraphs, a quote, clamped text.
- [Stat](components/stat.md)\
  A number with a delta and a sparkline.
- [StatGroup](components/stat-group.md)\
  Small metrics side by side.
- [Facts](components/facts.md)\
  Label and value rows.
- [Breakdown](components/breakdown.md)\
  Amounts with subtotals and a total.
- [Diff](components/diff.md)\
  Before and after values.
- [RecordList](components/record-list.md)\
  Entity rows with a trailing value.
- [List](components/list.md)\
  Plain, stepped or checked items.
- [DateTile](components/date-tile.md)\
  A calendar tile.
- [Meter](components/meter.md)\
  A gauge: bar, ring or scale.
- [ImageGallery](components/image-gallery.md)\
  A grid of images.

## Layout

- [App](components/app.md)\
  The root wrapper of an app: renders the toaster, resolves the locale and sets language and direction, and cascades global class overrides.
- [Header](components/header.md)\
  A site header with a title, links, actions and a mobile menu that opens in a slideover.
- [Footer](components/footer.md)\
  A site footer with top and bottom areas and left, center and right slots.
- [FooterColumns](components/footer-columns.md)\
  Columns of links under headings, for the top of a footer.
- [Main](components/main.md)\
  The main landmark, tall enough to keep the footer at the bottom of the screen.
- [SkipLink](components/skip-link.md)\
  The first link of a page: hidden until it has the focus, it moves the focus to the main content.
- [Sidebar](components/sidebar.md)\
  An app sidebar that collapses to icons, can be resized, and becomes an off-canvas panel on small screens.
- [Error](components/error.md)\
  The content of an error page: status code, message and a way back.
- [LocaleSelect](components/locale-select.md)\
  A select of locales that writes the ASP.NET Core culture cookie and reloads the page.
- [Theme](components/theme.md)\
  Cascades Ui overrides to every component of a type below it, without touching each instance.
- [ThemeStyle](components/theme-style.md)\
  Delivers the palettes configured in AddKlyrooUi to the page: the color variables and the rule of every extra semantic color.

## Page

- [Page](components/page.md)\
  A grid of up to three columns: optional left and right asides around the main content.
- [PageHeader](components/page-header.md)\
  The top of a page: a headline, a title, a description and links.
- [PageHero](components/page-hero.md)\
  A landing hero with a headline, a title, a description, links and an optional media slot.
- [PageSection](components/page-section.md)\
  A marketing section with a headline, a title, a description, features, links and media.
- [PageFeature](components/page-feature.md)\
  An icon, a title and a description, optionally one link over the whole feature.
- [PageGrid](components/page-grid.md)\
  A responsive grid of two to four columns.
- [PageColumns](components/page-columns.md)\
  Masonry-style CSS columns: items of different heights pack without gaps.
- [PageCard](components/page-card.md)\
  A card with an icon, a title and a description, in four variants, optionally one link over the whole card.
- [PageCta](components/page-cta.md)\
  A call to action band with a title, a description and links, in four variants.
- [PageLinks](components/page-links.md)\
  A titled list of links that marks the current page with aria-current.
- [PageList](components/page-list.md)\
  A vertical list with optional dividers, for stacks of users, posts or cards.
- [PageLogos](components/page-logos.md)\
  A strip of logos, optionally scrolling as a marquee.
- [PageAnchors](components/page-anchors.md)\
  A list of in-page anchors, typically the table of contents in a right column.
- [PageAside](components/page-aside.md)\
  A sticky aside for page navigation, shown from the lg breakpoint.
- [PageBody](components/page-body.md)\
  A wrapper that styles plain HTML content: headings, paragraphs, lists, code and quotes.
- [AuthForm](components/auth-form.md)\
  A sign-in or sign-up form built from a description of its fields, with OAuth provider buttons, validation and a loading state. It posts in static rendering too.
- [PricingPlan](components/pricing-plan.md)\
  A card for one plan: title, badge, price with an optional discount, feature list and a call to action.
- [PricingPlans](components/pricing-plans.md)\
  A responsive group of plans, side by side or stacked.
- [PricingTable](components/pricing-table.md)\
  A feature comparison across tiers: sticky header, check and minus icons with hidden text, tiers stacked on small screens.
- [BlogPost](components/blog-post.md)\
  A post card with a cover image, a culture formatted date, a badge and authors. The title is the only link and covers the card.
- [BlogPosts](components/blog-posts.md)\
  A responsive grid or a stacked list of blog posts.
- [ChangelogVersion](components/changelog-version.md)\
  One release: version, date, badge, rich description and authors, with a timeline indicator.
- [ChangelogVersions](components/changelog-versions.md)\
  The timeline that joins changelog versions with a line.

## Dashboard

- [DashboardGroup](components/dashboard-group.md)\
  The root of a dashboard: a sidebar and resizable panels in a row, with their sizes and collapsed state remembered under a storage key.
- [DashboardSidebar](components/dashboard-sidebar.md)\
  A resizable sidebar that collapses to icons and becomes an off-canvas panel below the lg breakpoint. It builds on Sidebar.
- [DashboardSidebarCollapse](components/dashboard-sidebar-collapse.md)\
  A button that collapses the sidebar to icons from the lg breakpoint up.
- [DashboardSidebarToggle](components/dashboard-sidebar-toggle.md)\
  A button that opens the sidebar as an off-canvas panel below the lg breakpoint.
- [DashboardPanel](components/dashboard-panel.md)\
  A column with a header, a scrollable body and a footer, optionally resizable between limits.
- [DashboardResizeHandle](components/dashboard-resize-handle.md)\
  A separator that resizes the panel before it with the mouse or the keyboard.
- [DashboardNavbar](components/dashboard-navbar.md)\
  The top bar of a panel: sidebar toggle, title, and left, center and right areas.
- [DashboardToolbar](components/dashboard-toolbar.md)\
  A secondary bar under a navbar, for filters and bulk actions.
- [DashboardSearch](components/dashboard-search.md)\
  A command palette in a modal, opened by a shortcut (Ctrl or Cmd plus K by default).
- [DashboardSearchButton](components/dashboard-search-button.md)\
  A button that opens the search and shows its shortcut.

## Chat

- [ChatMessage](components/chat-message.md)\
  One message of a conversation, with an avatar, a surface, a header, attachments and actions. It renders the markup or text you give it: markdown is the app's job (render it with Markdig and pass the HTML as content).
- [ChatMessages](components/chat-messages.md)\
  The log of a conversation. It follows new messages while you are at the bottom, stops when you scroll up and offers a button to jump back, shows a typing indicator while an answer is pending, and announces a finished answer once instead of token by token.
- [ChatPrompt](components/chat-prompt.md)\
  A message form with a textarea that grows with its text. Enter sends, Shift+Enter adds a line, an IME composition never sends. It works in static server rendering as a form post.
- [ChatPromptSubmit](components/chat-prompt-submit.md)\
  The prompt's button: send, stop while the answer is on its way, retry after an error.
- [ChatPalette](components/chat-palette.md)\
  A full chat panel: messages that take the room that is left, and a prompt pinned under them. Put it in a modal, a slideover or any box with a height.
- [ChatAttachment](components/chat-attachment.md)\
  A file as a chip: an icon or an image preview, its name and size, and a remove button.
- [ChatReasoning](components/chat-reasoning.md)\
  The model's thinking as a collapsible block. It opens while streaming, closes shortly after, and tells how long it took.
- [ChatShimmer](components/chat-shimmer.md)\
  Text with a sweeping highlight, for loading states. With reduced motion it is static, muted text.
- [ChatTool](components/chat-tool.md)\
  A tool call of the assistant: its name, whether it runs or failed, and optionally its input and output in a collapsible part.

## Editor

- [Editor](components/editor.md)\
  A rich text editor built on TipTap. The value is an HTML string; it loads from a separate file only on pages that have an editor, and static pages show the HTML read-only until it is ready.
- [EditorToolbar](components/editor-toolbar.md)\
  Formatting buttons for the editor, fixed above the text or floating over a selection, with pressed states that follow the cursor.
- [EditorDragHandle](components/editor-drag-handle.md)\
  A handle beside the block under the pointer that drags it to a new place. Alt and the arrow keys move a block from the keyboard.
- [EditorSuggestionMenu](components/editor-suggestion-menu.md)\
  A slash menu that inserts blocks and formats. Items come from .NET; filtering and keys run in the browser.
- [EditorMentionMenu](components/editor-mention-menu.md)\
  An @ menu that inserts a mention from a list of items.
- [EditorEmojiMenu](components/editor-emoji-menu.md)\
  A colon menu that inserts an emoji.
