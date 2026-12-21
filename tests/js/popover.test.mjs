import { test } from 'node:test';
import assert from 'node:assert/strict';
import { registerHooks } from 'node:module';
import { installFakeDom, h } from './fake-dom.mjs';

// Floating UI needs layout: a stand-in counts the panels that are kept next to their trigger.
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
const { KlyPopoverElement } = await import('../../src/Klyroo.UI/js/popover.js');

function openPopover() {
  const trigger = h('button');
  const content = h('div', { popover: 'auto', 'data-slot': 'content' });
  const element = new KlyPopoverElement();
  element.append(h('span', { 'data-slot': 'trigger' }, trigger), content);
  root.append(element);
  content.showPopover();
  assert.equal(floating.active, 1, 'the open panel follows its trigger');
  assert.equal(element.dataset.state, 'open');
  return { element, trigger, content };
}

test('A panel replaced while open stops following the trigger and the popover no longer says it is open', () => {
  const { element, trigger, content } = openPopover();

  // A render swaps the panel (a keyed block, a conditional): the browser hides the removed popover without a toggle event.
  content.remove();
  element.append(h('div', { popover: 'auto', 'data-slot': 'content' }));
  element.refresh();

  assert.equal(floating.active, 0);
  assert.equal(element.dataset.state, 'closed');
  assert.equal(trigger.getAttribute('aria-expanded'), 'false');
  element.remove();
});

test('A panel removed while open stops following the trigger', () => {
  const { element, content } = openPopover();

  content.remove();
  element.refresh();

  assert.equal(floating.active, 0);
  assert.equal(element.dataset.state, 'closed');
  element.remove();
});

test('A panel replaced while the popover is meant to stay open opens in its place, with one position tracker', () => {
  const { element } = openPopover();
  element.attributes.set('open', '');
  const next = h('div', { popover: 'auto', 'data-slot': 'content' });

  element.querySelector(':scope > [popover]').remove();
  element.append(next);
  element.refresh();

  assert.equal(next.popoverOpen, true);
  assert.equal(floating.active, 1);
  assert.equal(element.dataset.state, 'open');
  element.remove();
  assert.equal(floating.active, 0);
});
