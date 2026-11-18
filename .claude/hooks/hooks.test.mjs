// Harness self-test (harness C9): node --test .claude/hooks/hooks.test.mjs
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { spawnSync, execFileSync } from 'node:child_process';
import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import { ROLES } from './lib/roles.mjs';

const HOOKS = path.dirname(new URL(import.meta.url).pathname.replace(/^\/([a-z]:)/i, '$1'));
const REPO = path.resolve(HOOKS, '..', '..');

// A throwaway repo whose main holds one architecture test and one migration.
const FIX = fs.mkdtempSync(path.join(os.tmpdir(), 'aries-hooks-'));
const g = (...a) => execFileSync('git', ['-c', 'user.name=t', '-c', 'user.email=t@example.com', ...a], { cwd: FIX, stdio: 'pipe' }).toString().trim();
g('init', '-q', '-b', 'main');
for (const f of ['tests/Aries.Bookings.Architecture.Tests/LayerTests.cs', 'src/Aries.Bookings.Persistence/Migrations/20261101_Init.cs']) {
  fs.mkdirSync(path.join(FIX, path.dirname(f)), { recursive: true });
  fs.writeFileSync(path.join(FIX, f), '// fixture\n');
}
g('add', '.');
g('commit', '-q', '-m', 'fixture');
const HEAD = g('rev-parse', 'HEAD');

let n = 0;
function run(hook, input) {
  const r = spawnSync(process.execPath, [path.join(HOOKS, hook)], { input: JSON.stringify({ cwd: FIX, ...input }), encoding: 'utf8' });
  return { code: r.status, out: r.stdout, err: r.stderr };
}
const agent = (type, tool, ti) => run('guard.mjs', { agent_id: `a${++n}`, agent_type: type, tool_name: tool, tool_input: ti });
const write = (type, p) => agent(type, 'Write', { file_path: path.join(FIX, p), content: 'x' }).code;
const shell = (type, command) => agent(type, 'Bash', { command }).code;
const main = (tool, ti) => run('guard.mjs', { tool_name: tool, tool_input: ti }).code;
const ALLOW = 0;
const DENY = 2;

const BOOK = 'src/Aries.Bookings.Web/src/app/features/book/book.ts';
const BOOK_SPEC = 'src/Aries.Bookings.Web/src/app/features/book/book.spec.ts';
const KIT = 'src/Aries.Bookings.Web/src/app/kit/button/button.ts';

