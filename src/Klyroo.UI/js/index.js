// Blazor JS initializer of Klyroo.UI: loaded automatically by blazor.web.js (Blazor Web App), by
// blazor.webassembly.js / blazor.server.js (standalone hosting) and by blazor.webview.js (Blazor Hybrid, .NET MAUI).
// Each host runs a different pair of exports: afterWebStarted in a Web App, beforeStart and afterStarted everywhere
// else (a Web App ignores the classic pair when the web one exists, so nothing runs twice).
import './popover.js';
import './modal.js';
import './tooltip.js';
import './tabs.js';
import './accordion.js';
import './select.js';
import './collapsible.js';
import './tree.js';
import './splitter.js';
import './scroll-area.js';
import './context-menu.js';
import './command-palette.js';
import './color-mode-controls.js';
import './hotkey.js';
import './banner.js';
import './date-field.js';
import './input-time.js';
import './file-upload.js';
import './carousel.js';
import './form2.js';
import './layout.js';
import './skip-link.js';
import './infinite-scroll.js';
import './dashboard.js';
import './marketing.js';
import './chat.js';
import './editor.js';
import './content.js';
import './platform-keys.js';
import './switch-hit.js';
import { refreshInputCommits } from './input-commit.js';
import { syncIndeterminate } from './indeterminate.js';
import { checkStylesheet } from './stylesheet-check.js';
import { markHost, isHybrid } from './host.js';
import { toast } from './toaster.js';
import { serverCulture, getStoredCulture, setStoredCulture } from './culture.js';
import { applyColorMode, getColorMode, setColorMode } from './color-mode.js';
import { loadSpatial, loadedSpatial, loadCalendar, loadColorPicker, loadAgent, scanLazyElements } from './lazy-chunks.js';

// Before any element connects: storage choices (cookies or localStorage) depend on it.
markHost();

// Lazy <kly-spatial> shell: klyroo-spatial.js is fetched only when TV/D-pad mode is actually enabled.
class KlySpatialShellElement extends HTMLElement {
  connectedCallback() {
    loadSpatial().then((m) => m.connectOwner());
  }

  disconnectedCallback() {
    const mod = loadedSpatial();
    if (mod) mod.disconnectOwner();
    else loadSpatial().then((m) => m.disconnectOwner());
  }
}

if (!customElements.get('kly-spatial')) customElements.define('kly-spatial', KlySpatialShellElement);

if (document.documentElement.hasAttribute('data-kly-tv')) {
  loadSpatial();
}

function setSpatialNavigation(on) {
  const mod = loadedSpatial();
  if (mod) {
    mod.setSpatialNavigation(on);
  } else if (on) {
    loadSpatial().then((m) => m.setSpatialNavigation(true));
  } else {
    document.documentElement.removeAttribute('data-kly-tv');
  }
}

function tvKey(key) {
  return loadedSpatial()?.tvKey(key) ?? false;
}

function tvBack() {
  return loadedSpatial()?.tvBack() ?? false;
}

function tvTextEditing() {
  return loadedSpatial()?.tvTextEditing() ?? false;
}

globalThis.Klyroo = Object.assign(globalThis.Klyroo ?? {}, {
  setColorMode,
  getColorMode,
  toast,
  serverCulture,
  getStoredCulture,
  setStoredCulture,
  setSpatialNavigation,
  tvKey,
  tvBack,
  tvTextEditing,
  loadSpatial,
  loadCalendar,
  loadColorPicker,
  loadAgent,
});

