// What refresh() does after an enhanced navigation (index.js calls it on enhancedload, after Blazor merged the server's page into the open one).
// A bound element on a static page renders data-kly-seq="0" forever: no circuit renders the sequence of the reports it makes. So every change the
// user makes leaves the element with a sequence above the rendered one, and the merge that follows is ignored as older than that report. refresh()
// takes the rendered sequence as the baseline (Reporter.adopt), and shows the state the server rendered when that render changed it (another page);
// a render of the same state keeps what the user did. Renders after it are applied again.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { registerHooks } from 'node:module';
import { installFakeDom, h } from './fake-dom.mjs';

const floating = (globalThis.__klyFloating = { active: 0 });
registerHooks({
  resolve(specifier, context, next) {
    if (specifier !== '@floating-ui/dom') return next(specifier, context);
    const source = `
      const state = globalThis.__klyFloating;
      export const autoUpdate = () => { state.active++; let live = true; return () => { if (live) { live = false; state.active--; } }; };
      export const computePosition = async () => ({ x: 0, y: 0, placement: 'bottom' });
      export const flip = () => ({}); export const offset = () => ({}); export const shift = () => ({}); export const size = () => ({});`;
    return { url: 'data:text/javascript,' + encodeURIComponent(source), shortCircuit: true };
  },
});

const root = installFakeDom();
globalThis.window ??= { addEventListener() {}, removeEventListener() {} };
globalThis.DOMRect ??= class { constructor(x, y, width, height) { Object.assign(this, { x, y, width, height, left: x, top: y }); } };
globalThis.requestAnimationFrame ??= (callback) => setTimeout(callback, 0);

const { KlyTabsElement } = await import('../../src/Klyroo.UI/js/tabs.js');
const { KlyAccordionElement } = await import('../../src/Klyroo.UI/js/accordion.js');
const { KlyTreeElement } = await import('../../src/Klyroo.UI/js/tree.js');
const { KlyCollapsibleElement } = await import('../../src/Klyroo.UI/js/collapsible.js');
const { KlySplitterElement } = await import('../../src/Klyroo.UI/js/splitter.js');
const { KlyModalElement } = await import('../../src/Klyroo.UI/js/modal.js');
const { KlyPopoverElement } = await import('../../src/Klyroo.UI/js/popover.js');
const { KlySelectElement } = await import('../../src/Klyroo.UI/js/select.js');
const { KlyContextMenuElement } = await import('../../src/Klyroo.UI/js/context-menu.js');

const settle = () => new Promise((resolve) => setTimeout(resolve, 0));

function mount(element) {
  for (const child of [...root.children]) child.remove();
  root.append(element);
  return element;
}

/** What Blazor's merge does to the element: it writes the attributes of the new render (the element's own ones stay data-kly-seq="0"). */
function merge(element, attributes) {
  for (const [name, value] of Object.entries(attributes)) {
    if (value === null) element.removeAttribute(name);
    else element.setAttribute(name, value);
  }
}

function tabs(attributes) {
  const element = new KlyTabsElement();
  for (const [name, value] of Object.entries(attributes)) element.attributes.set(name, value);
  const tab = (value, selected) => h('button', { role: 'tab', 'data-value': value, 'aria-selected': String(selected) });
  const panel = (value, hidden) => h('div', hidden ? { role: 'tabpanel', 'data-value': value, hidden: '' } : { role: 'tabpanel', 'data-value': value });
  element.append(h('div', { role: 'tablist' }, tab('a', true), tab('b', false), tab('c', false)), panel('a', false), panel('b', true), panel('c', true));
  return mount(element);
}

const selectedTab = (element) => element.querySelectorAll('[role="tab"]').find((t) => t.getAttribute('aria-selected') === 'true')?.dataset.value;

test('bound tabs: a render ignored after the user picked a tab is shown by refresh(), and later renders apply again', async () => {
  const element = tabs({ 'data-kly-seq': '0', value: 'a' });
  element.querySelectorAll('[role="tab"]')[2].click();
  assert.equal(selectedTab(element), 'c');

  merge(element, { value: 'b' });
  await settle();
  assert.equal(selectedTab(element), 'c', 'the merge is older than the report: ignored');
  element.refresh();
  assert.equal(selectedTab(element), 'b');
  assert.equal(element.querySelectorAll('[role="tab"]')[1].tabIndex, 0);

  merge(element, { value: 'a' });
  await settle();
  assert.equal(selectedTab(element), 'a', 'the next render is not stale any more');
});

test('unbound tabs keep the tab the user picked when the merge did not change the rendered one', () => {
  const element = tabs({ value: 'a' });
  element.querySelectorAll('[role="tab"]')[2].click();
  element.refresh();
  assert.equal(selectedTab(element), 'c');
});

