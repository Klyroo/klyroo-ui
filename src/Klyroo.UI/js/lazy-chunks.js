// Lazy dynamic imports for optional heavy browser modules. Each chunk sits next to Klyroo.UI.lib.module.js
// in the package's static web assets and is fetched at most once when its element or API is actually used.

let spatialPromise = null;
let spatialModule = null;
let calendarPromise = null;
let colorPickerPromise = null;
let agentPromise = null;

export function loadSpatial() {
  if (!spatialPromise) {
    spatialPromise = import(new URL('./klyroo-spatial.js', import.meta.url).href).then((mod) => {
      spatialModule = mod;
      return mod;
    });
  }
  return spatialPromise;
}

export function loadedSpatial() {
  return spatialModule;
}

export function loadCalendar() {
  return (calendarPromise ??= import(new URL('./klyroo-calendar.js', import.meta.url).href));
}

export function loadColorPicker() {
  return (colorPickerPromise ??= import(new URL('./klyroo-color-picker.js', import.meta.url).href));
}

export function loadAgent() {
  return (agentPromise ??= import(new URL('./klyroo-agent.js', import.meta.url).href));
}

/** Triggers lazy chunk loading for any optional custom elements already present in a DOM subtree. */
export function scanLazyElements(root = document) {
  if (!calendarPromise && (root.localName === 'kly-calendar' || root.querySelector?.('kly-calendar'))) {
    loadCalendar();
  }
  if (!colorPickerPromise && (root.localName === 'kly-color-picker' || root.querySelector?.('kly-color-picker'))) {
    loadColorPicker();
  }
}
