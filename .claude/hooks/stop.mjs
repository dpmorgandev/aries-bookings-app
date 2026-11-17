// SubagentStop (harness C8, G1 and G7). Producers: every changed path must be in scope.
// Judges and the investigator: the last message must be a valid verdict or finding (orchestration C8);
// a valid one is written as the receipt. After two blocks the agent may stop (no receipt = a FAIL).
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import { ROLES, HARNESS_PATHS, PROTECTED, PROTECTED_ON_MAIN } from './lib/roles.mjs';
import { git, topLevel, existsOnMain, currentNode, readStdin } from './lib/repo.mjs';

const block = (reason) => {
  process.stdout.write(JSON.stringify({ decision: 'block', reason }));
  process.exit(0);
};

function counterFile(id) {
  return path.join(os.tmpdir(), `aries-stop-${String(id).replace(/[^\w-]/g, '')}.count`);
}
function bump(id) {
  const f = counterFile(id);
  const n = (fs.existsSync(f) ? Number(fs.readFileSync(f, 'utf8')) : 0) + 1;
  fs.writeFileSync(f, String(n));
  return n;
}

function changedPaths(top) {
  const out = git(top, ['status', '--porcelain', '-z', '--untracked-files=all']);
  const parts = out.split('\0').filter(Boolean);
  const paths = [];
  for (let i = 0; i < parts.length; i++) {
    const code = parts[i].slice(0, 2);
    paths.push(parts[i].slice(3));
    if (code.includes('R') || code.includes('C')) paths.push(parts[++i]);
  }
  return paths;
}

function inScope(top, role, rel) {
  if (HARNESS_PATHS.some((r) => r.test(rel)) || PROTECTED.some((r) => r.test(rel))) return false;
  if (PROTECTED_ON_MAIN.some((f) => f(rel)) && existsOnMain(top, rel)) return false;
  return ROLES[role].canWrite(rel, { node: currentNode(top) });
}

function lastMessage(input) {
  if (typeof input.last_assistant_message === 'string') return input.last_assistant_message;
  const t = input.agent_transcript_path || input.transcript_path;
  const lines = fs.readFileSync(t, 'utf8').trim().split('\n').reverse();
  for (const l of lines) {
    const e = JSON.parse(l);
    if (e.type !== 'assistant') continue;
    const c = e.message?.content;
    const text = Array.isArray(c) ? c.filter((x) => x.type === 'text').map((x) => x.text).join('') : c;
    if (text) return text;
  }
  return '';
}

function parseJson(text) {
  const a = text.indexOf('{');
  const b = text.lastIndexOf('}');
  if (a < 0 || b < a) throw new Error('no JSON object in the final message');
  return JSON.parse(text.slice(a, b + 1));
}

const isStr = (v) => typeof v === 'string' && v.length > 0;
const isArr = Array.isArray;
const oneOf = (v, list) => list.includes(v);

function checkVerdict(v, role, head) {
  const e = [];
  if (v.schema_version !== 1) e.push('schema_version must be 1');
  if (v.agent !== role) e.push(`agent must be "${role}"`);
  if (!isStr(v.node)) e.push('node is required');
  if (!Number.isInteger(v.round) || v.round < 1) e.push('round must be an integer ≥ 1');
  if (!/^[0-9a-f]{40}$/.test(v.head_sha || '')) e.push('head_sha must be 40 hex');
  else if (v.head_sha !== head) e.push(`head_sha is stale: HEAD is ${head}`);
  if (!oneOf(v.verdict, ['PASS', 'FAIL'])) e.push('verdict must be PASS or FAIL');
  for (const k of ['rules_checked', 'rules_missing', 'findings', 'notes']) if (!isArr(v[k])) e.push(`${k} must be an array`);
  const prefix = role === 'reviewer' ? 'R' : 'S';
  for (const [i, f] of (isArr(v.findings) ? v.findings : []).entries()) {
    if (!new RegExp(`^${prefix}\\d+$`).test(f.id || '')) e.push(`findings[${i}].id must be ${prefix}<n>`);
    if (!oneOf(f.severity, ['P0', 'P1', 'P2'])) e.push(`findings[${i}].severity must be P0|P1|P2`);
    for (const k of ['rule_id', 'file', 'what', 'why']) if (!isStr(f[k])) e.push(`findings[${i}].${k} is required`);
    if (!Number.isInteger(f.line)) e.push(`findings[${i}].line must be an integer`);
    if (typeof f.what === 'string' && f.what.length > 200) e.push(`findings[${i}].what is over 200 chars`);
  }
  if (isArr(v.findings) && isArr(v.rules_missing)) {
    const pass = !v.findings.some((f) => f.severity === 'P0' || f.severity === 'P1') && v.rules_missing.length === 0;
    if (oneOf(v.verdict, ['PASS', 'FAIL']) && (v.verdict === 'PASS') !== pass)
      e.push('PASS only when there is no P0 or P1 finding and rules_missing is empty');
  }
  return e;
}

