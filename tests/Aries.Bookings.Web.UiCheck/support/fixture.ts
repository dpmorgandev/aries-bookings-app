import fs from 'node:fs';
import path from 'node:path';

// The design fixture (docs/design/fixture, screens C4) and the signed screens, read from disk. Tests read docs/;
// src/ never does (screens C10). API shapes are api-contract C9's, made from seed rows.

export const REPO = path.resolve(__dirname, '..', '..', '..');

const readJson = <T>(...parts: string[]): T => JSON.parse(fs.readFileSync(path.join(REPO, ...parts), 'utf8')) as T;

export interface SeedUser { id: string; name: string; email: string; role: 'Admin' | 'Member'; flags: string[]; isActive: boolean }
export interface SeedResource {
  id: string; typeCode: string; name: string; location: string; floor: string | null; description: string;
  seats: number; features: string[]; plate: string | null; isRetired: boolean;
}
export interface SeedBooking {
  id: string; kind: 'Booking' | 'Block'; resourceId: string; start: string; end: string; status: string;
  forUserId: string; madeByUserId: string; attendees: number; title: string; reason: string | null; createdAt: string;
  cancelledAt: string | null; cancelledByUserId: string | null; cancellationReason: string | null; catering: unknown;
}
export interface Seed {
  now: string;
  users: SeedUser[];
  resources: SeedResource[];
  cateringItems: { id: string; name: string; description: string; isRetired: boolean }[];
  bookings: SeedBooking[];
  [collection: string]: unknown;
}

export const seed = readJson<Seed>('docs', 'design', 'fixture', 'seed.json');

/** The design "now" (Mon 23/11/2026 10:00 London); the app under test runs with `Clock:FixedNow` at the same instant. */
export const DESIGN_NOW = seed.now;

export const variant = <T = Record<string, unknown>>(name: string): T => readJson<T>('docs', 'design', 'fixture', 'variants', `${name}.json`);

/** `Priya Shah` → `priya-shah`, the key screen.json's fixture sources use (`seed.users[priya-shah].name`). */
export const slug = (text: string) => text.toLowerCase().replace(/[^a-z0-9]+/g, '-').replace(/^-|-$/g, '');

export function seedRow<T extends { name: string }>(collection: string, key: string): T {
  const rows = seed[collection];
  if (!Array.isArray(rows)) throw new Error(`seed.json has no collection ${collection}`);
  const row = (rows as T[]).find((r) => slug(r.name) === key);
  if (!row) throw new Error(`seed.json ${collection} has no row ${key}`);
  return row;
}

export const user = (key: string) => seedRow<SeedUser>('users', key);
export const resource = (key: string) => seedRow<SeedResource>('resources', key);

// --- api-contract C9 shapes from seed rows -------------------------------------------------------------------------

export const apiUser = (u: SeedUser) => ({
  id: u.id, name: u.name, email: u.email, role: u.role, isDriver: u.flags.includes('driver'), active: u.isActive,
});

export const apiResource = (r: SeedResource) => ({
  id: r.id, name: r.name, type: r.typeCode, location: r.location, description: r.description, seats: r.seats,
  features: r.typeCode === 'Room' ? r.features : null, plate: r.typeCode === 'Car' ? r.plate : null, retired: r.isRetired,
});

const person = (id: string | null) => {
  if (!id) return null;
  const u = seed.users.find((x) => x.id === id);
  return u ? { id: u.id, name: u.name } : null;
};

const statusOf = (s: string) => (s === 'Confirmed' ? 'Active' : s === 'Pending' ? 'Pending' : 'Cancelled');

export const apiBooking = (b: SeedBooking) => {
  const r = seed.resources.find((x) => x.id === b.resourceId);
  if (!r) throw new Error(`seed booking ${b.id} names no seed resource`);
  return {
    id: b.id, kind: b.kind, status: statusOf(b.status),
    resource: { id: r.id, name: r.name, type: r.typeCode, seats: r.seats, plate: r.plate },
    start: b.start, end: b.end, attendees: b.attendees, title: b.title, catering: null,
    bookedFor: person(b.forUserId), bookedBy: person(b.madeByUserId),
    cancelledAt: b.cancelledAt, cancelledBy: person(b.cancelledByUserId), cancelReason: b.cancellationReason, createdAt: b.createdAt,
  };
};

