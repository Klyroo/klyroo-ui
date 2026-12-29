// Runs the browser tests of the templates (tests/Klyroo.UI.E2E, already built) and runs a failed test a second time.
//   node build/run-browser-tests.mjs [--threads 3]          (KLYROO_BROWSER picks the browser)
// A test that fails twice fails the run. One that passes the second time does not, but it is reported as unstable (a warning on the run and a table in
// its summary) with its first failure: the cause still has to be found, it is a race in the test or a rare defect of a component.
// More than MAX_RETRIED failures are not run again: that many are no accident. klyroo-stack has the same script, which also splits its tests.
import { spawnSync } from 'node:child_process';
import { appendFileSync, mkdtempSync, readFileSync, rmSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

const MAX_RETRIED = 5;

const option = (name, fallback) => {
  const index = process.argv.indexOf(`--${name}`);
  return index < 0 ? fallback : process.argv[index + 1];
};
const threads = option('threads', '3');
const browser = process.env.KLYROO_BROWSER || 'chromium';

const root = join(dirname(fileURLToPath(import.meta.url)), '..');
const program = join(root, 'tests', 'Klyroo.UI.E2E', 'bin', 'Release', 'net11.0', 'Klyroo.UI.E2E');
const work = mkdtempSync(join(tmpdir(), 'klyroo-browser-tests-'));
process.on('exit', () => rmSync(work, { recursive: true, force: true }));

/** Every test, one entry per row of a theory. */
function listTests() {
  const { stdout, stderr, status, error } = spawnSync(program, ['-list', 'full/json', '-preEnumerateTheories', '-noColor'], { encoding: 'utf8', maxBuffer: 1 << 28 });
  if (error || status !== 0) throw new Error(`The tests could not be listed: ${error ?? stderr}`);
  const tests = JSON.parse(stdout.slice(stdout.indexOf('[{'), stdout.lastIndexOf('}]') + 2)).filter((test) => !test.Explicit);
  if (new Set(tests.map((test) => test.DisplayName)).size !== tests.length) throw new Error('Two tests have the same display name: their results could not be told apart.');
  return tests;
}

/** Runs the tests and returns the ones that did not pass, with why. Throws when the run says nothing about some of them. */
function run(tests, attempt, threadCount) {
  const results = join(work, `attempt-${attempt}.json`);
  const { status, signal, error } = spawnSync(program,
    ['-preEnumerateTheories', '-noColor', '-maxThreads', String(threadCount), '-result-ctrf', results, ...tests.flatMap((test) => ['-id', test.ID])],
    { stdio: 'inherit' });
  if (error) throw error;
  let report;
  try {
    report = JSON.parse(readFileSync(results, 'utf8')).results;
  } catch {
    throw new Error(`The test program wrote no results (exit code ${status}, signal ${signal}).`);
  }
  const seen = new Map(report.tests.map((result) => [result.name, result]));
  const missing = tests.filter((test) => !seen.has(test.DisplayName));
  if (missing.length > 0) throw new Error(`${missing.length} tests have no result, the first is ${missing[0].DisplayName}.`);
  const failed = tests.filter((test) => !['passed', 'skipped', 'pending'].includes(seen.get(test.DisplayName).status))
    .map((test) => ({ ...test, message: seen.get(test.DisplayName).message ?? '' }));
  // A failure outside the tests (a fixture that cannot be disposed, for example) is in the exit code only.
  if (failed.length === 0 && status !== 0) throw new Error(`Every test passed but the test program ended with exit code ${status}.`);
  return failed;
}

const summary = (text) => process.env.GITHUB_STEP_SUMMARY && appendFileSync(process.env.GITHUB_STEP_SUMMARY, text + '\n');
const short = (test) => test.DisplayName.replace('Klyroo.UI.E2E.', '');
const firstLines = (message) => message.split('\n').slice(0, 3).join(' ').trim();
// The characters a workflow command and a Markdown table give a meaning to.
const command = (text) => text.replaceAll('%', '%25').replaceAll('\r', '%0D').replaceAll('\n', '%0A');
const cell = (text) => text.replaceAll('|', '\\|').replaceAll('<', '&lt;').replaceAll('\r', ' ').replaceAll('\n', ' ');

function report(title, kind, tests) {
  if (tests.length === 0) return;
  console.log(`\n${title}:`);
  for (const test of tests) {
    console.log(`  ${short(test)}\n    ${firstLines(test.message)}`);
    if (process.env.GITHUB_ACTIONS) console.log(`::${kind} title=${title}::${command(`${short(test)}: ${firstLines(test.message)}`)}`);
  }
  summary(`### ${title}\n\n| Test | First failure |\n|---|---|\n${tests.map((test) => `| ${cell(short(test))} | ${cell(firstLines(test.message))} |`).join('\n')}\n`);
}

const all = listTests();
console.log(`${all.length} tests in ${browser}, ${threads} at a time.`);
if (all.length === 0) throw new Error('No test to run.');

const failed = run(all, 1, threads);
let broken = failed;
if (failed.length > 0 && failed.length <= MAX_RETRIED) {
  console.log(`\n${failed.length} failed, run a second time:`);
  const again = new Set(run(failed, 2, 2).map((test) => test.ID));
  broken = failed.filter((test) => again.has(test.ID));
}
report(`Unstable browser test in ${browser} (failed, then passed)`, 'warning', failed.filter((test) => !broken.includes(test)));
report(`Failed browser test in ${browser}${failed.length > MAX_RETRIED ? '' : ' (twice)'}`, 'error', broken);
console.log(`\n${all.length} tests, ${broken.length} failed, ${failed.length - broken.length} unstable.`);
process.exit(broken.length > 0 ? 1 : 0);
