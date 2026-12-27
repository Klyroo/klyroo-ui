import { autoUpdate, computePosition, flip, offset, shift, size } from '@floating-ui/dom';

export const FOCUSABLE =
  'button:not([disabled]), [href], input:not([disabled]):not([type="hidden"]), select:not([disabled]), textarea:not([disabled]), [tabindex]:not([tabindex="-1"])';

let counter = 0;

/** Gives an element an id if it has none, and returns it. */
export function ensureId(element, prefix) {
  if (!element.id) element.id = `kly-${prefix}-${++counter}`;
  return element.id;
}

/**
 * Keeps a floating element next to its anchor while it is shown. Returns the cleanup function.
 * matchWidth makes the floating element at least as wide as the anchor (select lists).
 */
export function float(anchor, floating, { placement = 'bottom', distance = 8, matchWidth = false } = {}) {
  const middleware = [offset(distance), flip({ padding: 8 }), shift({ padding: 8 })];
  if (matchWidth) {
    middleware.push(size({ apply: ({ rects }) => { floating.style.minWidth = `${rects.reference.width}px`; } }));
  }
  return autoUpdate(anchor, floating, async () => {
    const result = await computePosition(anchor, floating, { strategy: 'fixed', placement, middleware });
    floating.style.left = `${result.x}px`;
    floating.style.top = `${result.y}px`;
    floating.dataset.side = result.placement.split('-')[0];
  });
}

/**
 * Change reporting shared by every element bound from .NET. Each report carries an increasing sequence; a bound
 * component renders back the last one it has seen in data-kly-seq, so a render computed before .NET received the
 * latest report can be recognized and ignored instead of undoing what the user just did.
 */
export class Reporter {
  #host;
  #sequence = 0;
  #taken = new Map();
  #missed = false;

  constructor(host) {
    this.#host = host;
  }

  /** Dispatches the event on the host, or on `target` when the .NET listener sits on another element (a childless sink). */
  report(type, detail, target = this.#host) {
    target.dispatchEvent(new CustomEvent(type, { bubbles: true, detail: { ...detail, sequence: ++this.#sequence } }));
  }

  /**
   * Marks a change the element has made that its report will follow later (a native popover closes at once and tells the page a task afterwards):
   * a render made before it, that arrives in between, is older than the change and is ignored like one older than a report.
   */
  reserve() {
    this.#sequence++;
  }

  /** True when the attribute change being processed comes from a render older than the last report. */
  isStale() {
    const seen = this.#host.getAttribute('data-kly-seq');
    return seen !== null && Number(seen) < this.#sequence;
  }

  /** True when a .NET component renders this element and listens to it (it renders data-kly-seq). */
  get bound() {
    return this.#host.hasAttribute('data-kly-seq');
  }

  /**
   * The rendered value of an attribute, when the element should show it: it differs from the one taken last time (or
   * the caller forces it, because a bound render arrived) and the render is not older than the last report.
   * Otherwise undefined. An element that owns its state reads the rendered value this way, never because some other
   * attribute or a child changed: a value the user chose would be undone by a render that did not touch it.
   */
  take(name, force = false) {
    if (this.isStale()) return undefined;
    const value = this.#host.getAttribute(name);
    if (!force && this.#taken.has(name) && this.#taken.get(name) === value) return undefined;
    this.#taken.set(name, value);
    return value;
  }

  /**
   * Called by attributeChangedCallback for the attribute that holds the state (open, value, sizes): a render older than
   * the last report that changes it is ignored now, and remembered for adopt().
   */
  noteRender(oldValue, newValue) {
    if (oldValue !== newValue && this.isStale()) this.#missed = true;
  }

  /**
   * After an enhanced navigation or form post the server has rendered the page again. A static page has no .NET
   * runtime to receive reports, so the sequence the server rendered (always the initial one) becomes the baseline:
   * without this, every later server render would look older than the element's own reports and be ignored.
   * Returns true when the render just merged changed the state while it looked older than a report (see noteRender):
   * the page the navigation brought renders another state, which the refresh() of the element then shows. A render
   * that left the state as it was (the same page again) keeps what the user did.
   */
  adopt() {
    this.#sequence = Number(this.#host.getAttribute('data-kly-seq') ?? 0);
    const missed = this.#missed;
    this.#missed = false;
    return missed;
  }
}

/**
 * Calls callback now and whenever the element's children change (Blazor inserts children after the element).
 * Changes inside an element matching `ignore` do not count: it is DOM another library owns (the editor surface), which
 * changes on every keystroke and holds nothing for the element to wire.
 */
export function observeChildren(host, callback, { ignore = null } = {}) {
  const inside = (node) => (node instanceof Element ? node : node.parentElement)?.closest(ignore) != null;
  const observer = new MutationObserver((records, self) => {
    if (ignore && records.every((record) => inside(record.target))) return;
    callback(records, self);
  });
  observer.observe(host, { childList: true, subtree: true });
  callback();
  return observer;
}

/**
 * What a shortcut whose element is `element` does while a modal dialog is open (the page behind it is not available,
 * though it is not marked inert): "run" (no modal is open, or the modals open contain the element), "consume" (the only
 * modal open is the one the element belongs to, like the hidden trigger of a search rendered next to its dialog in the
 * same <kly-modal>: the key is taken so the browser does not run its own, but the element is not clicked, the dialog is
 * already open) or "skip" (the page behind an unrelated modal: the key is left alone).
 */
export function shortcutState(element) {
  let consume = false;
  for (const dialog of document.querySelectorAll('dialog:modal')) {
    if (dialog.contains(element)) continue;
    if (dialog.closest('kly-modal')?.contains(element)) consume = true;
    else return 'skip';
  }
  return consume ? 'consume' : 'run';
}

/**
 * Moves focus within items with arrow keys, Home, End and first-letter typeahead. Returns true when handled.
 * A horizontal list in a right-to-left page (rtl) goes forward with ArrowLeft, as the WAI-ARIA Authoring Practices ask.
 */
export function rovingKey(event, items, current, { vertical = true, rtl = false } = {}) {
  if (items.length === 0) return false;
  const index = items.indexOf(current);
  const next = vertical ? 'ArrowDown' : rtl ? 'ArrowLeft' : 'ArrowRight';
  const previous = vertical ? 'ArrowUp' : rtl ? 'ArrowRight' : 'ArrowLeft';
  let target = null;
  if (event.key === next) target = items[(index + 1) % items.length];
  else if (event.key === previous) target = items[index < 0 ? items.length - 1 : (index - 1 + items.length) % items.length];
  else if (event.key === 'Home') target = items[0];
  else if (event.key === 'End') target = items[items.length - 1];
  else if (event.key.length === 1 && /\S/.test(event.key)) {
    const letter = event.key.toLowerCase();
    const ordered = [...items.slice(index + 1), ...items.slice(0, index + 1)];
    target = ordered.find((item) => item.textContent.trim().toLowerCase().startsWith(letter)) ?? null;
  }
  if (!target) return false;
  event.preventDefault();
  target.focus();
  return true;
}

/** True in TV mode (remote control navigation): there the arrows move focus between controls, and a closed popup opens only with Select/Enter. */
export function isTvMode() {
  return document.documentElement.hasAttribute('data-kly-tv');
}
