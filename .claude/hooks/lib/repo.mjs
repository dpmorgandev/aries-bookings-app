// Path and git helpers shared by the hooks. Built-ins only.
import { execFileSync } from 'node:child_process';
import path from 'node:path';

export function git(cwd, args) {
  return execFileSync('git', args, { cwd, encoding: 'utf8', stdio: ['ignore', 'pipe', 'ignore'] }).trim();
}

export function topLevel(cwd) {
  return path.resolve(git(cwd, ['rev-parse', '--show-toplevel']));
}

// Repo-relative, forward slashes. A path inside .claude/worktrees/<node>/ is mapped to the same
// path in the worktree, so rules behave the same in the main checkout and in a worktree (harness C7).
export function relPath(top, p) {
  const abs = path.resolve(top, p);
  let rel = path.relative(top, abs).split(path.sep).join('/');
  const m = rel.match(/^\.claude\/worktrees\/[^/]+\/(.*)$/);
  if (m) rel = m[1];
  return rel;
}

export function outsideRepo(rel) {
  return rel === '..' || rel.startsWith('../') || path.isAbsolute(rel);
}

export function existsOnMain(top, rel) {
  try {
    execFileSync('git', ['cat-file', '-e', `main:${rel}`], { cwd: top, stdio: 'ignore' });
    return true;
  } catch {
    return false;
  }
}

export function currentNode(top) {
  try {
    const b = git(top, ['rev-parse', '--abbrev-ref', 'HEAD']);
    const m = b.match(/^feature\/(.+)$/);
    return m ? m[1] : null;
  } catch {
    return null;
  }
}

export async function readStdin() {
  let s = '';
  for await (const chunk of process.stdin) s += chunk;
  return JSON.parse(s);
}
