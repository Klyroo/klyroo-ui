import { test } from 'node:test';
import assert from 'node:assert/strict';
import { registerHooks } from 'node:module';
import { setTimeout as delay } from 'node:timers/promises';
import { installFakeDom, h } from './fake-dom.mjs';

// Floating UI needs layout: a stand-in that does nothing.
registerHooks({
  resolve(specifier, context, next) {
    if (specifier !== '@floating-ui/dom') return next(specifier, context);
    const source = `
      export const autoUpdate = () => () => {};
      export const computePosition = async () => ({ x: 0, y: 0, placement: 'top' });
      export const flip = () => ({}); export const offset = () => ({}); export const shift = () => ({}); export const size = () => ({});`;
    return { url: 'data:text/javascript,' + encodeURIComponent(source), shortCircuit: true };
  },
});

const root = installFakeDom();
const { KlyTooltipElement } = await import('../../src/Klyroo.UI/js/tooltip.js');

async function shownTooltip() {
  const trigger = h('button');
  const content = h('div', { popover: 'manual', role: 'tooltip' });
  const tooltip = new KlyTooltipElement();
  tooltip.attributes.set('delay', '0');
  tooltip.append(h('span', { 'data-slot': 'trigger' }, trigger), content);
  const dialog = h('dialog', {}, tooltip);
  root.append(dialog);
  trigger.fire({ type: 'pointerover', pointerType: 'mouse' });
  await delay(5);
  assert.equal(content.popoverOpen, true);
  return { trigger, content, dialog };
}

test('Escape hides an open tooltip and is spent on it, so the dialog it sits in stays open', async () => {
  const { trigger, content, dialog } = await shownTooltip();
  const notCanceled = trigger.fire({ type: 'keydown', key: 'Escape' });
  assert.equal(content.popoverOpen, false);
  assert.equal(notCanceled, false);
  dialog.remove();
});

test('Escape with no tooltip open is left alone', async () => {
  const { trigger, content, dialog } = await shownTooltip();
  trigger.fire({ type: 'keydown', key: 'Escape' });
  assert.equal(content.popoverOpen, false);
  assert.equal(trigger.fire({ type: 'keydown', key: 'Escape' }), true);
  dialog.remove();
});
