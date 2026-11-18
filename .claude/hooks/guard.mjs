// PreToolUse guard (harness C7, C8). Deny = exit 2 with one line naming the rule.
// No agent_id (the main session): G5 only, fail open. With agent_id: every rule, fail closed.
import { ROLES, HARNESS_PATHS, UNREADABLE, PROTECTED, PROTECTED_ON_MAIN, changedPaths } from './lib/roles.mjs';
import { topLevel, relPath, outsideRepo, existsOnMain, currentNode, readStdin } from './lib/repo.mjs';
import { recordBaseline } from './lib/baseline.mjs';

const FILE_WRITE = new Set(['Edit', 'Write', 'NotebookEdit']);
const FILE_READ = new Set(['Read', 'Grep', 'Glob']);
const SHELL = new Set(['Bash', 'PowerShell']);
const GIT_READ = new Set(['status', 'diff', 'log', 'show', 'rev-parse', 'ls-files', 'blame']);

function deny(reason) {
  process.stderr.write(reason + '\n');
  process.exit(2);
}

// Commands are split into segments on ; & | and newlines; quotes are kept, so `sh -c "git push -f"` is still seen.
const segments = (cmd) => cmd.replace(/\\/g, '/').split(/[;&|\n]+/);

// G5, for everyone: no force push, no hook bypass, no merge on GitHub.
function g5(cmd) {
  for (const s of segments(cmd)) {
    if (/\bgit\b/.test(s)) {
      if (/\bpush\b/.test(s) && /\s(-f|--force|--force-with-lease|--force-if-includes)(\s|=|$|["'])/.test(s))
        return 'G5: no force push';
      if (/\bpush\b/.test(s) && /\s-[a-zA-Z]*f[a-zA-Z]*(\s|$)/.test(s)) return 'G5: no force push';
      if (/\bpush\b/.test(s) && /\s["']?\+[^\s"']+/.test(s)) return 'G5: no force push (a refspec starting with +)';
      if (/--no-verify\b/.test(s)) return 'G5: no --no-verify';
      if (/\bcommit\b/.test(s) && /\s-[aeqsuvm]*n[aeqsuvm]*(\s|$)/.test(s)) return 'G5: no commit -n';
      if (/-c\s*["']?core\.hookspath/i.test(s)) return 'G5: no git -c core.hooksPath';
      const hp = s.match(/core\.hookspath(?:\s+|=)["']?([^\s"']*)/i);
      if (hp && /\bconfig\b/.test(s) && (/--unset/.test(s) || (hp[1] && hp[1] !== '.githooks')))
        return 'G5: core.hooksPath stays .githooks';
    }
    if (/(^|[\s"'(`])gh\s+pr\s+merge\b/.test(s)) return 'G5: nobody merges on GitHub';
  }
  return null;
}

function shellRules(cmd) {
  for (const s of segments(cmd)) {
    for (const m of s.matchAll(/(?:^|[\s"'(`])git((?:\s+(?:-[Cc]\s+\S+|--?[a-z][\w-]*(?:=\S+)?))*)\s+([a-z][a-z-]*)/g))
      if (!GIT_READ.has(m[2])) return `G4: agents may run only git ${[...GIT_READ].join('|')} (not git ${m[2]})`;
    if (/(^|[\s"'(`])gh(\s|$)/.test(s)) return 'G4: agents may not run gh';
    if (/\bdotnet\s+(add|remove)\b.*\b(package|reference)\b/.test(s)) return 'G11: package or reference change; put it in requests[]';
    if (/\bdotnet\s+(new|sln)\b/.test(s)) return 'G11: new projects are made by the orchestrator; put it in requests[]';
    if (/\bnpm\s+(install|i|add|uninstall|un|remove|rm|r)\b(\s+-\S+)*\s+[^-\s]/.test(s))
      return 'G11: npm package change; put it in requests[]';
    if (/\b(yarn|pnpm)\s+(add|remove)\b/.test(s)) return 'G11: package change; put it in requests[]';
    if (/docs\/specs|requirements\.md/.test(s)) return 'G3: agents read docs/contracts, never docs/specs or requirements.md';
  }
  return null;
}

function writeRules(top, rel, role) {
  if (outsideRepo(rel)) return `G1: ${role} may not write outside the repo (${rel})`;
  if (HARNESS_PATHS.some((r) => r.test(rel))) return `G6: agents may not change the harness or its inputs (${rel})`;
  if (PROTECTED.some((r) => r.test(rel))) return `G11: protected file; put it in requests[] (${rel})`;
  if (PROTECTED_ON_MAIN.some((f) => f(rel)) && existsOnMain(top, rel))
    return `G11: protected file on main; put it in requests[] (${rel})`;
  if (!ROLES[role].canWrite(rel, { node: currentNode(top) })) return `G1: ${role} may not write ${rel}`;
  return null;
}

function readRules(top, tool, input) {
  const target = input.file_path || input.path || '';
  const rel = target ? relPath(top, target) : '';
  if (target && UNREADABLE.some((r) => r.test(rel))) return 'G3: agents read docs/contracts, never docs/specs or requirements.md';
  if (/docs[\\/]specs|requirements\.md/.test(`${input.pattern || ''} ${input.glob || ''}`))
    return 'G3: agents read docs/contracts, never docs/specs or requirements.md';
  // A content search from the root or docs/ would read the specs: it needs a path or a file filter.
  if (tool === 'Grep' && (rel === '' || rel === 'docs') && !input.glob && !input.type)
    return 'G3: give Grep a path below the root (or a glob) so it cannot read docs/specs';
  return null;
}

function check(input) {
  const tool = input.tool_name;
  const ti = input.tool_input || {};
  const cmd = SHELL.has(tool) ? String(ti.command || '') : '';
  if (cmd) {
    const r = g5(cmd);
    if (r) return r;
  }
  if (!input.agent_id) return null;

  const role = input.agent_type;
  if (!ROLES[role]) return `G1: unknown agent type '${role}'; only the ten harness agents may run here`;
  const top = topLevel(input.cwd || process.cwd());
  if (ROLES[role].kind === 'producer') recordBaseline(input.agent_id, top, changedPaths(top)); // G1 attribution (C8)

  if (FILE_READ.has(tool)) return readRules(top, tool, ti);
  if (FILE_WRITE.has(tool)) return writeRules(top, relPath(top, ti.file_path || ti.notebook_path || ''), role);
  if (cmd) return shellRules(cmd);
  return null;
}

let input;
try {
  input = await readStdin();
} catch {
  process.exit(0); // no input to judge; never lock the main session out
}
let reason;
try {
  reason = check(input);
} catch (e) {
  if (input.agent_id) reason = `guard: failed closed (${e.message.split('\n')[0]})`;
}
if (reason) deny(reason);
process.exit(0);