test('api-builder scope', () => {
  assert.equal(write('api-builder', 'tests/Aries.Bookings.Api.Tests/X.cs'), DENY);
  assert.equal(write('api-builder', 'src/Aries.Bookings.Services/X.cs'), ALLOW);
  assert.equal(write('api-builder', BOOK), DENY);
});
test('web-builder scope', () => {
  assert.equal(write('web-builder', BOOK), ALLOW);
  assert.equal(write('web-builder', 'src/Aries.Bookings.Domain/X.cs'), DENY);
  assert.equal(write('web-builder', BOOK_SPEC), DENY);
  assert.equal(write('web-builder', KIT), DENY);
});
test('api-tester scope', () => {
  assert.equal(write('api-tester', 'tests/Aries.Bookings.Domain.Tests/X.cs'), ALLOW);
  assert.equal(write('api-tester', 'src/Aries.Bookings.Domain/Booking.cs'), ALLOW);
  assert.equal(write('api-tester', 'tests/postman/aries-bookings.postman_collection.json'), ALLOW);
  assert.equal(write('api-tester', BOOK_SPEC), DENY);
});
test('web-tester scope', () => {
  assert.equal(write('web-tester', BOOK_SPEC), ALLOW);
  assert.equal(write('web-tester', 'tests/Aries.Bookings.Web.UiCheck/book.parity.spec.ts'), ALLOW);
  assert.equal(write('web-tester', 'tests/Aries.Bookings.Api.Tests/X.cs'), DENY);
  assert.equal(write('web-tester', KIT), DENY);
  assert.equal(write('web-tester', KIT.replace('.ts', '.spec.ts')), ALLOW);
});
test('design roles scope', () => {
  assert.equal(write('designer', KIT), ALLOW);
  assert.equal(write('designer', 'src/Aries.Bookings.Web/src/app/features/bookings/list.ts'), DENY);
  assert.equal(write('designer', 'docs/design/research/x.md'), DENY);
  assert.equal(write('designer', 'docs/design/directions.json'), DENY);
  assert.equal(write('researcher', 'docs/design/research/x.md'), ALLOW);
  assert.equal(write('researcher', 'docs/design/screens.json'), DENY);
  assert.equal(write('creative-director', 'docs/design/directions.json'), ALLOW);
  assert.equal(write('creative-director', 'docs/design/screens.json'), DENY);
});
test('G11 protected files, every role', () => {
  for (const role of ['api-tester', 'web-tester', 'api-builder', 'web-builder', 'designer', 'researcher', 'creative-director']) {
    for (const p of ['src/Aries.Bookings.Api/Aries.Bookings.Api.csproj', 'Directory.Packages.props', 'global.json', 'BannedSymbols.txt',
      'src/Aries.Bookings.Web/package.json', 'scripts/test-ratchet.mjs', 'tests/Aries.Bookings.Web.UiCheck/book.spec.ts-snapshots/a.png'])
      assert.equal(write(role, p), DENY, `${role} ${p}`);
  }
  assert.equal(write('api-tester', 'tests/Aries.Bookings.Architecture.Tests/LayerTests.cs'), DENY);
  assert.equal(write('api-tester', 'tests/Aries.Bookings.Architecture.Tests/NewTests.cs'), ALLOW);
  assert.equal(write('api-builder', 'src/Aries.Bookings.Persistence/Migrations/20261101_Init.cs'), DENY);
  assert.equal(write('api-builder', 'src/Aries.Bookings.Persistence/Migrations/20261120_Blocks.cs'), ALLOW);
  assert.equal(write('api-builder', 'src/Aries.Bookings.Persistence/Migrations/BookingsDbContextModelSnapshot.cs'), ALLOW);
  assert.equal(shell('api-builder', 'dotnet add src/Aries.Bookings.Api package Foo'), DENY);
  assert.equal(shell('web-builder', 'cd src/Aries.Bookings.Web && npm install lodash'), DENY);
  assert.equal(shell('web-builder', 'npm ci && npm test'), ALLOW);
  assert.equal(main('Write', { file_path: path.join(FIX, 'src/Aries.Bookings.Api/Aries.Bookings.Api.csproj') }), ALLOW);
});
test('judges, unknown roles, G3, G4, G5, G6', () => {
  assert.equal(write('reviewer', 'src/Aries.Bookings.Domain/X.cs'), DENY);
  assert.equal(write('investigator', 'docs/trace/F4/findings/1.json'), DENY);
  for (const old of ['tester', 'builder', 'general-purpose']) assert.equal(write(old, 'src/Aries.Bookings.Domain/X.cs'), DENY);
  assert.equal(agent('api-builder', 'Read', { file_path: path.join(FIX, 'docs/specs/x.spec.md') }).code, DENY);
  assert.equal(agent('api-builder', 'Read', { file_path: path.join(FIX, 'requirements.md') }).code, DENY);
  assert.equal(agent('reviewer', 'Grep', { pattern: 'BOOK-1' }).code, DENY);
  assert.equal(agent('reviewer', 'Grep', { pattern: 'BOOK-1', path: path.join(FIX, 'src') }).code, ALLOW);
  assert.equal(agent('reviewer', 'Read', { file_path: path.join(FIX, 'docs/contracts/architecture.md') }).code, ALLOW);
  assert.equal(shell('api-tester', 'cat docs/specs/testing.spec.md'), DENY);
  assert.equal(shell('api-builder', 'git commit -m x'), DENY);
  assert.equal(shell('api-builder', 'git --no-pager commit -m x'), DENY);
  assert.equal(shell('api-builder', 'git status && git diff --stat && dotnet test'), ALLOW);
  assert.equal(shell('reviewer', 'gh pr list'), DENY);
  assert.equal(write('api-builder', '.claude/hooks/guard.mjs'), DENY);
  assert.equal(write('api-builder', 'CLAUDE.md'), DENY);
  for (const c of ['git push --force', 'git push -f origin main', 'git push origin +main:live', 'git push --force-with-lease',
    'sh -c "git push -f"', 'git commit --no-verify -m x', 'git commit -nm x', 'git -c core.hooksPath=/dev/null commit -m x',
    'git config core.hooksPath x', 'gh pr merge 3'])
    assert.equal(main('Bash', { command: c }), DENY, c);
  for (const c of ['git push origin main:live', 'git push -u origin feature/F2', 'git config core.hooksPath .githooks',
    'git commit -m "fix -nothing here"'])
    assert.equal(main('Bash', { command: c }), ALLOW, c);
});
test('worktree paths behave the same', () => {
  const wt = '.claude/worktrees/F3/';
  assert.equal(write('api-builder', wt + 'src/Aries.Bookings.Services/X.cs'), ALLOW);
  assert.equal(write('api-builder', wt + BOOK), DENY);
  assert.equal(write('web-builder', wt + 'Directory.Packages.props'), DENY);
});

