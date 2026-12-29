// The sentinel of a KlyInfiniteScroll after a virtualized table (Blazor 11's <Virtualize>): it waits for the rendered rows to reach the end
// of what is loaded before it asks for more, so a box scrolled past the rendered rows does not chain-load page after page.
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { installFakeDom, h } from './fake-dom.mjs';

const root = installFakeDom();
globalThis.window ??= { scrollY: 0, addEventListener() {}, removeEventListener() {} };
globalThis.requestAnimationFrame ??= (callback) => setTimeout(callback, 0);

const mutationObservers = [];
globalThis.MutationObserver = class {
  constructor(callback) { this.callback = callback; this.options = null; mutationObservers.push(this); }
  observe(target, options) { this.target = target; this.options = options; this.live = true; }
  disconnect() { this.live = false; }
};
const intersectionObservers = [];
globalThis.IntersectionObserver = class {
  constructor(callback, options) { this.callback = callback; this.options = options; this.targets = new Set(); intersectionObservers.push(this); }
  observe(target) { this.targets.add(target); }
  unobserve(target) { this.targets.delete(target); }
  disconnect() { this.targets.clear(); }
  /** What the browser reports for each observed target: in view or not. */
  report(isIntersecting) { this.callback([...this.targets].map((target) => ({ target, isIntersecting }))); }
};

const { KlyInfiniteScrollElement } = await import('../../src/Klyroo.UI/js/infinite-scroll.js');

const box = (height) => ({ top: 0, bottom: height, left: 0, right: 100, width: 100, height });

/** A scroll box holding a virtualized table (spacer, rows, spacer) and the sentinel element after it. */
function setup({ virtualized = true, after = 0 } = {}) {
  for (const child of [...root.children]) child.remove();
  const spacer = (height) => {
    const element = h('tr', { 'data-blazor-virtualize-reserved-height': `${height}px`, 'aria-hidden': 'true' });
    element.getBoundingClientRect = () => box(Number.parseFloat(element.getAttribute('data-blazor-virtualize-reserved-height')));
    return element;
  };
  const last = spacer(after);
  const scroller = h('div', virtualized ? { id: 'list', 'data-virtualized': '' } : { id: 'list' },
    h('table', {}, h('tbody', {}, spacer(0), h('tr', {}), last)));
  Object.assign(scroller, { scrollTop: 0, scrollHeight: 2000, clientHeight: 400 });
  scroller.getBoundingClientRect = () => box(400);
  const sentinel = h('div', { 'data-slot': 'sentinel' });
  sentinel.getBoundingClientRect = () => box(1);
  const element = new KlyInfiniteScrollElement();
  for (const [name, value] of Object.entries({ 'data-kly-seq': '0', 'data-has-more': '', 'data-root': '#list' })) element.attributes.set(name, value);
  element.append(sentinel);
  scroller.append(element);
  const reports = [];
  element.addEventListener('kly-change', (event) => reports.push(event.detail));
  root.append(scroller);
  const observer = intersectionObservers.at(-1);
  const windowWatch = () => mutationObservers.findLast((o) => o.live && o.options?.attributeFilter?.includes('data-blazor-virtualize-reserved-height'));
  return { element, last, scroller, observer, reports, windowWatch };
}

test('a sentinel in view after the rendered rows of a virtualized table asks for more only once the rows reached the end', () => {
  const { last, observer, reports, windowWatch } = setup({ after: 900 });
  observer.report(true);
  assert.equal(reports.length, 0, 'rows are still reserved after the window: no load yet');
  const watch = windowWatch();
  assert.ok(watch, 'waits for the window to catch up');

  // Virtualize renders more rows, the end is still not there.
  last.setAttribute('data-blazor-virtualize-reserved-height', '300px');
  watch.callback([]);
  assert.equal(reports.length, 0);

  // The last rows are rendered: the sentinel is looked at again and the observer reports it in view.
  last.setAttribute('data-blazor-virtualize-reserved-height', '0px');
  watch.callback([]);
  assert.equal(watch.live, false, 'the watch ends');
  observer.report(true);
  assert.equal(reports.length, 1);
  assert.equal(reports[0].value, 'more');
});

test('a sentinel after a virtualized table whose rows reached the end asks at once', () => {
  const { observer, reports, windowWatch } = setup({ after: 0 });
  observer.report(true);
  assert.equal(reports.length, 1);
  assert.equal(windowWatch(), undefined);
});

test('a box that is not virtualized is not concerned', () => {
  const { observer, reports } = setup({ virtualized: false, after: 900 });
  observer.report(true);
  assert.equal(reports.length, 1);
});

test('the watch of the window stops with the element', () => {
  const { element, observer, windowWatch } = setup({ after: 900 });
  observer.report(true);
  const watch = windowWatch();
  element.remove();
  assert.equal(watch.live, false);
});

const frame = () => new Promise((resolve) => setTimeout(resolve, 5));

/** A load asked for at 1300 of a box that ends at 1600 (300px ahead of the end, like the margin of a table). */
function loading() {
  const all = setup({ after: 0 });
  all.scroller.scrollTop = 1300;
  all.observer.report(true);
  assert.equal(all.reports.length, 1);
  all.scrollTo = (top) => { all.scroller.scrollTop = top; all.scroller.dispatchEvent(new Event('scroll')); };
  all.rowsArrive = () => { all.scroller.scrollHeight = 3000; };
  all.loadOver = () => { all.element.setAttribute('data-loads', '1'); return frame(); };
  return all;
}

test('a user who scrolls on while a page loads stays there when its rows arrive', async () => {
  const { scroller, scrollTo, rowsArrive, loadOver } = loading();
  scrollTo(1500);
  rowsArrive();
  await loadOver();
  assert.equal(scroller.scrollTop, 1500);
});

test('a user who scrolls on into the new rows before the load is over stays there', async () => {
  const { scroller, scrollTo, rowsArrive, loadOver } = loading();
  rowsArrive();
  scrollTo(1900);
  await loadOver();
  assert.equal(scroller.scrollTop, 1900);
});

test('a pull of Virtualize to the new bottom is undone, back to where the user had scrolled meanwhile', async () => {
  const { scroller, scrollTo, rowsArrive, loadOver } = loading();
  scrollTo(1500);
  rowsArrive();
  scrollTo(2600);
  await loadOver();
  assert.equal(scroller.scrollTop, 1500);
});
