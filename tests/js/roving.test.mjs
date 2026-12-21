import { test } from 'node:test';
import assert from 'node:assert/strict';
import { rovingKey } from '../../src/Klyroo.UI/js/shared.js';

let focused = null;
const items = ['Apple', 'Banana', 'Cherry', 'Date'].map((name) => ({ name, textContent: name, focus() { focused = this; } }));
const press = (key, current, options) => {
  focused = null;
  const handled = rovingKey({ key, preventDefault() {} }, items, current, options);
  return handled ? focused.name : null;
};

test('the arrows move to the next and the previous item, wrapping around', () => {
  assert.equal(press('ArrowDown', items[0]), 'Banana');
  assert.equal(press('ArrowUp', items[0]), 'Date');
  assert.equal(press('ArrowDown', items[3]), 'Apple');
  assert.equal(press('ArrowRight', items[0], { vertical: false }), 'Banana');
  assert.equal(press('ArrowLeft', items[0], { vertical: false }), 'Date');
});

test('from outside the items, the next arrow goes to the first and the previous one to the last', () => {
  assert.equal(press('ArrowDown', null), 'Apple');
  assert.equal(press('ArrowUp', null), 'Date');
  assert.equal(press('ArrowLeft', null, { vertical: false }), 'Date');
});

test('in a right-to-left page the horizontal arrows are swapped: ArrowLeft goes forward', () => {
  assert.equal(press('ArrowLeft', items[0], { vertical: false, rtl: true }), 'Banana');
  assert.equal(press('ArrowRight', items[0], { vertical: false, rtl: true }), 'Date');
  // Vertical lists are not concerned.
  assert.equal(press('ArrowDown', items[0], { rtl: true }), 'Banana');
});
