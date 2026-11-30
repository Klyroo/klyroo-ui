// Writes docs/icons/lucide.json, the data of the icon gallery of the documentation site (docs/icons.md): every Lucide icon with its markup, the other names that
// reach it, and whether Klyroo.UI embeds it (the names of build/builtin-icons.json). From @iconify-json/lucide, like build/gen-icons.mjs. Part of `npm run icons`.
import { readFileSync, writeFileSync, mkdirSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

const root = join(dirname(fileURLToPath(import.meta.url)), '..');
const read = (p) => JSON.parse(readFileSync(join(root, p), 'utf8'));
const lucide = read('node_modules/@iconify-json/lucide/icons.json');
const info = read('node_modules/@iconify-json/lucide/info.json');
const builtin = new Set(read('build/builtin-icons.json').icons);

// An alias reaches its parent unchanged, unless it flips or rotates it: such a name is a different drawing and is left out.
const aliases = new Map();
for (const [alias, { parent, hFlip, vFlip, rotate }] of Object.entries(lucide.aliases ?? {})) {
  if (hFlip || vFlip || rotate || !lucide.icons[parent]) continue;
  aliases.set(parent, [...(aliases.get(parent) ?? []), alias]);
}

const icons = Object.keys(lucide.icons).sort().map((name) => {
  const names = aliases.get(name)?.sort();
  const entry = { n: name, b: lucide.icons[name].body };
  if (names) entry.a = names;
  if (builtin.has(name) || names?.some((alias) => builtin.has(alias))) entry.x = true;
  return entry;
});

const missing = [...builtin].filter((name) => !icons.some((icon) => icon.n === name || icon.a?.includes(name)));
if (missing.length) throw new Error(`build/builtin-icons.json names icons the gallery does not have: ${missing.join(', ')}`);

const set = {
  name: info.name,
  prefix: 'lucide',
  license: info.license.spdx,
  licenseUrl: info.license.url,
  size: lucide.width ?? 24,
  icons,
};
const out = join(root, 'docs/icons/lucide.json');
mkdirSync(dirname(out), { recursive: true });
writeFileSync(out, JSON.stringify(set) + '\n');
console.log(`docs/icons/lucide.json: ${icons.length} icons, ${icons.filter((i) => i.x).length} embedded`);
