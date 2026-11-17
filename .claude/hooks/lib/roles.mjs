// The role table (harness C3). Read by guard.mjs, stop.mjs and the orchestrator.
// Paths are repo-relative with forward slashes.

const API_CODE = /^src\/Aries\.Bookings\.(Domain|Services|Persistence|Api)\//;
const API_TESTS = /^tests\/Aries\.Bookings\.(Domain|Services|Api|Architecture)\.Tests\//;
const WEB = /^src\/Aries\.Bookings\.Web\//;
const KIT = /^src\/Aries\.Bookings\.Web\/src\/app\/kit\//;
const KIT_SINK = /^src\/Aries\.Bookings\.Web\/src\/app\/features\/kit-sink\//;
const UI_CHECK = /^tests\/Aries\.Bookings\.Web\.UiCheck\//;
const SPEC_TS = /\.spec\.ts$/;

const webCode = (p) => WEB.test(p) && !KIT.test(p);
const apiBuilderExtras = new Set(['.editorconfig', '.gitignore', 'Dockerfile', '.dockerignore', 'render.yaml']);

export const ROLES = {
  'api-tester': {
    kind: 'producer',
    canWrite: (p) => API_TESTS.test(p) || p.startsWith('tests/postman/') || API_CODE.test(p),
  },
  'web-tester': {
    kind: 'producer',
    canWrite: (p) => webCode(p) || UI_CHECK.test(p) || (KIT.test(p) && SPEC_TS.test(p)), // kit tests: design-system C8
  },
  'api-builder': {
    kind: 'producer',
    canWrite: (p, ctx = {}) =>
      API_CODE.test(p) ||
      apiBuilderExtras.has(p) ||
      p.startsWith('.github/workflows/') ||
      (p === 'README.md' && ctx.node === 'F9'),
  },
  'web-builder': {
    kind: 'producer',
    canWrite: (p) => webCode(p) && !SPEC_TS.test(p),
  },
  reviewer: { kind: 'judge', receipt: 'verdict', canWrite: () => false },
  security: { kind: 'judge', receipt: 'verdict', canWrite: () => false },
  investigator: { kind: 'judge', receipt: 'finding', canWrite: () => false },
  researcher: {
    kind: 'producer',
    canWrite: (p) => p.startsWith('docs/design/research/'),
  },
  'creative-director': {
    kind: 'producer',
    canWrite: (p) => p === 'docs/design/directions.json',
  },
  designer: {
    kind: 'producer',
    canWrite: (p) =>
      (p.startsWith('docs/design/') && !p.startsWith('docs/design/research/') && p !== 'docs/design/directions.json') ||
      KIT.test(p) ||
      KIT_SINK.test(p),
  },
};

// G6: the harness and the inputs no agent may change.
export const HARNESS_PATHS = [
  /^\.claude\/(agents|skills|hooks)\//,
  /^\.claude\/settings[^/]*\.json$/,
  /^\.githooks\//,
  /^CLAUDE\.md$/,
  /^docs\/specs\//,
  /^requirements\.md$/,
];

// G3: what no agent may read.
export const UNREADABLE = [/^docs\/specs(\/|$)/, /^requirements\.md$/];

// G11: protected for every agent. "onMain" entries are protected only when the path exists on main.
export const PROTECTED = [
  /(^|\/)[^/]+\.csproj$/,
  /^Aries\.Bookings\.sln$/,
  /^Directory\.Packages\.props$/,
  /^Directory\.Build\.props$/,
  /^global\.json$/,
  /^BannedSymbols\.txt$/,
  /^src\/Aries\.Bookings\.Web\/package(-lock)?\.json$/,
  /^tests\/ratchet\.rulings\.txt$/,
  /^tests\/rule-counts\.json$/,
  /^scripts\/test-ratchet\.mjs$/,
  /^tests\/Aries\.Bookings\.Web\.UiCheck\/.*-snapshots\//,
];
export const PROTECTED_ON_MAIN = [
  (p) => p.startsWith('tests/Aries.Bookings.Architecture.Tests/'),
  (p) => p.startsWith('src/Aries.Bookings.Persistence/Migrations/') && !p.endsWith('ModelSnapshot.cs'),
];