test('bound accordion: refresh() opens the items the server rendered open', async () => {
  const element = new KlyAccordionElement();
  element.attributes.set('data-kly-seq', '0');
  element.attributes.set('value', 'a');
  const item = (value) => h('div', { 'data-slot': 'item', 'data-value': value },
    h('h3', {}, h('button', { 'data-kly-accordion-trigger': '', 'aria-expanded': 'false' })), h('div', { 'data-kly-accordion-content': '', hidden: 'until-found' }));
  element.append(item('a'), item('b'), item('c'));
  mount(element);
  const trigger = (i) => element.querySelectorAll('[data-kly-accordion-trigger]')[i];
  trigger(2).click();
  assert.equal(trigger(2).getAttribute('aria-expanded'), 'true');

  merge(element, { value: 'b' });
  await settle();
  element.refresh();
  assert.deepEqual([0, 1, 2].map((i) => trigger(i).getAttribute('aria-expanded')), ['false', 'true', 'false']);
});

test('bound tree: refresh() selects the item the server rendered selected', async () => {
  const element = new KlyTreeElement();
  element.attributes.set('data-kly-seq', '0');
  element.attributes.set('value', 'one');
  const item = (value) => h('li', { role: 'none' }, h('div', { role: 'treeitem', 'data-value': value, 'aria-selected': String(value === 'one') }));
  element.append(h('ul', { role: 'tree' }, item('one'), item('two'), item('three')));
  mount(element);
  const node = (value) => element.querySelectorAll('[role="treeitem"]').find((n) => n.dataset.value === value);
  node('three').click();
  assert.equal(node('three').getAttribute('aria-selected'), 'true');

  merge(element, { value: 'two' });
  await settle();
  element.refresh();
  assert.equal(node('two').getAttribute('aria-selected'), 'true');
  assert.equal(node('three').getAttribute('aria-selected'), 'false');
});

test('bound collapsible: refresh() shows the open state the server rendered', async () => {
  const element = new KlyCollapsibleElement();
  element.attributes.set('data-kly-seq', '0');
  const trigger = h('button', { 'data-kly-collapsible-trigger': '', 'aria-expanded': 'false' });
  const content = h('div', { 'data-kly-collapsible-content': '', hidden: 'until-found' });
  element.append(trigger, content);
  mount(element);
  trigger.click();
  trigger.click();
  assert.equal(trigger.getAttribute('aria-expanded'), 'false');

  merge(element, { open: '' });
  await settle();
  element.refresh();
  assert.equal(trigger.getAttribute('aria-expanded'), 'true');
  assert.equal(content.hasAttribute('hidden'), false);
});

test('bound splitter: refresh() lays out the sizes the server rendered, not the ones the user moved to', async () => {
  const element = new KlySplitterElement();
  element.attributes.set('data-kly-seq', '0');
  element.attributes.set('sizes', '50,50');
  const left = h('div', { 'data-kly-panel': '' });
  const handle = h('div', { role: 'separator' });
  const right = h('div', { 'data-kly-panel': '' });
  element.append(left, handle, right);
  mount(element);
  element.attributeChangedCallback('sizes');
  handle.fire({ type: 'keydown', key: 'ArrowRight' });
  assert.equal(handle.getAttribute('aria-valuenow'), '55');

  merge(element, { sizes: '30,70' });
  await settle();
  assert.equal(handle.getAttribute('aria-valuenow'), '55', 'ignored as older than the report');
  element.refresh();
  assert.equal(handle.getAttribute('aria-valuenow'), '30');
  assert.equal(left.style.flex, '30 1 0%');
});

test('bound modal: refresh() opens the dialog the server rendered open', async () => {
  const element = new KlyModalElement();
  element.attributes.set('data-kly-seq', '0');
  const trigger = h('button');
  const close = h('button', { 'data-kly-close': '' });
  const dialog = h('dialog', {}, close);
  element.append(h('span', { 'data-slot': 'trigger' }, trigger), dialog);
  mount(element);
  trigger.click();
  close.click();
  assert.equal(dialog.open, false);

  merge(element, { open: '' });
  await settle();
  assert.equal(dialog.open, false, 'ignored as older than the reports');
  element.refresh();
  assert.equal(dialog.open, true);
});

test('unbound modal: refresh() leaves a dialog the user opened open when the server did not render it open', () => {
  const element = new KlyModalElement();
  const trigger = h('button');
  const dialog = h('dialog', {}, h('button', { 'data-kly-close': '' }));
  element.append(h('span', { 'data-slot': 'trigger' }, trigger), dialog);
  mount(element);
  trigger.click();
  element.refresh();
  assert.equal(dialog.open, true);
  dialog.close();
});

