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