function checkFinding(f, top) {
  const e = [];
  if (f.schema_version !== 1) e.push('schema_version must be 1');
  if (!isStr(f.node)) e.push('node is required');
  if (!Number.isInteger(f.k) || f.k < 1) e.push('k must be an integer ≥ 1');
  if (f.id !== `${f.node}/${f.k}`) e.push('id must be "<node>/<k>"');
  if (!isArr(f.rules) || !f.rules.length) e.push('rules must list at least one rule ID');
  if (f.status !== 'open') e.push('the investigator writes status "open"');
  if (!oneOf(f.source, ['gate', 'reviewer', 'security', 'qa', 'david'])) e.push('source must be gate|reviewer|security|qa|david');
  for (const k of ['source_ref', 'what_failed', 'root_cause', 'proposed_fix', 'lesson']) if (!isStr(f[k])) e.push(`${k} is required`);
  if (isStr(f.root_cause) && !/\S+:\d+/.test(f.root_cause)) e.push('root_cause must cite file:line');
  if (!oneOf(f.root_cause_kind, ['code', 'test', 'brief', 'spec', 'requirement', 'harness', 'environment']))
    e.push('root_cause_kind is not one of the seven kinds');
  if (!/^[a-z0-9]+(-[a-z0-9]+)*$/.test(f.root_cause_key || '')) e.push('root_cause_key must be kebab-case');
  if (!oneOf(f.layer, ['domain', 'services', 'persistence', 'api', 'web', 'tests', 'harness', 'docs'])) e.push('layer is not valid');
  for (const k of ['files', 'tags']) if (!isArr(f[k])) e.push(`${k} must be an array`);
  if (!isArr(f.acceptance) || !f.acceptance.length) e.push('acceptance needs at least one item');
  for (const [i, a] of (isArr(f.acceptance) ? f.acceptance : []).entries()) {
    for (const k of ['id', 'rule_id', 'given', 'when', 'then']) if (!isStr(a[k])) e.push(`acceptance[${i}].${k} is required`);
    if (!oneOf(a.effect, ['tightens', 'adds', 'changes'])) e.push(`acceptance[${i}].effect must be tightens|adds|changes`);
    if (typeof a.testable !== 'boolean') e.push(`acceptance[${i}].testable must be true or false`);
    if (a.testable === false && !isStr(a.untestable_reason)) e.push(`acceptance[${i}] needs untestable_reason`);
  }
  if (f.root_cause_kind === 'brief' && !(isStr(f.brief_fix?.prompt_file) && isStr(f.brief_fix?.what_was_missing)))
    e.push('root_cause_kind brief needs brief_fix {prompt_file, what_was_missing}');
  if (oneOf(f.root_cause_kind, ['spec', 'requirement']) && !(isStr(f.spec_fix?.file) && isStr(f.spec_fix?.quote) && isStr(f.spec_fix?.new_wording)))
    e.push('root_cause_kind spec|requirement needs spec_fix {file, quote, new_wording}');
  if (isStr(f.node) && Number.isInteger(f.k)) {
    const dir = path.join(top, 'docs', 'trace', f.node, 'findings');
    if (fs.existsSync(path.join(dir, `${f.k}.json`))) e.push(`finding ${f.id} already exists; use the next k`);
    const earlier = fs.existsSync(dir) ? fs.readdirSync(dir).filter((n) => n.endsWith('.json')) : [];
    const repeat = earlier.some((n) => JSON.parse(fs.readFileSync(path.join(dir, n), 'utf8')).root_cause_key === f.root_cause_key);
    if (repeat && !isStr(f.different_approach)) e.push('a repeat root_cause_key needs different_approach (why the last fix failed)');
  }
  return e;
}

function writeReceipt(top, rel, obj) {
  const file = path.join(top, rel);
  fs.mkdirSync(path.dirname(file), { recursive: true });
  fs.writeFileSync(file, JSON.stringify(obj, null, 2) + '\n');
}

function run(input) {
  const role = input.agent_type;
  const spec = ROLES[role];
  if (!spec) return;
  const top = topLevel(input.cwd || process.cwd());

  if (spec.kind === 'producer') {
    const bad = changedPaths(top).filter((p) => !p.startsWith('docs/trace/') && !inScope(top, role, p));
    if (bad.length) return `G1: ${role} changed files outside its scope; revert them: ${bad.join(', ')}`;
    return;
  }
  let obj;
  try {
    obj = parseJson(lastMessage(input));
  } catch (e) {
    return `G7: the final message must be one JSON ${spec.receipt} (${e.message}). Restate the COMPLETE JSON.`;
  }
  if (spec.receipt === 'verdict') {
    const errs = checkVerdict(obj, role, git(top, ['rev-parse', 'HEAD']));
    if (errs.length) return `G7: invalid verdict: ${errs.join('; ')}. Restate the COMPLETE JSON.`;
    writeReceipt(top, `docs/trace/${obj.node}/verdicts/${obj.round}-${role}.json`, obj);
  } else {
    const errs = checkFinding(obj, top);
    if (errs.length) return `G7: invalid finding: ${errs.join('; ')}. Restate the COMPLETE JSON.`;
    writeReceipt(top, `docs/trace/${obj.node}/findings/${obj.k}.json`, obj);
  }
}

let input;
try {
  input = await readStdin();
} catch {
  process.exit(0);
}
let reason;
try {
  reason = run(input);
} catch (e) {
  reason = `stop: failed closed (${e.message.split('\n')[0]})`;
}
if (reason) {
  if (bump(input.agent_id) > 2) process.exit(0);
  block(reason);
}
fs.rmSync(counterFile(input.agent_id), { force: true });
process.exit(0);