test('bound popover: refresh() shows the panel the server rendered open', async () => {
  const element = new KlyPopoverElement();
  element.attributes.set('data-kly-seq', '0');
  const trigger = h('button');
  const content = h('div', { popover: 'auto', 'data-slot': 'content' });
  element.append(h('span', { 'data-slot': 'trigger' }, trigger), content);
  mount(element);
  content.showPopover();
  content.hidePopover();

  merge(element, { open: '' });
  await settle();
  assert.equal(content.popoverOpen, false, 'ignored as older than the reports');
  element.refresh();
  assert.equal(content.popoverOpen, true);
  content.hidePopover();
});

test('bound select: refresh() shows the value the server rendered', async () => {
  const element = new KlySelectElement();
  element.attributes.set('data-kly-seq', '0');
  element.attributes.set('value', 'a');
  const label = h('span', { 'data-slot': 'label', 'data-label': 'A' });
  const trigger = h('button', { 'data-slot': 'trigger', role: 'combobox' }, label);
  const option = (value) => h('div', { role: 'option', 'data-value': value, 'data-label': value.toUpperCase(), 'aria-selected': String(value === 'a') });
  const content = h('div', { popover: 'auto', 'data-slot': 'content' }, h('div', { role: 'listbox' }, option('a'), option('b'), option('c')));
  element.append(trigger, content);
  mount(element);
  content.showPopover();
  element.querySelectorAll('[role="option"]')[2].click();
  assert.equal(label.dataset.label, 'C');

  merge(element, { value: 'b' });
  await settle();
  assert.equal(label.dataset.label, 'C', 'ignored as older than the report');
  element.refresh();
  assert.equal(label.dataset.label, 'B');
});

test('bound context menu: refresh() opens the menu the server rendered open, at the centre of its area', async () => {
  const element = new KlyContextMenuElement();
  element.attributes.set('data-kly-seq', '0');
  const area = h('div', { 'data-slot': 'trigger' });
  area.getBoundingClientRect = () => ({ left: 0, top: 0, width: 100, height: 40, right: 100, bottom: 40 });
  const menu = h('div', { popover: 'manual', role: 'menu' }, h('div', { role: 'menuitem' }));
  element.append(area, menu);
  mount(element);
  area.fire({ type: 'contextmenu', clientX: 5, clientY: 5 });
  assert.equal(menu.popoverOpen, true);
  menu.hidePopover();

  merge(element, { open: '' });
  await settle();
  assert.equal(menu.popoverOpen, false, 'ignored as older than the reports');
  element.refresh();
  assert.equal(menu.popoverOpen, true);
  menu.hidePopover();
  element.remove();
});

// The same page again (an enhanced reload, a form post that renders what it rendered before): the render holds the state it held, so what
// the user did stays. Only the attributes Blazor resets (the panel styles, the dialog) are set again from the element's own state.
test('bound splitter: a render of the same sizes keeps the sizes the user moved to', async () => {
  const element = new KlySplitterElement();
  element.attributes.set('data-kly-seq', '0');
  element.attributes.set('sizes', '40,60');
  const left = h('div', { 'data-kly-panel': '' });
  const handle = h('div', { role: 'separator' });
  element.append(left, handle, h('div', { 'data-kly-panel': '' }));
  mount(element);
  element.attributeChangedCallback('sizes', null, '40,60');
  handle.fire({ type: 'keydown', key: 'ArrowRight' });
  assert.equal(handle.getAttribute('aria-valuenow'), '45');

  left.style = {};
  element.refresh();
  assert.equal(handle.getAttribute('aria-valuenow'), '45');
  assert.equal(left.style.flex, '45 1 0%');

  // A later render that changes the sizes applies again.
  merge(element, { sizes: '20,80' });
  await settle();
  assert.equal(handle.getAttribute('aria-valuenow'), '20');
});

test('bound modal: a render that still says closed keeps the dialog the user opened', () => {
  const element = new KlyModalElement();
  element.attributes.set('data-kly-seq', '0');
  const trigger = h('button');
  const dialog = h('dialog', {}, h('button', { 'data-kly-close': '' }));
  element.append(h('span', { 'data-slot': 'trigger' }, trigger), dialog);
  mount(element);
  trigger.click();
  element.refresh();
  assert.equal(dialog.open, true);
  dialog.close();
});

test('bound tabs: a render of the same value keeps the tab the user picked', () => {
  const element = tabs({ 'data-kly-seq': '0', value: 'a' });
  element.querySelectorAll('[role="tab"]')[2].click();
  element.refresh();
  assert.equal(selectedTab(element), 'c');
});
