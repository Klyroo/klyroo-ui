// The smallest DOM the lifecycle of a custom element needs under `node --test`: a tree of elements with attributes, connected and
// disconnected callbacks (moving an element disconnects and connects it again, as in a browser), bubbling events, the selectors the
// elements use (`:scope > tag`, `[attr]`, `[attr="v"]`, `:popover-open`, `:modal`, descendant and child combinators), dialogs and popovers.
// It is not a browser: what it does not model (layout, focus rules, the top layer) a test must not rely on. Import it before the element.

function splitTop(selector, separator) {
  const parts = [];
  let depth = 0;
  let current = '';
  for (const c of selector) {
    if (c === '(' || c === '[') depth++;
    if (c === ')' || c === ']') depth--;
    if (c === separator && depth === 0) {
      parts.push(current);
      current = '';
    } else {
      current += c;
    }
  }
  parts.push(current);
  return parts.map((s) => s.trim()).filter((s) => s !== '');
}

function matchSimple(element, simple) {
  const match = /^([a-zA-Z][\w-]*|\*)?((?:\[[^\]]+\]|:not\((?:[^()]|\([^)]*\))*\)|:[\w-]+|#[\w-]+)*)$/.exec(simple);
  if (!match) throw new Error(`fake-dom: unsupported selector ${simple}`);
  if (match[1] && match[1] !== '*' && element.localName !== match[1].toLowerCase()) return false;
  for (const part of match[2].match(/\[[^\]]+\]|:not\((?:[^()]|\([^)]*\))*\)|:[\w-]+|#[\w-]+/g) ?? []) {
    if (part.startsWith('[')) {
      const [, name, value] = /^\[([\w-]+)(?:="([^"]*)")?\]$/.exec(part);
      if (!element.hasAttribute(name) || (value !== undefined && element.getAttribute(name) !== value)) return false;
    } else if (part.startsWith(':not(')) {
      if (matchSimple(element, part.slice(5, -1))) return false;
    } else if (part === ':popover-open') {
      if (!element.popoverOpen) return false;
    } else if (part === ':modal') {
      if (!element.modal) return false;
    } else if (part.startsWith('#')) {
      if (element.id !== part.slice(1)) return false;
    } else {
      throw new Error(`fake-dom: unsupported pseudo-class ${part}`);
    }
  }
  return true;
}

function matchComplex(element, selector, scope) {
  const tokens = selector.replace(/\s*>\s*/g, ' > ').split(/\s+/);
  const at = (node, i) => {
    if (tokens[i] === ':scope') return node === scope;
    if (!matchSimple(node, tokens[i])) return false;
    if (i === 0) return true;
    if (tokens[i - 1] === '>') return node.parentElement ? at(node.parentElement, i - 2) : false;
    for (let p = node.parentElement; p; p = p.parentElement) if (at(p, i - 1)) return true;
    return false;
  };
  return at(element, tokens.length - 1);
}

const dataName = (key) => 'data-' + key.replace(/[A-Z]/g, (c) => '-' + c.toLowerCase());

export class FakeElement {
  constructor(tag) {
    this.localName = tag ?? Object.getPrototypeOf(this).fakeTag;
    this.attributes = new Map();
    this.children = [];
    this.parentElement = null;
    this.listeners = new Map();
    this.popoverOpen = false;
    this.modal = false;
    this.style = {};
    this.dataset = new Proxy({}, {
      get: (_, key) => this.getAttribute(dataName(key)) ?? undefined,
      set: (_, key, value) => { this.setAttribute(dataName(key), String(value)); return true; },
      deleteProperty: (_, key) => { this.removeAttribute(dataName(key)); return true; },
    });
  }

  get id() { return this.getAttribute('id') ?? ''; }
  set id(value) { this.setAttribute('id', value); }
  get hidden() { return this.hasAttribute('hidden'); }
  set hidden(value) { if (value) this.setAttribute('hidden', ''); else this.removeAttribute('hidden'); }
  get open() { return this.hasAttribute('open'); }
  get textContent() { return this.text ?? this.children.map((c) => c.textContent).join(''); }
  set textContent(value) { this.text = value; }
  get isConnected() {
    let node = this;
    while (node.parentElement) node = node.parentElement;
    return node === globalThis.document?.documentElement;
  }

