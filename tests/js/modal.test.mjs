import { test } from 'node:test';
import assert from 'node:assert/strict';
import { installFakeDom, h } from './fake-dom.mjs';

const root = installFakeDom();
const { KlyModalElement } = await import('../../src/Klyroo.UI/js/modal.js');

function modal(attributes = {}, ...content) {
  const trigger = h('button');
  const close = h('button', { 'data-kly-close': '' });
  const dialog = h('dialog', {}, close, ...content);
  const element = new KlyModalElement();
  for (const [name, value] of Object.entries(attributes)) element.attributes.set(name, value);
  element.append(h('span', { 'data-slot': 'trigger' }, trigger), dialog);
  const reports = [];
  element.addEventListener('kly-toggle', (event) => reports.push(event.detail.open));
  return { element, trigger, close, dialog, reports };
}

test('closing the dialog reports open=false', () => {
  const { element, trigger, close, reports } = modal();
  root.append(element);
  trigger.fire({ type: 'click' });
  close.fire({ type: 'click' });
  assert.deepEqual(reports, [true, false]);
  element.remove();
});

test('a modal moved in the document (a keyed list re-ordered) still reports its close', () => {
  const { element, trigger, close, dialog, reports } = modal();
  const first = h('div');
  const second = h('div');
  root.append(first, second);
  first.append(element);
  second.append(element); // disconnected, then connected again
  assert.equal(dialog.listenerCount('close'), 1);
  trigger.fire({ type: 'click' });
  close.fire({ type: 'click' });
  assert.deepEqual(reports, [true, false]);
  assert.equal(element.dataset.state, 'closed');
  first.remove();
  second.remove();
});

test('Escape in a modal that cannot be dismissed is stopped, so the dialog stays open', () => {
  const field = h('input');
  const { element } = modal({}, field);
  root.append(element);
  assert.equal(field.fire({ type: 'keydown', key: 'Escape' }), false);
  element.remove();
});

test('Escape inside an open popover of a modal that cannot be dismissed is left to the popover', () => {
  // The browser closes a popover="auto" on Escape only when the keydown is not canceled.
  const item = h('button', { role: 'menuitem' });
  const popover = h('div', { popover: 'auto' }, item);
  const { element } = modal({}, h('kly-dropdown-menu', {}, popover));
  root.append(element);
  popover.popoverOpen = true;
  assert.equal(item.fire({ type: 'keydown', key: 'Escape' }), true);
  popover.popoverOpen = false;
  assert.equal(item.fire({ type: 'keydown', key: 'Escape' }), false);
  element.remove();
});