const stop = (type, extra) => run('stop.mjs', { agent_id: `s${process.pid}-${++n}`, agent_type: type, ...extra });
const verdict = (o) => JSON.stringify({ schema_version: 1, agent: 'reviewer', node: 'F4', round: 1, head_sha: HEAD, verdict: 'PASS',
  rules_checked: ['BOOK-1'], rules_missing: [], findings: [], notes: [], ...o });

test('stop: verdicts', () => {
  assert.match(stop('reviewer', { last_assistant_message: 'looks good' }).out, /"block"/);
  assert.match(stop('reviewer', { last_assistant_message: verdict({ head_sha: 'a'.repeat(40) }) }).out, /stale/);
  assert.match(stop('reviewer', { last_assistant_message: verdict({ verdict: 'PASS', rules_missing: ['BOOK-2'] }) }).out, /"block"/);
  const ok = stop('reviewer', { last_assistant_message: verdict({}) });
  assert.equal(ok.out, '');
  assert.ok(fs.existsSync(path.join(FIX, 'docs/trace/F4/verdicts/1-reviewer.json')));
  fs.rmSync(path.join(FIX, 'docs'), { recursive: true, force: true });
});
test('stop: producer outside its scope is blocked', () => {
  fs.mkdirSync(path.join(FIX, 'src/Aries.Bookings.Web'), { recursive: true });
  fs.writeFileSync(path.join(FIX, 'src/Aries.Bookings.Web/x.ts'), 'x');
  assert.match(stop('api-builder', {}).out, /outside its scope/);
  assert.equal(stop('web-builder', {}).out, '');
  fs.rmSync(path.join(FIX, 'src/Aries.Bookings.Web'), { recursive: true, force: true });
});

