// Copies the ## Contract section of every docs/specs/*.spec.md verbatim to docs/contracts/<spec>.md (harness C4).
// Agents read docs/contracts/ and never docs/specs/. Run after any spec change; the output is committed.
// `--check` exits 1 when a contract file is missing or out of date, and writes nothing.
import fs from 'node:fs';
import path from 'node:path';

const root = path.resolve(path.dirname(new URL(import.meta.url).pathname.replace(/^\/([a-z]:)/i, '$1')), '..');
const specsDir = path.join(root, 'docs', 'specs');
const outDir = path.join(root, 'docs', 'contracts');
const check = process.argv.includes('--check');

function contractOf(text, file) {
  const lines = text.replace(/\r\n/g, '\n').split('\n');
  let inFence = false;
  let start = -1;
  let end = lines.length;
  for (let i = 0; i < lines.length; i++) {
    if (/^\s*```/.test(lines[i])) inFence = !inFence;
    if (inFence) continue;
    if (start < 0 && /^## Contract\s*$/.test(lines[i])) start = i;
    else if (start >= 0 && /^## /.test(lines[i])) {
      end = i;
      break;
    }
  }
  if (start < 0) throw new Error(`${file}: no "## Contract" section`);
  while (end > start + 1 && lines[end - 1].trim() === '') end--;
  return lines.slice(start, end).join('\n');
}

const stale = [];
fs.mkdirSync(outDir, { recursive: true });
for (const file of fs.readdirSync(specsDir).filter((n) => n.endsWith('.spec.md')).sort()) {
  const text = fs.readFileSync(path.join(specsDir, file), 'utf8');
  const name = file.replace(/\.spec\.md$/, '');
  const status = text.match(/^status:\s*(\S+)/m)?.[1] ?? 'unknown';
  const body =
    `<!-- Copied verbatim from docs/specs/${file} (status: ${status}) by scripts/extract-contracts.mjs. Do not edit. -->\n\n` +
    contractOf(text, file) +
    '\n';
  const out = path.join(outDir, `${name}.md`);
  const current = fs.existsSync(out) ? fs.readFileSync(out, 'utf8').replace(/\r\n/g, '\n') : null;
  if (current === body) continue;
  if (check) stale.push(`docs/contracts/${name}.md`);
  else fs.writeFileSync(out, body);
}
if (check && stale.length) {
  console.error(`contracts out of date: ${stale.join(', ')}. Run node scripts/extract-contracts.mjs`);
  process.exit(1);
}
console.log(check ? 'contracts up to date' : `contracts written to docs/contracts/`);
