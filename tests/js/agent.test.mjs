import { test } from 'node:test';
import assert from 'node:assert/strict';
import { setFlagsFromString } from 'node:v8';
import { runInNewContext } from 'node:vm';
import { installFakeDom, h } from './fake-dom.mjs';

setFlagsFromString('--expose-gc');
const gc = runInNewContext('gc');

const root = installFakeDom();
const { createAgent } = await import('../../src/Klyroo.UI/js/agent.js');

function page(...children) {
  for (const child of [...root.children]) child.remove();
  root.append(...children);
}

function confirmButton() {
  const button = h('button', { 'aria-label': 'Delete account', 'data-agent-confirm': '' });
  let clicks = 0;
  button.addEventListener('click', () => clicks++);
  page(button);
  return { button, clicks: () => clicks };
}

test('A step on a data-agent-confirm element is refused when no allow policy is set', async () => {
  const { clicks } = confirmButton();

  const result = await createAgent().act({ steps: [{ ref: 'Delete account', action: 'press' }] });

  assert.equal(result.ok, false);
  assert.match(result.error, /needs confirmation and no allow policy is set/);
  assert.equal(clicks(), 0);
});

test('A step on a data-agent-confirm element runs only when a policy returns exactly true', async () => {
  const { clicks } = confirmButton();

  const vague = await createAgent({ allow: () => undefined }).act({ steps: [{ ref: 'Delete account', action: 'press' }] });
  const truthy = await createAgent().act({ steps: [{ ref: 'Delete account', action: 'press' }], allow: () => 'yes' });
  assert.equal(vague.ok, false);
  assert.equal(truthy.ok, false);
  assert.equal(clicks(), 0);

  const approved = await createAgent({ allow: (step) => step.confirm === true }).act({ steps: [{ ref: 'Delete account', action: 'press' }] });
  assert.equal(approved.ok, true);
  assert.equal(clicks(), 1);
});

test('A step on an element that needs no confirmation runs without a policy', async () => {
  const button = h('button', { 'aria-label': 'Next' });
  let clicks = 0;
  button.addEventListener('click', () => clicks++);
  page(button);

  const result = await createAgent().act({ steps: [{ ref: 'Next', action: 'press' }] });

  assert.equal(result.ok, true);
  assert.equal(clicks, 1);
});

test('The runtime does not keep the components it gave a ref once they leave the page', async () => {
  const held = (() => {
    const input = h('input', { 'aria-label': 'Temporary' });
    page(input);
    createAgent().snapshot();
    input.remove();
    return new WeakRef(input);
  })();

  for (let i = 0; i < 10 && held.deref(); i++) {
    await new Promise((resolve) => setImmediate(resolve));
    gc();
  }

  assert.equal(held.deref(), undefined);
});