  getAttribute(name) { return this.attributes.has(name) ? this.attributes.get(name) : null; }
  hasAttribute(name) { return this.attributes.has(name); }
  setAttribute(name, value) { const old = this.getAttribute(name); this.attributes.set(name, String(value)); this.#changed(name, old); }
  removeAttribute(name) { if (!this.attributes.has(name)) return; const old = this.getAttribute(name); this.attributes.delete(name); this.#changed(name, old); }
  #changed(name, old) {
    if (this.constructor.observedAttributes?.includes(name)) this.attributeChangedCallback?.(name, old, this.getAttribute(name));
  }

  append(...nodes) {
    for (const node of nodes) {
      node.remove();
      node.parentElement = this;
      this.children.push(node);
      if (node.isConnected) node.connect();
    }
  }
  remove() {
    const parent = this.parentElement;
    if (!parent) return;
    const was = this.isConnected;
    parent.children.splice(parent.children.indexOf(this), 1);
    this.parentElement = null;
    if (was) this.disconnect();
  }
  connect() { this.connectedCallback?.(); for (const child of this.children) child.connect(); }
  disconnect() {
    // A browser hides a removed popover and takes a removed dialog out of the top layer without firing any event, during the removal:
    // the disconnected callbacks run once the whole subtree is out.
    for (const node of [this, ...this.descendants()]) {
      node.popoverOpen = false;
      node.modal = false;
    }
    for (const node of [this, ...this.descendants()]) node.disconnectedCallback?.();
  }

  contains(node) { for (; node; node = node.parentElement) if (node === this) return true; return false; }
  matches(selector) { return splitTop(selector, ',').some((s) => matchComplex(this, s, null)); }
  closest(selector) { for (let n = this; n; n = n.parentElement) if (n.matches(selector)) return n; return null; }
  *descendants() { for (const child of this.children) { yield child; yield* child.descendants(); } }
  querySelectorAll(selector) {
    const parts = splitTop(selector, ',');
    return [...this.descendants()].filter((e) => parts.some((s) => matchComplex(e, s, this)));
  }
  querySelector(selector) { return this.querySelectorAll(selector)[0] ?? null; }
  focus() { globalThis.document.activeElement = this; }
  click() { this.fire({ type: 'click' }); }
  scrollIntoView() {}

  addEventListener(type, listener, options) {
    const capture = options === true || options?.capture === true;
    const list = this.listeners.get(type) ?? [];
    if (!list.some((l) => l.listener === listener && l.capture === capture)) list.push({ listener, capture });
    this.listeners.set(type, list);
  }
  removeEventListener(type, listener, options) {
    const capture = options === true || options?.capture === true;
    this.listeners.set(type, (this.listeners.get(type) ?? []).filter((l) => l.listener !== listener || l.capture !== capture));
  }
  listenerCount(type) { return this.listeners.get(type)?.length ?? 0; }

  /**
   * Dispatches `init` (a plain object with a type) at this element: capturing listeners from the root down, then the element, then, when it
   * bubbles (the default), its ancestors. Returns false when it was canceled.
   */
  fire(init) {
    const event = { bubbles: true, defaultPrevented: false, ...init, target: this, preventDefault() { this.defaultPrevented = true; } };
    const path = [];
    for (let node = this; node; node = node.parentElement) path.push(node);
    const call = (node, capture) => {
      for (const l of [...(node.listeners.get(event.type) ?? [])]) if (node === this || l.capture === capture) l.listener.call(node, event);
    };
    for (const node of path.slice(1).reverse()) call(node, true);
    call(this);
    if (event.bubbles) for (const node of path.slice(1)) call(node, false);
    return !event.defaultPrevented;
  }
  dispatchEvent(event) {
    return this.fire({ type: event.type, detail: event.detail, bubbles: event.bubbles, newState: event.newState });
  }

  showPopover() { this.popoverOpen = true; this.fire({ type: 'toggle', newState: 'open', bubbles: false }); }
  hidePopover() { this.popoverOpen = false; this.fire({ type: 'toggle', newState: 'closed', bubbles: false }); }
  showModal() { this.setAttribute('open', ''); this.modal = true; }
  close() { if (!this.open) return; this.removeAttribute('open'); this.modal = false; this.fire({ type: 'close', bubbles: false }); }
}

/** Installs the globals the elements read (HTMLElement, customElements, document...) and returns the root of the document. */
export function installFakeDom() {
  const registry = new Map();
  globalThis.HTMLElement = FakeElement;
  globalThis.Element = FakeElement;
  // Only the native controls need a class of their own (`instanceof HTMLInputElement`): none of the fake elements is one.
  globalThis.HTMLInputElement = class {};
  globalThis.HTMLSelectElement = class {};
  globalThis.customElements = { get: (name) => registry.get(name), define: (name, type) => { type.prototype.fakeTag = name; registry.set(name, type); } };
  globalThis.MutationObserver = class { observe() {} disconnect() {} };
  globalThis.CustomEvent = class { constructor(type, init) { this.type = type; this.detail = init?.detail; this.bubbles = init?.bubbles ?? false; } };
  globalThis.Event = class { constructor(type, init) { this.type = type; this.bubbles = init?.bubbles ?? false; } };
  globalThis.CSS ??= { escape: (s) => s };
  globalThis.getComputedStyle = (element) => ({ direction: element.closest?.('[dir="rtl"]') ? 'rtl' : 'ltr' });
  const root = new FakeElement('html');
  globalThis.document = {
    documentElement: root,
    body: root,
    activeElement: null,
    querySelectorAll: (s) => root.querySelectorAll(s),
    querySelector: (s) => root.querySelector(s),
    // Listeners of the document sit on the root element: every event of the tree that bubbles reaches them.
    addEventListener: (type, listener, options) => root.addEventListener(type, listener, options),
    removeEventListener: (type, listener, options) => root.removeEventListener(type, listener, options),
    createElement: (tag) => new FakeElement(tag),
  };
  return root;
}

/** Builds an element with attributes and children, not connected. */
export function h(tag, attributes = {}, ...children) {
  const element = new FakeElement(tag);
  for (const [name, value] of Object.entries(attributes)) element.attributes.set(name, value);
  for (const child of children) {
    child.parentElement = element;
    element.children.push(child);
  }
  return element;
}