/** The seed's future bookings of one resource that still hold (what retiring it affects, RES-2). "Future" is "starts
 * strictly after the API's now" (DESIGN_NOW, the app's Clock:FixedNow), the bound of `affectedBookings` and of the
 * preview's `startsAfterNow=true` (F4/10). */
export const futureBookingsOf = (resourceId: string) =>
  seed.bookings
    .filter((b) => b.resourceId === resourceId && b.kind === 'Booking' && b.start > DESIGN_NOW &&(b.status === 'Confirmed' || b.status === 'Pending'))
    .sort((a, b) => a.start.localeCompare(b.start))
    .map(apiBooking);

export const page = <T>(items: T[]) => ({ items, page: 1, pageSize: 25, totalCount: items.length });

// --- the signed screens (screens C7) --------------------------------------------------------------------------------

export interface ScreenRegion { id: string; dataReq: string[]; components: string[]; states: string[] }
export interface FixtureField { state: string; region: string; text: string; source: string }
export interface ScreenJson { id: string; route: string; roles: string[]; states: string[]; regions: ScreenRegion[]; fixtureFields: FixtureField[] }

export const screenJson = (id: string) => readJson<ScreenJson>('docs', 'design', 'screens', id, 'screen.json');

/** The signed page of one state, as bytes (parity compares the built page with it). */
export const signedPage = (id: string, state: string) =>
  fs.readFileSync(path.join(REPO, 'docs', 'design', 'screens', id, `${state}.html`), 'utf8');

// --- the web app's own source (web-architecture C4.3 checks) ----------------------------------------------------------

/** Every TypeScript source file of the web app under src/Aries.Bookings.Web/src/app, specs left out, as `{ file, text }`
 * with `file` relative to that folder and `/`-separated (`features/bookings/find/open-hours.ts`). Read from disk. */
export function webAppSources(): { file: string; text: string }[] {
  const root = path.join(REPO, 'src', 'Aries.Bookings.Web', 'src', 'app');
  const found: { file: string; text: string }[] = [];
  const walk = (dir: string, rel: string) => {
    for (const entry of fs.readdirSync(dir, { withFileTypes: true })) {
      const at = rel ? `${rel}/${entry.name}` : entry.name;
      if (entry.isDirectory()) walk(path.join(dir, entry.name), at);
      else if (entry.name.endsWith('.ts') && !entry.name.endsWith('.spec.ts')) {
        found.push({ file: at, text: fs.readFileSync(path.join(dir, entry.name), 'utf8') });
      }
    }
  };
  walk(root, '');
  return found;
}

/** e2e C1: the regions in scope for a screen are the `regions_in_scope` of every DAG node that is done or in progress
 * and lists the screen, limited to that screen's own regions. A later node that adds regions extends the set. */
export function regionsInScope(screenId: string): string[] {
  const dag = fs.readFileSync(path.join(REPO, 'docs', 'plans', 'build.dag.yaml'), 'utf8');
  const own = new Set(screenJson(screenId).regions.map((r) => r.id));
  const list = (block: string, key: string) => {
    const m = block.match(new RegExp(`^\\s+${key}:\\s*\\[([^\\]]*)\\]`, 'm'));
    return m ? m[1].split(',').map((s) => s.trim()).filter(Boolean) : [];
  };
  const inScope = new Set<string>();
  for (const block of dag.split(/^- id: /m).slice(1)) {
    const status = (block.match(/^\s+status:\s*(\S+)/m) ?? [])[1];
    if (status !== 'done' && status !== 'in_progress') continue;
    if (!list(block, 'screens').includes(screenId)) continue;
    for (const r of list(block, 'regions_in_scope')) if (own.has(r)) inScope.add(r);
  }
  return [...inScope];
}
