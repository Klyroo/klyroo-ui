// A page without the Klyroo stylesheet shows bare HTML and no error: say what is missing in the console.

/** The message for a page that has Klyroo components and no Klyroo stylesheet, or null. */
export function missingStylesheet(root, read = (el) => getComputedStyle(el).getPropertyValue('--klyroo-radius')) {
  if (!root.querySelector('[data-slot], [data-kly-main], kly-toaster')) return null;
  if (read(root).trim() !== '') return null;
  return (
    'Klyroo.UI: the page has Klyroo components but no Klyroo stylesheet, so they are not styled. Link _content/Klyroo.UI/klyroo.preflight.css and ' +
    '_content/Klyroo.UI/klyroo.css in <head>, or the stylesheet your app compiles with the Klyroo theme.'
  );
}

/** Checks once, after the stylesheets of the page have loaded. */
export function checkStylesheet() {
  const check = () => {
    const message = missingStylesheet(document.documentElement);
    if (message) console.warn(message);
  };
  if (document.readyState === 'complete') check();
  else addEventListener('load', check, { once: true });
}