// Avatar images that fail to load are hidden so the initials underneath show. "error" does not bubble: capture it.
// Images that failed before this script loaded are caught by the scan.
function hideBrokenAvatars() {
  for (const img of document.querySelectorAll('img[data-kly-avatar-image]')) {
    if (img.complete && img.naturalWidth === 0) img.hidden = true;
  }
}
document.addEventListener(
  'load',
  (event) => {
    if (event.target instanceof HTMLImageElement && event.target.hasAttribute('data-kly-avatar-image')) event.target.hidden = false;
  },
  true,
);
document.addEventListener(
  'error',
  (event) => {
    if (event.target instanceof HTMLImageElement && event.target.hasAttribute('data-kly-avatar-image')) event.target.hidden = true;
  },
  true,
);
hideBrokenAvatars();
scanLazyElements(document);
// Blazor sets src before inserting the image; a cached failure can fire "error" while the image is still detached,
// out of reach of the document listener. Also detects dynamically inserted lazy custom elements (<kly-calendar>, <kly-color-picker>).
new MutationObserver((mutations) => {
  for (const mutation of mutations) {
    for (const node of mutation.addedNodes) {
      if (node.nodeType !== Node.ELEMENT_NODE) continue;
      scanLazyElements(node);
      const images = node.matches('img[data-kly-avatar-image]') ? [node] : node.querySelectorAll('img[data-kly-avatar-image]');
      for (const img of images) if (img.complete && img.naturalWidth === 0) img.hidden = true;
    }
  }
}).observe(document.documentElement, { childList: true, subtree: true });

let eventsRegistered = false;

function registerEvents(blazor) {
  if (eventsRegistered) return;
  eventsRegistered = true;
  blazor.registerCustomEventType('klytoggle', {
    browserEventName: 'kly-toggle',
    createEventArgs: (event) => ({ open: event.detail.open, sequence: event.detail.sequence }),
  });
  blazor.registerCustomEventType('klychange', {
    browserEventName: 'kly-change',
    createEventArgs: (event) => ({ value: event.detail.value, sequence: event.detail.sequence }),
  });
  blazor.registerCustomEventType('klylimit', {
    browserEventName: 'kly-limit',
    createEventArgs: (event) => ({ exceeded: event.detail.exceeded, length: event.detail.length, max: event.detail.max }),
  });
  blazor.registerCustomEventType('klysearch', {
    browserEventName: 'kly-search',
    createEventArgs: (event) => ({ value: event.detail.value, sequence: event.detail.sequence }),
  });
}

/** What an enhanced navigation merge resets: every Klyroo element re-applies it. No list to keep in sync with the components. */
function refreshElements() {
  for (const el of document.querySelectorAll('*')) {
    if (el.localName.startsWith('kly-') && typeof el.refresh === 'function') el.refresh();
  }
}

// Blazor Web App.
export function afterWebStarted(blazor) {
  registerEvents(blazor);
  checkStylesheet();
  blazor.addEventListener('enhancedload', () => {
    applyColorMode();
    hideBrokenAvatars();
    scanLazyElements(document);
    syncIndeterminate();
    // Enhanced navigation merges server HTML over attributes the elements set: let them re-apply.
    refreshElements();
    refreshInputCommits();
  });
}

// Before Blazor starts, in a standalone WebAssembly or Server app and in a Blazor Hybrid web view. The head of a hybrid
// page is static and its scripts run before Blazor: apply the color mode here so a dark app never opens light.
export function beforeStart() {
  markHost();
  applyColorMode();
  // The custom events must be known before the first render attaches a handler to them; the Blazor object already
  // exists here (afterStarted still registers them when it does not).
  if (typeof globalThis.Blazor?.registerCustomEventType === 'function') registerEvents(globalThis.Blazor);
}

// Standalone WebAssembly or Server hosting, and Blazor Hybrid.
export function afterStarted(blazor) {
  registerEvents(blazor);
  checkStylesheet();
  markHost();
  if (isHybrid()) {
    // A web view never merges server HTML over the page (there is no enhanced navigation), but the first render may
    // have connected elements before the host was known: let them re-apply, and settle the color mode.
    applyColorMode();
    hideBrokenAvatars();
    scanLazyElements(document);
    syncIndeterminate();
    refreshElements();
  }
}
