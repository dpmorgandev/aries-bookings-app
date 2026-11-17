// SessionStart (harness C11): one JSON of context lines. Built-ins only, no writes, always exit 0.
import fs from 'node:fs';
import path from 'node:path';
import { git, topLevel, readStdin } from './lib/repo.mjs';

function lines(input) {
  const top = topLevel(input.cwd || process.cwd());
  const out = [];
  const branch = git(top, ['rev-parse', '--abbrev-ref', 'HEAD']);
  const dirty = git(top, ['status', '--porcelain']).split('\n').filter(Boolean).length;
  out.push(`[context] branch=${branch} dirty=${dirty}`);

  const dir = path.join(top, 'docs', 'context');
  const snaps = fs.existsSync(dir) ? fs.readdirSync(dir).filter((n) => n.endsWith('.md')).sort() : [];
  if (snaps.length) {
    const latest = snaps.at(-1);
    const text = fs.readFileSync(path.join(dir, latest), 'utf8');
    const ts = text.match(/^timestamp:\s*(\S+)/m)?.[1];
    const age = ts ? ((Date.now() - Date.parse(ts)) / 3.6e6).toFixed(1) : '?';
    out.push(`latest snapshot: ${latest} (${age}h)`);
    out.push(`next-action: ${text.match(/^next-action:\s*(.*)$/m)?.[1] ?? '(none)'}`);
  } else {
    out.push('latest snapshot: (none)');
  }

  const wts = git(top, ['worktree', 'list', '--porcelain'])
    .split('\n')
    .filter((l) => l.startsWith('worktree '))
    .map((l) => path.relative(top, l.slice(9)).split(path.sep).join('/'))
    .filter(Boolean);
  out.push(`worktrees: ${wts.length ? wts.join(', ') : '(none)'}`);
  out.push(input.source === 'compact'
    ? 'Run /load-context-chain and confirm with David before resuming.'
    : 'Run /orient before any work.');
  return out;
}

let text;
try {
  text = lines(await readStdin()).join('\n');
} catch (e) {
  text = `[context] unavailable (${e.message.split('\n')[0]}). Run /orient before any work.`;
}
process.stdout.write(JSON.stringify({ hookSpecificOutput: { hookEventName: 'SessionStart', additionalContext: text } }));
process.exit(0);
