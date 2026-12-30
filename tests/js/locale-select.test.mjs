import { test } from 'node:test';
import assert from 'node:assert/strict';
import { installFakeDom, h } from './fake-dom.mjs';

const root = installFakeDom();
const calls = [];
globalThis.matchMedia = () => ({ matches: false, addEventListener() {} });
globalThis.location = { protocol: 'https:', reload: () => calls.push('reload') };
document.baseURI = 'https://example.com/';
Object.defineProperty(document, 'cookie', {
  get: () => { calls.push('read'); return ''; },
  set: (value) => calls.push(value),
});
await import('../../src/Klyroo.UI/js/layout.js');

function choose(attributes, value) {
  calls.length = 0;
  const select = h('kly-select');
  const host = h('div', { 'data-kly-locale-select': '', ...attributes }, select);
  root.append(host);
  select.fire({ type: 'kly-change', detail: { value } });
  host.remove();
  return calls;
}

test('a language is written in the culture cookie, read back, and only then the page reloads', () => {
  // Without the read, Chromium can send the request of the reload before it has stored the cookie: the page comes back in the old language.
  assert.deepEqual(choose({ 'data-kly-reload': '' }, 'fr'), [
    '.AspNetCore.Culture=c%3Dfr%7Cuic%3Dfr; path=/; max-age=31536000; samesite=lax; secure',
    'read',
    'reload',
  ]);
});

test('the name and the path of the cookie follow the attributes, and nothing reloads without data-kly-reload', () => {
  const written = choose({ 'data-kly-cookie': 'lang', 'data-kly-cookie-path': '/app' }, 'de');
  assert.equal(written[0], 'lang=c%3Dde%7Cuic%3Dde; path=/app; max-age=31536000; samesite=lax; secure');
  assert.equal(written.includes('reload'), false);
});