// Attributed G1 (F2/7): a path dirty before the agent's first tool call and untouched by it is never blamed.
const put = (p, s) => { fs.mkdirSync(path.join(FIX, path.dirname(p)), { recursive: true }); fs.writeFileSync(path.join(FIX, p), s); };
const firstCall = (id, type, p) => run('guard.mjs', { agent_id: id, agent_type: type, tool_name: 'Write', tool_input: { file_path: path.join(FIX, p), content: 'x' } });
const stopAs = (id, type) => run('stop.mjs', { agent_id: id, agent_type: type });
const clean = () => { for (const d of ['src/Aries.Bookings.Web', 'src/Aries.Bookings.Services', 'tests/Aries.Bookings.Api.Tests', 'docker-compose.yml']) fs.rmSync(path.join(FIX, d), { recursive: true, force: true }); };
test('stop G1: pre-existing out-of-scope paths are not the agent\'s (F2-7.1)', () => {
  const id = `b1-${process.pid}`;
  put('docker-compose.yml', 'x'); put('src/Aries.Bookings.Web/x.ts', 'x');
  assert.equal(firstCall(id, 'api-builder', 'src/Aries.Bookings.Services/X.cs').code, ALLOW);
  put('src/Aries.Bookings.Services/X.cs', 'x');
  assert.equal(stopAs(id, 'api-builder').out, '');
  clean();
});
test('stop G1: an agent that changes a pre-existing path is blamed for it (F2-7.2)', () => {
  const id = `b2-${process.pid}`;
  put('src/Aries.Bookings.Web/x.ts', 'x');
  firstCall(id, 'api-builder', 'src/Aries.Bookings.Services/X.cs');
  put('src/Aries.Bookings.Web/x.ts', 'y'); put('tests/Aries.Bookings.Api.Tests/Y.cs', 'y'); put('docker-compose.yml', 'z');
  const out = stopAs(id, 'api-builder').out;
  assert.match(out, /during this run/); assert.match(out, /src\/Aries\.Bookings\.Web\/x\.ts/); assert.match(out, /docker-compose\.yml/);
  assert.match(out, /tests\/Aries\.Bookings\.Api\.Tests\/Y\.cs/);
  stopAs(id, 'api-builder'); stopAs(id, 'api-builder');
  clean();
});
test('roles check --since attributes like the stop hook (F2-7.3)', () => {
  const id = `b3-${process.pid}`;
  put('docker-compose.yml', 'x');
  firstCall(id, 'api-builder', 'src/Aries.Bookings.Services/X.cs');
  const check = (...a) => spawnSync(process.execPath, [path.join(HOOKS, 'lib/roles.mjs'), 'check', 'api-builder', ...a], { cwd: FIX, encoding: 'utf8' });
  const since = check('--since', id);
  assert.equal(since.status, 0, since.stderr); assert.match(since.stdout, /roles check api-builder: ok/);
  const whole = check();
  assert.equal(whole.status, 1); assert.match(whole.stderr, /docker-compose\.yml/); assert.match(whole.stderr, /unattributed/);
  stopAs(id, 'api-builder');
  clean();
});

test('stop and roles check: a modified tracked file keeps its first letter (F1/1)', () => {
  const f = 'docs/design/research/a.md';
  fs.mkdirSync(path.join(FIX, path.dirname(f)), { recursive: true });
  fs.writeFileSync(path.join(FIX, f), 'one\n');
  g('add', f);
  g('commit', '-q', '-m', 'research file');
  fs.writeFileSync(path.join(FIX, f), 'two\n');
  assert.equal(stop('researcher', {}).out, '');
  const check = (role) => spawnSync(process.execPath, [path.join(HOOKS, 'lib/roles.mjs'), 'check', role], { cwd: FIX, encoding: 'utf8' });
  assert.equal(check('researcher').status, 0);
  const r = check('api-builder');
  assert.equal(r.status, 1);
  assert.match(r.stderr, /docs\/design\/research\/a\.md/);
  g('checkout', '-q', '--', f);
});

// Static checks on the harness itself.
const read = (p) => fs.readFileSync(path.join(REPO, p), 'utf8');
const body = (t) => t.replace(/^---\n[\s\S]*?\n---\n/, '');
const lineCount = (t) => t.replace(/\r\n/g, '\n').trimEnd().split('\n').length;

