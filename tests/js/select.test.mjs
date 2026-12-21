import { test } from 'node:test';
import assert from 'node:assert/strict';
import { registerHooks } from 'node:module';
import { installFakeDom, h } from './fake-dom.mjs';

// Floating UI needs layout: a stand-in counts the lists that are kept next to their trigger.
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
const { KlySelectElement } = await import('../../src/Klyroo.UI/js/select.js');
const { KlySelectMenuElement } = await import('../../src/Klyroo.UI/js/select-menu.js');

function moveWhileOpen(element, trigger) {
  const first = h('div');
  const second = h('div');
  root.append(first, second);
  first.append(element);
  trigger.fire({ type: 'keydown', key: 'ArrowDown' });
  assert.equal(floating.active, 1, 'the open list follows its trigger');
  // A keyed list re-ordered moves the element: the browser hides the open popover without a toggle event.
  second.append(element);
  assert.equal(floating.active, 0);
  return () => { first.remove(); second.remove(); };
}

test('a select moved while its list was open positions the list again when it opens', () => {
  const element = new KlySelectElement();
  const trigger = h('button', { 'data-slot': 'trigger', role: 'combobox' });
  const content = h('div', { popover: 'auto', 'data-slot': 'content' },
    h('div', { role: 'listbox' }, h('div', { role: 'option', 'data-value': 'a' }), h('div', { role: 'option', 'data-value': 'b' })));
  element.append(trigger, content);
  const cleanup = moveWhileOpen(element, trigger);
  assert.equal(element.dataset.state, 'closed');
  trigger.fire({ type: 'keydown', key: 'ArrowDown' });
  assert.equal(floating.active, 1);
  content.hidePopover();
  assert.equal(floating.active, 0);
  cleanup();
});

test('a select menu moved while its list was open positions the list again when it opens', () => {
  const element = new KlySelectMenuElement();
  const trigger = h('button', { 'data-slot': 'trigger', role: 'combobox' });
  const search = h('input', { 'data-slot': 'search' });
  const content = h('div', { popover: '', 'data-slot': 'content' }, search,
    h('div', { role: 'listbox' }, h('div', { role: 'option', 'data-value': 'a', 'data-label': 'Apple' })));
  element.append(trigger, content);
  const cleanup = moveWhileOpen(element, trigger);
  assert.equal(element.dataset.state, 'closed');
  trigger.fire({ type: 'keydown', key: 'ArrowDown' });
  assert.equal(floating.active, 1);
  content.hidePopover();
  assert.equal(floating.active, 0);
  cleanup();
});
