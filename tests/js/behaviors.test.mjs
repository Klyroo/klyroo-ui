import { test } from 'node:test';
import assert from 'node:assert/strict';
import { createUndoStack, createTypeahead } from '../../src/Klyroo.UI/js/behaviors.js';

// ---- createUndoStack

test('undo stack starts empty and returns current when undo or redo has nothing to apply', () => {
  const stack = createUndoStack();
  assert.equal(stack.current, null);
  assert.equal(stack.canUndo, false);
  assert.equal(stack.canRedo, false);
  assert.equal(stack.undo(), null);
  assert.equal(stack.redo(), null);

  const seeded = createUndoStack({ initial: 'a' });
  assert.equal(seeded.current, 'a');
  assert.equal(seeded.canUndo, false);
  assert.equal(seeded.canRedo, false);
  assert.equal(seeded.undo(), 'a');
  assert.equal(seeded.redo(), 'a');
});

test('record, undo and redo walk through history and update canUndo and canRedo', () => {
  const stack = createUndoStack();

  assert.equal(stack.record('a'), 'a');
  assert.equal(stack.current, 'a');
  assert.equal(stack.canUndo, false);
  assert.equal(stack.canRedo, false);

  assert.equal(stack.record('b'), 'b');
  assert.equal(stack.record('c'), 'c');
  assert.equal(stack.canUndo, true);
  assert.equal(stack.canRedo, false);

  assert.equal(stack.undo(), 'b');
  assert.equal(stack.current, 'b');
  assert.equal(stack.canUndo, true);
  assert.equal(stack.canRedo, true);

  assert.equal(stack.undo(), 'a');
  assert.equal(stack.canUndo, false);
  assert.equal(stack.canRedo, true);

  // Undoing at the bottom stays on the earliest snapshot.
  assert.equal(stack.undo(), 'a');
  assert.equal(stack.canUndo, false);

  assert.equal(stack.redo(), 'b');
  assert.equal(stack.redo(), 'c');
  assert.equal(stack.canUndo, true);
  assert.equal(stack.canRedo, false);

  // Redoing at the top stays on the latest snapshot.
  assert.equal(stack.redo(), 'c');
  assert.equal(stack.canRedo, false);
});

test('recording a new value after undo discards the redo branch', () => {
  const stack = createUndoStack({ initial: 'a' });
  stack.record('b');
  stack.record('c');
  stack.undo();
  assert.equal(stack.canRedo, true);

  stack.record('d');
  assert.equal(stack.current, 'd');
  assert.equal(stack.canRedo, false);
  assert.equal(stack.redo(), 'd');
  assert.equal(stack.undo(), 'b');
  assert.equal(stack.undo(), 'a');
});

test('recording the same value is a no-op and preserves the redo branch', () => {
  const stack = createUndoStack({ initial: 'a' });
  stack.record('b');
  stack.undo();
  assert.equal(stack.current, 'a');
  assert.equal(stack.canUndo, false);
  assert.equal(stack.canRedo, true);

  assert.equal(stack.record('a'), 'a');
  assert.equal(stack.canUndo, false);
  assert.equal(stack.canRedo, true);
  assert.equal(stack.redo(), 'b');

  // Object.is semantics: NaN equals NaN, so recording NaN again is also a no-op.
  const nanStack = createUndoStack({ initial: Number.NaN });
  nanStack.record(Number.NaN);
  assert.equal(nanStack.canUndo, false);
});

test('limit drops the oldest entry when past history grows beyond it', () => {
  const stack = createUndoStack({ limit: 2, initial: 1 });
  stack.record(2);
  stack.record(3);
  stack.record(4);

  assert.equal(stack.current, 4);
  assert.equal(stack.undo(), 3);
  assert.equal(stack.undo(), 2);
  assert.equal(stack.canUndo, false);
  assert.equal(stack.undo(), 2);
});

