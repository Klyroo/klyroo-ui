import { test } from 'node:test';
import assert from 'node:assert/strict';
import { missingStylesheet } from '../../src/Klyroo.UI/js/stylesheet-check.js';

const page = (hasComponents) => ({ querySelector: () => (hasComponents ? {} : null) });

test('a page with components and no Klyroo token names the two stylesheets', () => {
  const message = missingStylesheet(page(true), () => '');
  assert.match(message, /klyroo\.preflight\.css/);
  assert.match(message, /klyroo\.css/);
});

test('a styled page says nothing', () => {
  assert.equal(missingStylesheet(page(true), () => ' 0.375rem'), null);
});

test('a page without components says nothing', () => {
  assert.equal(missingStylesheet(page(false), () => ''), null);
});