test('settings.json references every hook and each exists', () => {
  const s = read('.claude/settings.json');
  for (const h of ['session-start.mjs', 'guard.mjs', 'stop.mjs']) {
    assert.match(s, new RegExp(h.replace('.', '\\.')));
    assert.ok(fs.existsSync(path.join(HOOKS, h)), h);
  }
});
test('the ten agents exist, match the role table and keep the caps', () => {
  for (const name of Object.keys(ROLES)) {
    const t = read(`.claude/agents/${name}.md`).replace(/\r\n/g, '\n');
    assert.match(t, new RegExp(`^name: ${name}$`, 'm'));
    assert.match(t, /^disallowedTools:.*\bAgent\b.*\bSkill\b|^disallowedTools:.*\bSkill\b.*\bAgent\b/m, name);
    assert.ok(lineCount(body(t)) <= 80, `${name} body over 80 lines`);
    for (const s of (t.match(/^skills:\s*\[(.*)\]/m)?.[1] ?? '').split(',').map((x) => x.trim()).filter(Boolean))
      assert.ok(fs.existsSync(path.join(REPO, '.claude/skills', s, 'SKILL.md')), `${name} loads missing skill ${s}`);
  }
});
test('line caps: CLAUDE.md, skills, hooks', () => {
  assert.ok(lineCount(read('CLAUDE.md')) <= 60, 'CLAUDE.md over 60 lines');
  for (const s of fs.readdirSync(path.join(REPO, '.claude/skills'))) {
    const cap = ['feature', 'design'].includes(s) ? 200 : 150;
    assert.ok(lineCount(body(read(`.claude/skills/${s}/SKILL.md`).replace(/\r\n/g, '\n'))) <= cap, `${s} over ${cap}`);
  }
  const hooks = ['guard.mjs', 'stop.mjs', 'session-start.mjs'].reduce((a, h) => a + lineCount(read(`.claude/hooks/${h}`)), 0);
  assert.ok(hooks <= 350, `hooks are ${hooks} lines`);
});
test('verdict-format carries orchestration C8 schemas byte-identical', () => {
  const spec = read('docs/specs/orchestration.spec.md').replace(/\r\n/g, '\n');
  const c8 = spec.slice(spec.indexOf('### C8.'), spec.indexOf('### C9.'));
  const blocks = [...c8.matchAll(/```json\n([\s\S]*?)```/g)].map((m) => m[1]);
  assert.equal(blocks.length, 2);
  const vf = read('.claude/skills/verdict-format/SKILL.md').replace(/\r\n/g, '\n');
  const rc = read('.claude/skills/root-cause/SKILL.md').replace(/\r\n/g, '\n');
  assert.ok(vf.includes(blocks[0]), 'verdict schema differs');
  assert.ok(rc.includes(blocks[1]), 'finding schema differs in root-cause');
});