test('clear drops past and future history while keeping current', () => {
  const stack = createUndoStack({ initial: 'a' });
  stack.record('b');
  stack.record('c');
  stack.undo();
  assert.equal(stack.canUndo, true);
  assert.equal(stack.canRedo, true);

  stack.clear();
  assert.equal(stack.current, 'b');
  assert.equal(stack.canUndo, false);
  assert.equal(stack.canRedo, false);
  assert.equal(stack.undo(), 'b');
  assert.equal(stack.redo(), 'b');
});

// ---- createTypeahead

const key = (k, modifiers = {}) => ({
  key: k,
  ctrlKey: false,
  metaKey: false,
  altKey: false,
  ...modifiers,
});

test('typeahead matches on the buffered prefix across strings, labeled objects and elements', (t) => {
  t.mock.timers.enable({ apis: ['setTimeout'] });
  const hits = [];
  const ta = createTypeahead({
    timeout: 500,
    onMatch: (match, buffer) => hits.push([match, buffer]),
  });
  const items = ['Apple', 'Apricot', { label: '  Banana  ' }, { textContent: 'Blueberry' }];

  assert.equal(ta.keydown(key('a'), items), 'Apple');
  assert.equal(ta.keydown(key('P'), items), 'Apple');
  assert.equal(ta.keydown(key('r'), items), 'Apricot');
  assert.equal(ta.keydown(key('z'), items), null);
  assert.deepEqual(hits, [
    ['Apple', 'a'],
    ['Apple', 'ap'],
    ['Apricot', 'apr'],
  ]);

  t.mock.timers.tick(500);
  assert.deepEqual(ta.keydown(key('b'), items), { label: '  Banana  ' });
  assert.deepEqual(ta.keydown(key('l'), items), { textContent: 'Blueberry' });
});

test('typeahead ignores Ctrl, Meta, Alt, multi-character keys and whitespace without touching the buffer', (t) => {
  t.mock.timers.enable({ apis: ['setTimeout'] });
  const matches = [];
  const ta = createTypeahead({
    timeout: 500,
    onMatch: (match) => matches.push(match),
  });
  const items = ['Apple', 'Apricot', 'Banana'];

  assert.equal(ta.keydown(key('a'), items), 'Apple');

  for (const ignored of [
    key('b', { ctrlKey: true }),
    key('b', { metaKey: true }),
    key('b', { altKey: true }),
    key('Enter'),
    key('ArrowDown'),
    key('Backspace'),
    key('Tab'),
    key('Shift'),
    key(' '),
  ]) {
    assert.equal(ta.keydown(ignored, items), null);
  }

  // The buffered "a" is still intact, so typing "p" then "r" matches "Apricot".
  assert.equal(ta.keydown(key('p'), items), 'Apple');
  assert.equal(ta.keydown(key('r'), items), 'Apricot');
  assert.deepEqual(matches, ['Apple', 'Apple', 'Apricot']);
});

test('typeahead resets the buffer after timeout and refreshes the timer on each character', (t) => {
  t.mock.timers.enable({ apis: ['setTimeout'] });
  const ta = createTypeahead({ timeout: 300 });
  const items = ['Apple', 'Apricot', 'Pear'];

  assert.equal(ta.keydown(key('a'), items), 'Apple');
  t.mock.timers.tick(200);
  // Still within 300 ms, so "p" extends the buffer to "ap" and restarts the timer.
  assert.equal(ta.keydown(key('p'), items), 'Apple');
  t.mock.timers.tick(200);
  // Only 200 ms since "p", so "r" completes "apr" -> "Apricot".
  assert.equal(ta.keydown(key('r'), items), 'Apricot');

  // After the full timeout elapses, the buffer clears and "p" starts fresh -> "Pear".
  t.mock.timers.tick(299);
  assert.equal(ta.keydown(key('z'), items), null);
  t.mock.timers.tick(300);
  assert.equal(ta.keydown(key('p'), items), 'Pear');
});
