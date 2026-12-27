import { test } from 'node:test';
import assert from 'node:assert/strict';
import { installFakeDom, h } from './fake-dom.mjs';

const root = installFakeDom();
const { KlyTreeElement } = await import('../../src/Klyroo.UI/js/tree.js');
const { KlyPinInputElement } = await import('../../src/Klyroo.UI/js/pin-input.js');

function page(dir, element) {
  for (const child of [...root.children]) child.remove();
  root.append(h('div', { dir }, element));
}

// A tree with one collapsed node "a" holding the leaf "a1".
function tree(dir) {
  const node = h('div', { role: 'treeitem', 'aria-expanded': 'false', 'data-value': 'a' });
  const leaf = h('div', { role: 'treeitem', 'data-value': 'a1' });
  const group = h('ul', { role: 'group', hidden: '' }, h('li', { role: 'none' }, leaf));
  const element = new KlyTreeElement();
  element.append(h('ul', { role: 'tree' }, h('li', { role: 'none' }, node, group)));
  page(dir, element);
  return { node, leaf };
}

test('In a left-to-right tree, Right expands a node and Left collapses it', () => {
  const { node } = tree('ltr');
  node.fire({ type: 'keydown', key: 'ArrowRight' });
  assert.equal(node.getAttribute('aria-expanded'), 'true');
  node.fire({ type: 'keydown', key: 'ArrowLeft' });
  assert.equal(node.getAttribute('aria-expanded'), 'false');
});

test('In a right-to-left tree, Left expands a node, enters it, and Right goes back to the parent', () => {
  const { node, leaf } = tree('rtl');
  node.fire({ type: 'keydown', key: 'ArrowLeft' });
  assert.equal(node.getAttribute('aria-expanded'), 'true');
  node.fire({ type: 'keydown', key: 'ArrowLeft' });
  assert.equal(document.activeElement, leaf);
  leaf.fire({ type: 'keydown', key: 'ArrowRight' });
  assert.equal(document.activeElement, node);
  node.fire({ type: 'keydown', key: 'ArrowRight' });
  assert.equal(node.getAttribute('aria-expanded'), 'false');
});

function pin(dir) {
  const cells = [0, 1, 2].map(() => h('input', { 'data-slot': 'cell', maxlength: '1' }));
  const element = new KlyPinInputElement();
  element.append(...cells);
  page(dir, element);
  return cells;
}

test('In a left-to-right pin input, Right goes to the next box and Left to the previous one', () => {
  const cells = pin('ltr');
  cells[1].fire({ type: 'keydown', key: 'ArrowRight' });
  assert.equal(document.activeElement, cells[2]);
  cells[2].fire({ type: 'keydown', key: 'ArrowLeft' });
  assert.equal(document.activeElement, cells[1]);
});

test('In a right-to-left pin input, whose boxes run from right to left, Left goes to the next box and Right to the previous one', () => {
  const cells = pin('rtl');
  cells[1].fire({ type: 'keydown', key: 'ArrowLeft' });
  assert.equal(document.activeElement, cells[2]);
  cells[2].fire({ type: 'keydown', key: 'ArrowRight' });
  assert.equal(document.activeElement, cells[1]);
});