// C12 privacy scan (F2/4). Secret-shaped strings are built at run time so this file never trips the scan.
const PW = ['pass', 'word'].join('');
const KEY = ['s', 'k'].join('') + '-' + 'q'.repeat(24);
function scanRepo(files, { commit = true } = {}) {
  const d = fs.mkdtempSync(path.join(os.tmpdir(), 'aries-scan-'));
  const sg = (...a) => execFileSync('git', ['-c', 'user.name=t', '-c', 'user.email=t@example.com', ...a], { cwd: d, stdio: 'pipe' });
  sg('init', '-q', '-b', 'main');
  for (const [f, body] of Object.entries({ '.githooks/pre-commit': read('.githooks/pre-commit'), '.claude/hooks/privacy.txt': read('.claude/hooks/privacy.txt'), ...files })) {
    fs.mkdirSync(path.join(d, path.dirname(f)), { recursive: true });
    fs.writeFileSync(path.join(d, f), body);
  }
  sg('add', '.');
  if (commit) sg('commit', '-q', '-m', 'fixture');
  const scan = (...args) => { const r = spawnSync('sh', ['.githooks/pre-commit', ...args], { cwd: d, encoding: 'utf8' }); return { code: r.status, out: r.stdout + r.stderr }; };
  return { d, sg, scan };
}
test('C12 --all scans the tracked tree (F2-4.1)', () => {
  const { d, scan } = scanRepo({ 'src/Leak.cs': `var k = "${KEY}";\n` });
  const r = scan('--all');
  assert.notEqual(r.code, 0); assert.match(r.out, /src\/Leak\.cs:1/); assert.match(r.out, /sk-/);
  fs.rmSync(d, { recursive: true, force: true });
});
test('C12 staged mode unchanged, unknown argument fails (F2-4.2)', () => {
  const clean = scanRepo({ 'src/Ok.cs': 'var x = 1;\n' });
  assert.equal(clean.scan('--all').code, 0);
  fs.rmSync(clean.d, { recursive: true, force: true });
  const { d, sg, scan } = scanRepo({ 'src/Leak.cs': `var k = "${KEY}";\n` });
  assert.equal(scan().code, 0, 'nothing staged');
  fs.writeFileSync(path.join(d, 'src/New.cs'), `var k = "${KEY}";\n`); sg('add', 'src/New.cs');
  const staged = scan(); assert.notEqual(staged.code, 0); assert.match(staged.out, /src\/New\.cs:1/);
  const bad = scan('--everything'); assert.notEqual(bad.code, 0); assert.match(bad.out, /--everything/);
  fs.rmSync(d, { recursive: true, force: true });
});
const LEAKS = {
  'src/A.cs': `var ${PW} = "abcdefgh";\n`,
  'src/b.json': `{ "${PW[0].toUpperCase() + PW.slice(1)}": "abcdefgh" }\n`,
  'c.yml': `POSTGRES_${PW.toUpperCase()}: abcdefgh\n`,
  'd.txt': `Host=db;${PW[0].toUpperCase() + PW.slice(1)}=abcdefgh\n`,
  'src/E.cs': `new { email = "a@example.org", ${PW} = "abcdefgh" };\n`,
};
test('C12 password forms in code, JSON, YAML and connection strings are caught (F2-4.3)', () => {
  const staged = scanRepo(LEAKS, { commit: false });
  const s = staged.scan(); assert.notEqual(s.code, 0);
  for (const f of Object.keys(LEAKS)) assert.match(s.out, new RegExp(f.replace('.', '\\.') + ':1'));
  staged.sg('commit', '-q', '-m', 'leaks');
  const a = staged.scan('--all'); assert.notEqual(a.code, 0);
  for (const f of Object.keys(LEAKS)) assert.match(a.out, new RegExp(f.replace('.', '\\.') + ':1'));
  fs.rmSync(staged.d, { recursive: true, force: true });
});
test('C12 safe password forms pass (F2-4.4)', () => {
  const P = PW[0].toUpperCase() + PW.slice(1);
  const SAFE = {
    'compose.yml': `      X: Host=db;${P}=\${POSTGRES_${PW.toUpperCase()}}\n`,
    '.env.example': `POSTGRES_${PW.toUpperCase()}=\n`,
    'render.yaml': `      - key: Seed__Demo${P}\n`,
    'src/T.cs': `new { email = user.Email, ${PW} = user.${P} };\n`,
    'src/U.cs': `public string ${P}Hash { get; }\n`,
    'package-lock.json': `        "@inquirer/${PW}": "^5.2.2",\n`,
  };
  const r = scanRepo(SAFE, { commit: false });
  const s = r.scan(); assert.equal(s.code, 0, s.out);
  r.sg('commit', '-q', '-m', 'safe');
  const a = r.scan('--all'); assert.equal(a.code, 0, a.out);
  fs.rmSync(r.d, { recursive: true, force: true });
});

test('trace tool runs in its plain form under the root central packages (F2-6.1)', () => {
  assert.ok(fs.existsSync(path.join(REPO, 'tools/trace/Directory.Packages.props')), 'tools/trace/Directory.Packages.props missing');
  const r = spawnSync('dotnet', ['run', 'tools/trace/trace.cs', '--', 'plan-check'], { cwd: REPO, encoding: 'utf8', timeout: 300000 });
  const out = (r.stdout || '') + (r.stderr || '');
  assert.equal(r.status, 0, out.slice(-600));
  assert.doesNotMatch(out, /NU1008/);
  assert.match(out, /plan-check: OK/);
});

test.after(() => fs.rmSync(FIX, { recursive: true, force: true }));
