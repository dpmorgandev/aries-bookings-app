// Attributed G1 (harness C8): what the tree held when a producer started, so its stop judges only what it changed.
import crypto from 'node:crypto';
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';

export const baselineFile = (id) => path.join(os.tmpdir(), `aries-base-${String(id).replace(/[^\w-]/g, '')}.json`);

function hash(top, rel) {
  try {
    return crypto.createHash('sha1').update(fs.readFileSync(path.join(top, rel))).digest('hex');
  } catch {
    return 'absent';
  }
}

// Once per agent_id, before its first tool call runs: the tree's top level and a hash of every dirty path.
// paths: changedPaths(top) from roles.mjs (passed in, so the two modules never import each other).
export function recordBaseline(id, top, paths) {
  const f = baselineFile(id);
  if (!id || fs.existsSync(f)) return;
  const hashes = {};
  for (const p of paths) hashes[p] = hash(top, p);
  fs.writeFileSync(f, JSON.stringify({ top, paths: hashes }));
}

export function readBaseline(id) {
  try {
    return JSON.parse(fs.readFileSync(baselineFile(id), 'utf8'));
  } catch {
    return null;
  }
}

// Paths new since the baseline, or whose content changed since it.
export const changedSince = (base, paths) =>
  paths.filter((p) => !(p in base.paths) || base.paths[p] !== hash(base.top, p));

export const clearBaseline = (id) => fs.rmSync(baselineFile(id), { force: true });
