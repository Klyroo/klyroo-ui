import { Reporter, observeChildren, rovingKey } from './shared.js';

/**
 * <kly-tabs value="account" orientation="horizontal">
 *   <div role="tablist"><button role="tab" data-value="account" aria-selected="true" aria-controls="…">…</button>…</div>
 *   <div role="tabpanel" data-value="account">…</div> <div role="tabpanel" data-value="…" hidden>…</div>
 * </kly-tabs>
 *
 * WAI-ARIA tabs with automatic activation. The server renders the initial selection, so it reads correctly
 * without scripts; changes are reported with "kly-change".
 */
export class KlyTabsElement extends HTMLElement {
  static observedAttributes = ['data-kly-seq', 'value'];

  #observer = null;
  #reporter = new Reporter(this);

  connectedCallback() {
    this.addEventListener('click', this.#onClick);
    this.addEventListener('keydown', this.#onKeyDown);
    this.#observer = observeChildren(this, () => this.#syncTabIndex());
  }

  disconnectedCallback() {
    this.#observer?.disconnect();
  }

  // A render older than the last report is ignored; once .NET has caught up (data-kly-seq), its value is applied,
  // which also covers a handler that rejected or changed the user's choice.
  attributeChangedCallback(name, oldValue, newValue) {
    if (name === 'value') this.#reporter.noteRender(oldValue, newValue);
    // data-kly-seq is written before the other attributes of the same render: re-apply once they are all in place.
    if (name === 'data-kly-seq') queueMicrotask(() => this.#apply());
    else this.#apply();
  }

  /** After an enhanced navigation merged server HTML over this element: the tab it renders selected, and the roving tabindex. */
  refresh() {
    // The render just merged is the baseline again (see Reporter.adopt); when it changed the state while that looked stale, it is shown.
    if (this.#reporter.adopt()) this.#apply();
    this.#syncTabIndex();
  }

  #apply() {
    const value = this.getAttribute('value');
    if (value !== null && !this.#reporter.isStale()) this.#select(value, false);
  }

  #own(selector) {
    return [...this.querySelectorAll(selector)].filter((el) => el.closest('kly-tabs') === this);
  }

  #tabs() {
    return this.#own('[role="tab"]').filter((tab) => !tab.disabled);
  }

  #syncTabIndex() {
    for (const tab of this.#own('[role="tab"]')) tab.tabIndex = tab.getAttribute('aria-selected') === 'true' ? 0 : -1;
  }

  #select(value, report) {
    let changed = false;
    for (const tab of this.#own('[role="tab"]')) {
      const selected = tab.dataset.value === value;
      if (selected && tab.getAttribute('aria-selected') !== 'true') changed = true;
      tab.setAttribute('aria-selected', String(selected));
      tab.dataset.state = selected ? 'active' : 'inactive';
      tab.tabIndex = selected ? 0 : -1;
    }
    for (const panel of this.#own('[role="tabpanel"]')) panel.hidden = panel.dataset.value !== value;
    if (changed && report) this.#reporter.report('kly-change', { value });
  }

  #onClick = (event) => {
    const tab = event.target.closest?.('[role="tab"]');
    if (tab && !tab.disabled && tab.closest('kly-tabs') === this) this.#select(tab.dataset.value, true);
  };

  #onKeyDown = (event) => {
    const tab = event.target.closest?.('[role="tab"]');
    if (!tab || tab.closest('kly-tabs') !== this) return;
    const vertical = this.getAttribute('orientation') === 'vertical';
    if (event.key.length === 1) return; // no typeahead in tab lists
    const rtl = !vertical && getComputedStyle(this).direction === 'rtl';
    if (rovingKey(event, this.#tabs(), tab, { vertical, rtl })) this.#select(document.activeElement.dataset.value, true);
  };
}

if (!customElements.get('kly-tabs')) customElements.define('kly-tabs', KlyTabsElement);
