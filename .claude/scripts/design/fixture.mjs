// The design fixture (screens C4), written in F1 stage 1b. Plain Node, no packages.
// node .claude/scripts/design/fixture.mjs  → docs/design/fixture/{seed,derived}.json and variants/*.json
// Exits 1 with one line per problem if the fixture breaks a C4 check. Deterministic: the same files every run.
import fs from 'node:fs';
import path from 'node:path';
import { execFileSync } from 'node:child_process';

const ROOT = execFileSync('git', ['rev-parse', '--show-toplevel'], { encoding: 'utf8' }).trim();
const OUT = path.join(ROOT, 'docs', 'design', 'fixture');
const NOW = new Date('2026-11-23T10:00:00Z'); // design "now": Mon 23/11/2026 10:00 Europe/London
const TZ = 'Europe/London';
const MIN = 60_000;
const problems = [];
const problem = (m) => problems.push(m);

// ---------- random (fixed seed; a design estimate, not the C# Random sequence) ----------
function mulberry32(a) {
  return () => {
    a |= 0; a = (a + 0x6d2b79f5) | 0;
    let t = Math.imul(a ^ (a >>> 15), 1 | a);
    t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t;
    return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
  };
}
const rnd = mulberry32(20261123);
const pick = (xs) => xs[Math.floor(rnd() * xs.length)];
const weighted = (pairs) => {
  const total = pairs.reduce((s, [, w]) => s + w, 0);
  let r = rnd() * total;
  for (const [v, w] of pairs) if ((r -= w) < 0) return v;
  return pairs[pairs.length - 1][0];
};

// ---------- time in Europe/London ----------
const partsFmt = new Intl.DateTimeFormat('en-GB', {
  timeZone: TZ, year: 'numeric', month: '2-digit', day: '2-digit', hour: '2-digit', minute: '2-digit', hourCycle: 'h23',
  weekday: 'short',
});
function londonParts(d) {
  const p = Object.fromEntries(partsFmt.formatToParts(d).map((x) => [x.type, x.value]));
  return { y: +p.year, m: +p.month, d: +p.day, hh: +p.hour, mm: +p.minute, wd: p.weekday };
}
function offsetMin(d) {
  const p = londonParts(d);
  return (Date.UTC(p.y, p.m - 1, p.d, p.hh, p.mm) - Math.floor(d.getTime() / MIN) * MIN) / MIN;
}
function localToUtc(y, m, d, hh = 0, mm = 0) {
  const guess = new Date(Date.UTC(y, m - 1, d, hh, mm));
  let t = new Date(guess.getTime() - offsetMin(guess) * MIN);
  t = new Date(guess.getTime() - offsetMin(t) * MIN);
  return t;
}
const iso = (d) => d.toISOString().replace('.000Z', 'Z');
const pad = (n) => String(n).padStart(2, '0');
const dateDisplay = (d) => { const p = londonParts(d); return `${pad(p.d)}/${pad(p.m)}/${p.y}`; };
const timeDisplay = (d) => { const p = londonParts(d); return `${pad(p.hh)}:${pad(p.mm)}`; };
const isoWeekday = (d) => ({ Mon: 1, Tue: 2, Wed: 3, Thu: 4, Fri: 5, Sat: 6, Sun: 7 })[londonParts(d).wd];
const addMin = (d, n) => new Date(d.getTime() + n * MIN);
const onGrid = (d) => d.getTime() % (15 * MIN) === 0;
// Local calendar days from (y,m,d) for n days.
function* days(y, m, d, n) {
  for (let i = 0; i < n; i++) {
    const t = new Date(Date.UTC(y, m - 1, d + i));
    yield { y: t.getUTCFullYear(), m: t.getUTCMonth() + 1, d: t.getUTCDate(), wd: ((t.getUTCDay() + 6) % 7) + 1 };
  }
}
const display = (d) => (d ? { date: dateDisplay(d), time: timeDisplay(d) } : null);

// ---------- ids ----------
const uid = (kind, n) => `00000000-0000-4000-8000-${kind}${String(n).padStart(11, '0')}`;

// ---------- the named C10 rows ----------
const USERS = [
  ['Priya Shah', 'Admin', ['demo'], true],
  ['Sam Okafor', 'Member', ['driver', 'demo'], true],
  ['Maya Chen', 'Member', ['driver'], true],
  ['Jordan Lee', 'Member', [], true],
  ['Tom Hughes', 'Member', [], true],
  ['Aisha Rahman', 'Member', [], true],
  ['Ben Carter', 'Member', [], true],
  ['Lucy Evans', 'Member', [], false],
].map(([name, role, flags, isActive], i) => ({
  id: uid(1, i + 1), name, email: `${name.split(' ')[0].toLowerCase()}.${name.split(' ')[1].toLowerCase()}@example.com`,
  role, flags, isActive,
}));
const user = Object.fromEntries(USERS.map((u) => [u.name.split(' ')[0], u]));

const ROOMS = [
  ['Board Room', 'L5', 12, ['Screen', 'VideoConference', 'Whiteboard']],
  ['Thames', 'L4', 8, ['Screen', 'VideoConference']],
  ['Kew', 'L4', 6, ['Screen', 'Whiteboard']],
  ['Hampstead', 'L3', 4, ['Screen']],
  ['Focus Pod 1', 'L3', 2, []],
  ['Focus Pod 2', 'L3', 2, []],
];
const CARS = [['Pool Car 1', 5, 'AR24 BKA'], ['Pool Car 2', 5, 'AR24 BKB'], ['Van', 3, 'AR73 VAN']];
let rn = 0;
const RESOURCES = [
  ...ROOMS.map(([name, floor, seats, features]) => ({
    id: uid(2, ++rn), typeCode: 'Room', name, location: 'London office', floor, description: `${floor}, ${seats} seats`,
    seats, features, plate: null, isRetired: false, retiredAt: null,
  })),
  ...CARS.map(([name, seats, plate]) => ({
    id: uid(2, ++rn), typeCode: 'Car', name, location: 'London office', floor: null, description: `${seats} seats`,
    seats, features: [], plate, isRetired: false, retiredAt: null,
  })),
];
const res = Object.fromEntries(RESOURCES.map((r) => [r.name, r]));
const ITEMS = ['Coffee and tea', 'Breakfast pastries', 'Sandwich platter', 'Fruit bowl', 'Vegan lunch box'].map(
  (name, i) => ({ id: uid(3, i + 1), name, description: name, isRetired: false }),
);

let cn = 0;
const con = (scope, kind, values) => ({
  id: uid(5, ++cn), resourceTypeCode: scope.type ?? null, resourceId: scope.resource ?? null, kind, ...values,
});
const CONSTRAINTS = [
  con({ type: 'Room' }, 'MaxDuration', { minutes: 240 }),
  con({ type: 'Room' }, 'Horizon', { days: 60 }),
  con({ type: 'Room' }, 'AvailabilityWindow', { windowDays: [1, 2, 3, 4, 5], windowOpens: '08:00', windowCloses: '19:00' }),
  con({ type: 'Car' }, 'MaxDuration', { minutes: 4320 }),
  con({ type: 'Car' }, 'Horizon', { days: 60 }),
  con({ type: 'Car' }, 'WhoMayBook', { allowedRoles: null, requiredFlag: 'driver' }),
  con({ type: 'Car' }, 'Buffer', { minutes: 30 }),
  con({ type: 'Car' }, 'Quota', { count: 2 }),
  con({ type: 'Catering' }, 'MinNotice', { minutes: 1440 }),
  con({ resource: res['Focus Pod 1'].id }, 'MaxDuration', { minutes: 120 }),
  con({ resource: res['Focus Pod 2'].id }, 'MaxDuration', { minutes: 120 }),
  { ...con({ resource: res['Board Room'].id }, 'RequiresApproval', {}), ifShips: 'CON-9' },
];

// Effective constraints for a resource (data-model C3): its own row per kind, else its type's.
function effective(r) {
  const out = {};
  for (const c of CONSTRAINTS) if (c.resourceTypeCode === r.typeCode && !c.resourceId) out[c.kind] = c;
  for (const c of CONSTRAINTS) if (c.resourceId === r.id) out[c.kind] = c;
  return out;
}
const hoursText = (min) => (min % 1440 === 0 && min >= 1440 ? `${min / 1440} days` : min % 60 === 0 ? `${min / 60} h` : `${min} min`);
const DAYNAMES = ['', 'Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun'];
function windowText(c) {
  const ds = c.windowDays;
  const run = ds.length > 1 && ds.every((d, i) => i === 0 || d === ds[i - 1] + 1);
  return `${run ? `${DAYNAMES[ds[0]]}–${DAYNAMES[ds.at(-1)]}` : ds.map((d) => DAYNAMES[d]).join(', ')} ${c.windowOpens}–${c.windowCloses}`;
}
// CON-10 rule text in the API's RuleText form (api-contract C8.5); a design estimate of the server's wording.
function rulesFor(r, forUser) {
  const e = effective(r);
  const rules = [];
  if (e.MaxDuration) rules.push({ ruleId: 'CON-1', text: `Max ${hoursText(e.MaxDuration.minutes)}` });
  if (r.typeCode === 'Room') rules.push({ ruleId: 'CON-2', text: 'Catering: order 24 h ahead' });
  if (e.Horizon) rules.push({ ruleId: 'CON-3', text: `Book up to ${e.Horizon.days} days ahead` });
  if (e.AvailabilityWindow) rules.push({ ruleId: 'CON-4', text: windowText(e.AvailabilityWindow) });
  if (r.seats) rules.push({ ruleId: 'CON-5', text: `Up to ${r.seats} people` });
  if (e.WhoMayBook && (!forUser || !forUser.flags.includes(e.WhoMayBook.requiredFlag) || true))
    rules.push({ ruleId: 'CON-6', text: 'Drivers only' });
  if (e.Buffer) rules.push({ ruleId: 'CON-7', text: `${e.Buffer.minutes} min turnaround` });
  if (e.Quota) rules.push({ ruleId: 'CON-8', text: `Up to ${e.Quota.count} future car bookings each` });
  if (e.RequiresApproval) rules.push({ ruleId: 'CON-9', text: 'Needs an admin’s approval' });
  return rules;
}

// ---------- bookings ----------
let bn = 0;
let on = 0;
const BOOKINGS = [];
function addBooking(b) {
  const r = RESOURCES.find((x) => x.id === b.resourceId);
  const buffer = b.kind === 'Block' ? 0 : effective(r).Buffer?.minutes ?? 0;
  const row = {
    id: uid(4, ++bn), kind: b.kind ?? 'Booking', resourceId: r.id, start: b.start, end: b.end, bufferMinutes: buffer,
    occupiedUntil: addMin(b.end, buffer), status: b.status ?? 'Confirmed',
    forUserId: b.kind === 'Block' ? null : b.forUserId, madeByUserId: b.madeByUserId ?? b.forUserId,
    attendees: b.kind === 'Block' ? null : b.attendees, seatsAtBooking: b.kind === 'Block' ? null : r.seats,
    title: b.title ?? null, reason: b.reason ?? null, createdAt: b.createdAt,
    cancelledAt: null, cancelledByUserId: null, cancellationReason: null, decidedAt: null, decidedByUserId: null,
    checkedInAt: null, catering: [], channel: b.channel ?? 'System', assistantMessageId: b.assistantMessageId ?? null,
  };
  if (b.catering) row.catering.push({ id: uid(6, ++on), cateringItemId: b.catering.itemId, headcount: b.catering.headcount, notes: b.catering.notes ?? null, status: 'Active', createdAt: b.createdAt, cancelledAt: null });
  BOOKINGS.push(row);
  return row;
}
const active = (b) => b.status === 'Pending' || b.status === 'Confirmed';
const overlaps = (a0, a1, b0, b1) => a0 < b1 && b0 < a1;
function free(resourceId, start, end, ignoreId) {
  const r = RESOURCES.find((x) => x.id === resourceId);
  const until = addMin(end, effective(r).Buffer?.minutes ?? 0);
  return !BOOKINGS.some((b) => b.id !== ignoreId && b.resourceId === resourceId && active(b) && overlaps(start, until, b.start, b.occupiedUntil));
}

const TITLES = ['Team stand-up', 'Client call', '1:1', 'Sprint planning', 'Interview', 'Design review', 'Workshop', 'Budget review', 'Supplier meeting', 'Retrospective'];
const BOOKERS = ['Priya', 'Sam', 'Maya', 'Jordan', 'Tom', 'Aisha', 'Ben', 'Lucy'];
const ROOM_TARGET = { 'Board Room': 0.55, Thames: 0.45, Kew: 0.35, Hampstead: 0.1, 'Focus Pod 1': 0.7, 'Focus Pod 2': 0.7 };
const ROOM_ATTENDEES = { 'Board Room': [2, 4], Thames: [3, 8], Kew: [2, 6], Hampstead: [2, 4], 'Focus Pod 1': [1, 2], 'Focus Pod 2': [1, 2] };
const HOUR_WEIGHT = [[8, 1], [9, 3], [10, 8], [11, 8], [12, 3], [13, 3], [14, 8], [15, 8], [16, 3], [17, 2], [18, 1]];
const LUCY_DEACTIVATED = localToUtc(2026, 11, 2, 11, 0); // Mon 02/11/2026
const between = (lo, hi) => lo + Math.floor(rnd() * (hi - lo + 1));

// Past: the 8 full weeks before "now" (Mon 28/09/2026 – Sun 22/11/2026).
for (const day of days(2026, 9, 28, 56)) {
  if (day.wd > 5) continue;
  for (const [name, target] of Object.entries(ROOM_TARGET)) {
    const r = res[name];
    const maxMin = effective(r).MaxDuration.minutes;
    const durations = [60, 90, 120, 120, 120, 180, 240, 240, 240].filter((m) => m <= maxMin);
    const goal = target * 660 * (0.7 + rnd() * 0.6);
    let booked = 0;
    for (let tries = 0; booked < goal && tries < 200; tries++) {
      const hh = weighted(HOUR_WEIGHT);
      const mm = pick([0, 15, 30, 45]);
      const dur = pick(durations);
      const start = localToUtc(day.y, day.m, day.d, hh, mm);
      const end = addMin(start, dur);
      const close = localToUtc(day.y, day.m, day.d, 19, 0);
      if (end > close || booked + dur > goal * 1.15 || !free(r.id, start, end)) continue;
      let who = user[pick(BOOKERS)];
      if (who.name === 'Lucy Evans' && start >= LUCY_DEACTIVATED) who = user.Tom;
      const [lo, hi] = ROOM_ATTENDEES[name];
      const attendees = between(lo, hi);
      const createdAt = addMin(start, -60 * 24 * between(1, 6));
      const catering = name !== 'Focus Pod 1' && name !== 'Focus Pod 2' && rnd() < 0.15
        ? { itemId: pick(ITEMS).id, headcount: attendees } : null;
      addBooking({ resourceId: r.id, start, end, forUserId: who.id, attendees, title: pick(TITLES), createdAt, catering });
      booked += dur;
    }
  }
}
// Cars: 1–3 trips a week each for the pool cars, the van about once a month. Drivers only (CON-6).
for (let w = 0; w < 8; w++) {
  for (const [name, trips] of [['Pool Car 1', between(1, 3)], ['Pool Car 2', between(1, 3)], ['Van', w % 4 === 1 ? 1 : 0]]) {
    const r = res[name];
    for (let t = 0, tries = 0; t < trips && tries < 30; tries++) {
      const day = [...days(2026, 9, 28 + w * 7, 5)][between(0, 4)];
      const start = localToUtc(day.y, day.m, day.d, between(8, 12), pick([0, 15, 30, 45]));
      const end = addMin(start, 60 * between(2, 8));
      if (!free(r.id, start, end)) continue;
      const who = pick([user.Sam, user.Maya]);
      addBooking({ resourceId: r.id, start, end, forUserId: who.id, attendees: between(1, r.seats), title: pick(['Site visit', 'Client visit', 'Supplier run', 'Airport pick-up']), createdAt: addMin(start, -60 * 24 * between(1, 5)) });
      t++;
    }
  }
}
// About 10% of past bookings cancelled with C10's reasons; one cancelled by Priya for someone else.
const past = BOOKINGS.filter((b) => b.start < NOW);
const REASONS = ['Meeting moved online', 'Client postponed'];
let priyaDone = false;
for (const b of past) {
  if (rnd() >= 0.1) continue;
  b.status = 'Cancelled';
  b.cancelledAt = addMin(b.start, -60 * between(2, 20));
  b.cancellationReason = pick(REASONS);
  b.cancelledByUserId = b.forUserId;
  if (!priyaDone && b.forUserId !== user.Priya.id) {
    b.cancelledByUserId = user.Priya.id;
    priyaDone = true;
  }
  for (const o of b.catering) { o.status = 'Cancelled'; o.cancelledAt = b.cancelledAt; }
}
// Two past room bookings released (BOOK-7, a COULD): not checked in within 15 min.
for (const b of past.filter((x) => x.status === 'Confirmed' && x.resourceId === res.Thames.id).slice(-2)) {
  b.status = 'Released';
  b.cancelledAt = addMin(b.start, 15);
}

// Future: about 20 bookings over the next 2 weeks, with the named ones.
const MESSAGES = [];
const at = (y, m, d, hh, mm = 0) => localToUtc(y, m, d, hh, mm);
const LONG_TITLE = 'Quarterly planning and cross-team dependency review with the London, Manchester and Edinburgh delivery leads';
const thamesDemo = addBooking({ resourceId: res.Thames.id, start: at(2026, 11, 24, 14), end: at(2026, 11, 24, 15), forUserId: user.Maya.id, attendees: 5, title: 'Client call', createdAt: at(2026, 11, 20, 9) });
const kewBlock = addBooking({ kind: 'Block', resourceId: res.Kew.id, start: at(2026, 11, 30, 8), end: at(2026, 12, 2, 19), madeByUserId: user.Priya.id, reason: 'Refit: new screen', createdAt: at(2026, 11, 16, 9) });
MESSAGES.push({ id: uid(7, 1), userId: user.Sam.id, conversationId: uid(7, 100), text: 'Book Hampstead for me and Ben on Wednesday at 9 for an hour', createdAt: iso(at(2026, 11, 23, 9, 12)) });
const viaAssistant = addBooking({ resourceId: res.Hampstead.id, start: at(2026, 11, 25, 9), end: at(2026, 11, 25, 10), forUserId: user.Sam.id, attendees: 2, title: '1:1', createdAt: at(2026, 11, 23, 9, 13), channel: 'Assistant', assistantMessageId: uid(7, 1) });
const onBehalf = addBooking({ resourceId: res['Board Room'].id, start: at(2026, 12, 3, 10), end: at(2026, 12, 3, 12), forUserId: user.Jordan.id, madeByUserId: user.Priya.id, attendees: 10, title: 'Board meeting', createdAt: at(2026, 11, 23, 9, 30), channel: 'Ui', catering: { itemId: ITEMS[2].id, headcount: 10 } });
const pending = addBooking({ resourceId: res['Board Room'].id, start: at(2026, 11, 26, 14), end: at(2026, 11, 26, 16), forUserId: user.Aisha.id, attendees: 9, title: 'Design review', createdAt: at(2026, 11, 22, 16), status: 'Pending' });
const longOne = addBooking({ resourceId: res['Board Room'].id, start: at(2026, 11, 27, 9), end: at(2026, 11, 27, 12, 30), forUserId: user.Tom.id, attendees: 11, title: LONG_TITLE, createdAt: at(2026, 11, 19, 15) });
const fill = [
  ['Thames', 2026, 11, 24, 10, 60, 'Jordan', 4], ['Kew', 2026, 11, 24, 11, 90, 'Ben', 5], ['Focus Pod 1', 2026, 11, 24, 9, 120, 'Tom', 1],
  ['Board Room', 2026, 11, 24, 13, 180, 'Priya', 3], ['Focus Pod 2', 2026, 11, 25, 14, 60, 'Aisha', 2], ['Thames', 2026, 11, 25, 15, 120, 'Ben', 6],
  ['Kew', 2026, 11, 26, 10, 60, 'Jordan', 4], ['Hampstead', 2026, 11, 27, 14, 60, 'Tom', 3], ['Thames', 2026, 11, 30, 10, 240, 'Aisha', 7],
  ['Focus Pod 1', 2026, 12, 1, 11, 60, 'Sam', 2], ['Board Room', 2026, 12, 2, 14, 60, 'Ben', 2], ['Thames', 2026, 12, 3, 14, 60, 'Maya', 5],
  ['Focus Pod 2', 2026, 12, 4, 9, 90, 'Jordan', 1], ['Pool Car 1', 2026, 11, 25, 9, 360, 'Sam', 2], ['Pool Car 2', 2026, 11, 26, 8, 240, 'Maya', 3],
];
for (const [name, y, m, d, hh, dur, who, n] of fill) {
  const start = at(y, m, d, hh);
  addBooking({ resourceId: res[name].id, start, end: addMin(start, dur), forUserId: user[who].id, attendees: n, title: pick(TITLES), createdAt: addMin(NOW, -60 * 24 * between(1, 6)) });
}
// W1 review R10 (F1 screens): one of Sam's bookings starts 15 min after "now", so check-in (BOOK-7) is open.
// Appended after every rnd() draw, so no earlier row or id changes.
const checkInSoon = addBooking({ resourceId: res['Focus Pod 1'].id, start: at(2026, 11, 23, 10, 15), end: at(2026, 11, 23, 11, 15), forUserId: user.Sam.id, attendees: 1, title: 'Interview prep', createdAt: at(2026, 11, 20, 16) });

// ---------- activity entries (AUDIT-1, C8) ----------
const AUDIT = [];
const entry = (e) => AUDIT.push({ id: 0, assistantMessageId: null, onBehalfOfUserId: null, reason: null, ...e });
for (const b of BOOKINGS) {
  const kind = b.kind === 'Block' ? 'Block' : 'Booking';
  entry({
    occurredAt: b.createdAt, actorUserId: b.madeByUserId, onBehalfOfUserId: b.madeByUserId !== b.forUserId && b.forUserId ? b.forUserId : null,
    channel: b.channel, action: `${kind.toLowerCase()}.created`, entityType: kind, entityId: b.id, resourceId: b.resourceId,
    changes: { start: { before: null, after: iso(b.start) }, end: { before: null, after: iso(b.end) }, status: { before: null, after: b.status === 'Pending' ? 'Pending' : 'Confirmed' } },
    reason: b.channel === 'System' ? 'Seeded demo data' : b.reason, assistantMessageId: b.assistantMessageId,
  });
  for (const o of b.catering)
    entry({ occurredAt: o.createdAt, actorUserId: b.madeByUserId, channel: b.channel, action: 'catering.ordered', entityType: 'CateringOrder', entityId: o.id, resourceId: b.resourceId, changes: { headcount: { before: null, after: String(o.headcount) } }, reason: b.channel === 'System' ? 'Seeded demo data' : null });
  if (b.status === 'Cancelled')
    entry({ occurredAt: b.cancelledAt, actorUserId: b.cancelledByUserId, onBehalfOfUserId: b.cancelledByUserId !== b.forUserId ? b.forUserId : null, channel: 'System', action: 'booking.cancelled', entityType: 'Booking', entityId: b.id, resourceId: b.resourceId, changes: { status: { before: 'Confirmed', after: 'Cancelled' } }, reason: b.cancellationReason });
  if (b.status === 'Released')
    entry({ occurredAt: b.cancelledAt, actorUserId: null, channel: 'System', action: 'booking.released', entityType: 'Booking', entityId: b.id, resourceId: b.resourceId, changes: { status: { before: 'Confirmed', after: 'Released' } }, reason: 'Not checked in within 15 min' });
}
entry({ occurredAt: LUCY_DEACTIVATED, actorUserId: user.Priya.id, channel: 'Ui', action: 'user.deactivated', entityType: 'User', entityId: user.Lucy.id, resourceId: null, changes: { isActive: { before: 'true', after: 'false' } }, reason: 'Left the company' });
AUDIT.sort((a, b) => a.occurredAt - b.occurredAt).forEach((e, i) => (e.id = i + 1));

// ---------- checks (screens C4: fixture.mjs fails if …) ----------
const ids = new Set([...USERS, ...RESOURCES, ...ITEMS, ...BOOKINGS, ...CONSTRAINTS, ...MESSAGES].map((x) => x.id));
BOOKINGS.forEach((b) => b.catering.forEach((o) => ids.add(o.id)));
const need = (id, where) => { if (id !== null && id !== undefined && !ids.has(id)) problem(`unresolved id ${id} in ${where}`); };
for (const b of BOOKINGS) {
  need(b.resourceId, `booking ${b.id}`); need(b.forUserId, `booking ${b.id}`); need(b.madeByUserId, `booking ${b.id}`);
  need(b.cancelledByUserId, `booking ${b.id}`); need(b.assistantMessageId, `booking ${b.id}`);
  b.catering.forEach((o) => need(o.cateringItemId, `order ${o.id}`));
  for (const t of [b.start, b.end, b.occupiedUntil]) if (!onGrid(t)) problem(`booking ${b.id}: ${iso(t)} is off the 15-minute grid`);
}
for (const e of AUDIT) { need(e.actorUserId, `entry ${e.id}`); need(e.entityId, `entry ${e.id}`); need(e.resourceId, `entry ${e.id}`); need(e.onBehalfOfUserId, `entry ${e.id}`); }
for (const r of RESOURCES) {
  const rows = BOOKINGS.filter((b) => b.resourceId === r.id && active(b)).sort((a, b) => a.start - b.start);
  for (let i = 1; i < rows.length; i++)
    if (rows[i].start < rows[i - 1].occupiedUntil) problem(`${r.name}: ${rows[i - 1].id} and ${rows[i].id} overlap (buffers counted)`);
}
for (const b of BOOKINGS.filter((x) => x.kind === 'Booking')) {
  const r = RESOURCES.find((x) => x.id === b.resourceId);
  const w = effective(r).AvailabilityWindow;
  if (w) {
    const s = londonParts(b.start), e = londonParts(b.end);
    const opens = +w.windowOpens.slice(0, 2) * 60, closes = +w.windowCloses.slice(0, 2) * 60;
    if (!w.windowDays.includes(isoWeekday(b.start)) || s.hh * 60 + s.mm < opens || e.hh * 60 + e.mm > closes || s.d !== e.d)
      problem(`booking ${b.id} on ${r.name} is outside its CON-4 window`);
  }
  if (b.end - b.start > effective(r).MaxDuration.minutes * MIN) problem(`booking ${b.id} breaks CON-1`);
}
// The named C10 rows are present and as C10 gives them.
const C10 = {
  users: ['Priya Shah', 'Sam Okafor', 'Maya Chen', 'Jordan Lee', 'Tom Hughes', 'Aisha Rahman', 'Ben Carter', 'Lucy Evans'],
  rooms: { 'Board Room': 12, Thames: 8, Kew: 6, Hampstead: 4, 'Focus Pod 1': 2, 'Focus Pod 2': 2 },
  cars: { 'Pool Car 1': 'AR24 BKA', 'Pool Car 2': 'AR24 BKB', Van: 'AR73 VAN' },
  items: ['Coffee and tea', 'Breakfast pastries', 'Sandwich platter', 'Fruit bowl', 'Vegan lunch box'],
};
for (const n of C10.users) if (!USERS.some((u) => u.name === n)) problem(`C10 user ${n} missing`);
for (const [n, s] of Object.entries(C10.rooms)) if (res[n]?.seats !== s) problem(`C10 room ${n} missing or seats differ`);
for (const [n, p] of Object.entries(C10.cars)) if (res[n]?.plate !== p) problem(`C10 car ${n} missing or plate differs`);
for (const n of C10.items) if (!ITEMS.some((i) => i.name === n)) problem(`C10 catering item ${n} missing`);
if (!user.Lucy || user.Lucy.isActive) problem('C10: Lucy Evans must be deactivated');
if (!BOOKINGS.some((b) => b.forUserId === user.Lucy.id)) problem('C10: Lucy Evans needs past bookings');
if (!kewBlock || kewBlock.reason !== 'Refit: new screen') problem('C10: the Kew block is missing');

// ---------- derived (data-model C9 over the 4 weeks before "now") ----------
const FROM = localToUtc(2026, 10, 26), TO = localToUtc(2026, 11, 23);
const clipHours = (a0, a1, b0, b1) => Math.max(0, Math.min(a1, b1) - Math.max(a0, b0)) / 3_600_000;
function openIntervals(r) {
  const w = effective(r).AvailabilityWindow;
  if (!w) return [[FROM, TO]];
  const out = [];
  for (const d of days(2026, 10, 26, 28)) {
    if (!w.windowDays.includes(d.wd)) continue;
    const [oh, om] = w.windowOpens.split(':').map(Number), [ch, cm] = w.windowCloses.split(':').map(Number);
    out.push([localToUtc(d.y, d.m, d.d, oh, om), localToUtc(d.y, d.m, d.d, ch, cm)]);
  }
  return out;
}
const r3 = (x) => (x === null ? null : Math.round(x * 1000) / 1000);
const utilisation = RESOURCES.map((r) => {
  const O = openIntervals(r);
  const inO = (s, e) => O.reduce((h, [o0, o1]) => h + clipHours(s, e, o0, o1), 0);
  const rows = BOOKINGS.filter((b) => b.resourceId === r.id && b.status === 'Confirmed' && b.start < TO && b.end > FROM);
  const open = O.reduce((h, [a, b]) => h + (b - a) / 3_600_000, 0);
  const blocks = rows.filter((b) => b.kind === 'Block').reduce((h, b) => h + inO(b.start, b.end), 0);
  const avail = open - blocks;
  const bk = rows.filter((b) => b.kind === 'Booking');
  const booked = bk.reduce((h, b) => h + inO(b.start, b.end), 0);
  const seatNum = bk.reduce((s, b) => s + b.attendees * inO(b.start, b.end), 0);
  const seatDen = bk.reduce((s, b) => s + b.seatsAtBooking * inO(b.start, b.end), 0);
  return {
    resourceId: r.id, resourceName: r.name, type: r.typeCode, availableHours: r3(avail), bookedHours: r3(booked),
    utilisation: avail ? r3(booked / avail) : null, seatUtilisation: seatDen ? r3(seatNum / seatDen) : null, bookingCount: bk.length,
  };
});
const rooms = utilisation.filter((u) => u.type === 'Room');
const byUse = [...rooms].sort((a, b) => b.utilisation - a.utilisation);
const peak = [];
for (const b of BOOKINGS.filter((x) => x.kind === 'Booking' && x.status === 'Confirmed' && x.start >= FROM && x.start < TO && RESOURCES.find((r) => r.id === x.resourceId).typeCode === 'Room')) {
  for (let t = b.start; t < b.end; t = addMin(t, 15)) {
    const p = londonParts(t);
    const key = `${isoWeekday(t)}-${p.hh}`;
    let cell = peak.find((c) => c.key === key);
    if (!cell) peak.push((cell = { key, dayOfWeek: isoWeekday(t), hour: p.hh, bookedHours: 0 }));
    cell.bookedHours += 0.25;
  }
}
peak.forEach((c) => delete c.key);
peak.sort((a, b) => a.dayOfWeek - b.dayOfWeek || a.hour - b.hour);

// Availability for the canonical search (find): tomorrow 14:00–15:00, 6 people, Screen (RES-3, UTIL-4).
function allowedFor(r, u, start, end, attendees) {
  const e = effective(r);
  const v = [];
  if (r.isRetired) v.push('RES-2');
  if (e.MaxDuration && end - start > e.MaxDuration.minutes * MIN) v.push('CON-1');
  if (e.Horizon && start > addMin(NOW, e.Horizon.days * 1440)) v.push('CON-3');
  if (e.AvailabilityWindow) {
    const w = e.AvailabilityWindow, s = londonParts(start), en = londonParts(end);
    const o = +w.windowOpens.slice(0, 2) * 60, c = +w.windowCloses.slice(0, 2) * 60;
    if (!w.windowDays.includes(isoWeekday(start)) || s.hh * 60 + s.mm < o || en.hh * 60 + en.mm > c || s.d !== en.d) v.push('CON-4');
  }
  if (r.seats && attendees > r.seats) v.push('CON-5');
  if (e.WhoMayBook && !u.flags.includes(e.WhoMayBook.requiredFlag)) v.push('CON-6');
  if (start < NOW) v.push('BOOK-2');
  return v;
}
const summary = (r) => ({ id: r.id, name: r.name, type: r.typeCode, seats: r.seats, features: r.features });
function search(type, start, end, attendees, features, u) {
  return RESOURCES.filter((r) => r.typeCode === type && features.every((f) => r.features.includes(f)) && free(r.id, start, end) && !allowedFor(r, u, start, end, attendees).length)
    .sort((a, b) => a.seats - b.seats);
}
const T0 = at(2026, 11, 24, 14), T1 = at(2026, 11, 24, 15);
const results = search('Room', T0, T1, 6, ['Screen'], user.Sam);
const availability = results.map((r) => {
  const smaller = 6 <= r.seats * 0.5 ? search('Room', T0, T1, 6, ['Screen'], user.Sam).find((x) => x.seats < r.seats) : null;
  return { resource: summary(r), rules: rulesFor(r, user.Sam), smallerAlternative: smaller ? summary(smaller) : null };
});
// The right-size nudge (UTIL-4): Sam, 2 people in the Board Room tomorrow 10:00–11:00, no features asked.
const N0 = at(2026, 11, 24, 10), N1 = at(2026, 11, 24, 11);
const nudgeTo = search('Room', N0, N1, 2, [], user.Sam).find((r) => r.seats < 12);
const derived = {
  label: 'design estimate: the API is the truth',
  period: { from: iso(FROM), to: iso(TO), fromDisplay: dateDisplay(FROM), toDisplay: dateDisplay(addMin(TO, -1)) },
  utilisation,
  insights: {
    mostUsed: byUse.slice(0, 5), leastUsed: [...byUse].reverse().slice(0, 5), peakHours: peak,
    halfEmpty: rooms.filter((u) => u.utilisation >= 0.5 && u.seatUtilisation < 0.5),
  },
  rules: Object.fromEntries(RESOURCES.map((r) => [r.id, rulesFor(r, null)])),
  availabilityExample: { query: { type: 'Room', start: iso(T0), end: iso(T1), attendees: 6, features: ['Screen'], forUser: user.Sam.id, startDisplay: display(T0), endDisplay: display(T1) }, results: availability },
  nudge: { forUser: user.Sam.id, resource: summary(res['Board Room']), attendees: 2, start: iso(N0), end: iso(N1), startDisplay: display(N0), endDisplay: display(N1), suggested: nudgeTo ? summary(nudgeTo) : null },
};
if (!nudgeTo) problem('derived: no smaller free room for the nudge');
if (!derived.insights.halfEmpty.some((u) => u.resourceName === 'Board Room')) problem('derived: the Board Room should be "booked, half empty" (C10 story)');

// ---------- variants (api-contract C2 shapes; seed rows only) ----------
const problemBase = (status, ruleId, title, detail, instance = '/api/bookings') => ({ type: `/problems/${ruleId.toLowerCase()}`, title, status, detail, instance, ruleId, traceId: '00-design-fixture' });
const when = (s, e) => `${timeDisplay(s)}–${timeDisplay(e)} on ${dateDisplay(s)}`;
function alternatives(r, start, end, attendees, features, u) {
  const len = end - start;
  const same = [];
  const day = londonParts(start);
  for (let t = localToUtc(day.y, day.m, day.d, 8); t < localToUtc(day.y, day.m, day.d, 19); t = addMin(t, 15)) {
    const e = new Date(t.getTime() + len);
    if (t.getTime() === start.getTime()) continue;
    if (free(r.id, t, e) && !allowedFor(r, u, t, e, attendees).length) same.push(t);
  }
  same.sort((a, b) => Math.abs(a - start) - Math.abs(b - start));
  const others = search(r.typeCode, start, end, attendees, features, u).filter((x) => x.id !== r.id).slice(0, 3);
  return [
    ...same.slice(0, 3).map((t) => ({ kind: 'SameResourceOtherTime', resourceId: r.id, resourceName: r.name, start: iso(t), end: iso(new Date(t.getTime() + len)), seats: r.seats, startDisplay: display(t), endDisplay: display(new Date(t.getTime() + len)) })),
    ...others.map((x) => ({ kind: 'OtherResourceSameTime', resourceId: x.id, resourceName: x.name, start: iso(start), end: iso(end), seats: x.seats, startDisplay: display(start), endDisplay: display(end) })),
  ];
}
const clashAlts = alternatives(res.Thames, T0, T1, 6, ['Screen'], user.Sam);
const variants = {
  'clash-409': {
    request: { resourceId: res.Thames.id, start: iso(T0), end: iso(T1), attendees: 6, title: 'Team workshop', forUser: user.Sam.id, features: ['Screen'] },
    problem: { ...problemBase(409, 'BOOK-1', 'Resource already booked', `Thames is booked ${when(T0, T1)} (including a 0 min buffer). Pick another time or another room.`), conflict: { start: iso(thamesDemo.start), end: iso(thamesDemo.end), bookingId: thamesDemo.id, startDisplay: display(thamesDemo.start), endDisplay: display(thamesDemo.end) }, alternatives: clashAlts },
  },
  'violations-422': (() => {
    const s = at(2026, 11, 25, 16), e = at(2026, 11, 25, 21);
    return {
      request: { resourceId: res.Thames.id, start: iso(s), end: iso(e), attendees: 6, title: 'Offsite prep', forUser: user.Sam.id },
      problem: { ...problemBase(422, 'CON-1', 'Booking too long', '2 rules failed.'), violations: [
        { ruleId: 'CON-1', detail: '5 h asked; Thames allows at most 4 h. Shorten the booking or pick another room.' },
        { ruleId: 'CON-4', detail: `Thames can be booked Mon–Fri 08:00–19:00; ${timeDisplay(s)}–${timeDisplay(e)} ends outside it. Move it inside those hours.` },
      ] },
    };
  })(),
  'preview-con11': (() => {
    const broken = BOOKINGS.filter((b) => b.kind === 'Booking' && active(b) && b.start > NOW && RESOURCES.find((r) => r.id === b.resourceId).typeCode === 'Room' && b.end - b.start > 120 * MIN && !['Focus Pod 1', 'Focus Pod 2'].includes(RESOURCES.find((r) => r.id === b.resourceId).name));
    return { request: { scope: 'Room', change: { kind: 'MaxDuration', from: 240, to: 120 } }, response: { brokenBookings: broken.map((b) => ({ bookingId: b.id, violations: [{ ruleId: 'CON-1', detail: `${(b.end - b.start) / 3_600_000} h booked; rooms would allow at most 2 h.` }] })) } };
  })(),
  'retire-res2': { request: { resourceId: res.Hampstead.id, reason: 'Floor L3 closing for refurbishment' }, response: { resourceId: res.Hampstead.id, affectedBookings: BOOKINGS.filter((b) => b.resourceId === res.Hampstead.id && active(b) && b.start > NOW).map((b) => b.id) } },
  'block-res5': (() => {
    const s = at(2026, 11, 24, 8), e = at(2026, 11, 24, 19);
    const clashing = BOOKINGS.filter((b) => b.resourceId === res['Board Room'].id && active(b) && overlaps(s, e, b.start, b.occupiedUntil)).map((b) => b.id);
    return { request: { resourceId: res['Board Room'].id, start: iso(s), end: iso(e), reason: 'Projector replacement', cancelClashes: false, startDisplay: display(s), endDisplay: display(e) },
      problem: { ...problemBase(409, 'BOOK-1', 'Bookings clash with the block', `${clashing.length} ${clashing.length === 1 ? 'booking on Board Room clashes' : 'bookings on Board Room clash'} with this block. Cancel ${clashing.length === 1 ? 'it' : 'them'} with the block's reason, or pick another period.`, `/api/resources/${res['Board Room'].id}/blocks`), clashingBookings: clashing } };
  })(),
  proposal: (() => {
    const kew = res.Kew;
    return { message: 'Book a room for 6 tomorrow 2–3pm with a screen', turn: { conversationId: uid(8, 101), reply: 'Thames is taken then. Kew is free 14:00–15:00 tomorrow and has a screen. Shall I book it?',
      proposals: [{ id: uid(8, 102), kind: 'CreateBooking', summary: `Kew · ${dateDisplay(T0)} ${timeDisplay(T0)}–${timeDisplay(T1)} · 6 people`, resourceId: kew.id, start: iso(T0), end: iso(T1), attendees: 6, bookingId: null, status: 'Pending', expiresAt: iso(addMin(NOW, 10)) }],
      uiActions: [{ type: 'highlightSlot', resourceId: kew.id, start: iso(T0), end: iso(T1), proposalId: uid(8, 102) }], citations: [] } };
  })(),
  misunderstood: { message: 'the usual', turn: { conversationId: uid(8, 103), reply: 'I’m not sure what “the usual” means. Which room or car, which day, and what time?', proposals: [], uiActions: [], citations: [] } },
  'no-key': { status: { enabled: false, model: 'gpt-6-luna', reason: 'NoKey' }, panelText: 'The assistant is off because no OpenAI key is set. Everything else works.', problem: { ...problemBase(503, 'AGENT-6', 'Assistant unavailable', 'The assistant is off because no OpenAI key is set.', '/api/assistant/conversations'), type: '/problems/assistant-unavailable' } },
  overflow: (() => {
    const s = at(2026, 11, 23, 18), e = at(2026, 11, 24, 1);
    return {
      longTitleBookingId: longOne.id,
      history: { items: BOOKINGS.filter((b) => b.kind === 'Booking').slice(-60).map((b) => b.id), page: 1, pageSize: 60, totalCount: BOOKINGS.length },
      request: { resourceId: res.Kew.id, start: iso(s), end: iso(e), attendees: 9, title: LONG_TITLE, forUser: user.Ben.id, catering: { itemId: ITEMS[2].id, headcount: 9 } },
      problem: { ...problemBase(422, 'CON-1', 'Booking too long', '5 rules failed.'), violations: [
        { ruleId: 'CON-1', detail: '7 h asked; Kew allows at most 4 h. Shorten the booking or pick another room.' },
        { ruleId: 'CON-2', detail: 'Catering needs 24 h notice; this meeting starts in 8 h. Remove the catering or move the meeting.' },
        { ruleId: 'CON-4', detail: 'Kew can be booked Mon–Fri 08:00–19:00; 18:00–01:00 runs outside it. Move it inside those hours.' },
        { ruleId: 'CON-5', detail: '9 people asked; Kew seats 6. Pick a larger room or invite fewer people.' },
        { ruleId: 'BOOK-2', detail: 'The booking ends on another day. Book one day at a time.' },
      ] },
    };
  })(),
  // ---- W1 review (F1 screens round 5): R1 car rules, R4 field errors, R5 cancel twice, R8 empty, R9 out of hours ----
  'car-422': (() => {
    const r = res['Pool Car 2'], s = at(2026, 11, 24, 9), e = at(2026, 11, 24, 13);
    return { request: { resourceId: r.id, start: iso(s), end: iso(e), attendees: 2, title: 'Client visit', forUser: user.Jordan.id, startDisplay: display(s), endDisplay: display(e) },
      problem: { ...problemBase(422, 'CON-6', 'Drivers only', '1 rule failed.'), violations: [
        { ruleId: 'CON-6', detail: `${r.name} can be booked by drivers only, and Jordan Lee is not marked as a driver. Ask an admin to mark you as a driver, or book a room.` },
      ] } };
  })(),
  'field-400': (() => {
    const s = at(2026, 11, 24, 14, 10), e = at(2026, 11, 24, 13);
    return { request: { resourceId: res.Thames.id, start: iso(s), end: iso(e), attendees: 6, title: 'Team workshop', forUser: user.Sam.id, startDisplay: display(s), endDisplay: display(e) },
      problem: { type: 'https://tools.ietf.org/html/rfc9110#section-15.5.1', title: 'One or more fields are invalid.', status: 400, instance: '/api/bookings', traceId: '00-design-fixture',
        errors: { '$.start': ['Times are on the quarter hour, e.g. 14:15'], '$.end': ['End must be after the start. Pick an end after 14:10.'] } } };
  })(),
  'already-cancelled-409': { bookingId: onBehalf.id, request: { reason: null },
    problem: { ...problemBase(409, 'BOOK-4', 'Booking already cancelled', 'This booking was already cancelled, so nothing changed.', `/api/bookings/${onBehalf.id}/cancellation`) } },
  'find-out-of-hours': (() => {
    const s = at(2026, 11, 24, 18), e = at(2026, 11, 24, 20);
    return { query: { type: 'Room', start: iso(s), end: iso(e), attendees: 6, features: ['Screen'], forUser: user.Sam.id, startDisplay: display(s), endDisplay: display(e) },
      results: search('Room', s, e, 6, ['Screen'], user.Sam).map((r) => r.id), roomWindow: windowText(effective(res.Thames).AvailabilityWindow) };
  })(),
  'empty-bookings': { note: 'design-only: a member with no bookings is not in the C10 seed; this is the API page shape for one', forUser: null,
    page: { items: [], page: 1, pageSize: 25, totalCount: 0 } },
  // ---- W2 review (F1 screens round 7): the admin writes, R3–R7, R10, R13 ----
  'user-201': { note: 'design-only: a new user who is not in the C10 seed; the 201 adds one row', request: { name: 'Grace Owusu', email: 'grace.owusu@example.com', role: 'Member', isDriver: false },
    response: { id: null, name: 'Grace Owusu', email: 'grace.owusu@example.com', role: 'Member', flags: [], isActive: true } },
  'user-409': { request: { name: 'Grace Owusu', email: user.Maya.email, role: 'Member', isDriver: false },
    problem: { ...problemBase(409, 'USER-1', 'Email already used', `${user.Maya.email} is already used by another user. Enter a different email.`, '/api/users') } },
  'resource-201': { note: 'design-only: a new room that is not in the C10 seed; the 201 adds one row', request: { name: 'Richmond', typeCode: 'Room', location: 'London office', floor: 'L2', seats: 10, features: ['Screen', 'Whiteboard'], plate: null },
    response: { id: null, typeCode: 'Room', name: 'Richmond', location: 'London office', floor: 'L2', seats: 10, features: ['Screen', 'Whiteboard'], plate: null, isRetired: false } },
  'resource-409': { request: { name: 'Thames', typeCode: 'Room', location: 'London office', floor: 'L2', seats: 8, features: ['Screen'], plate: null },
    problem: { ...problemBase(409, 'RES-1', 'Name already used', 'A resource called Thames already exists. Choose another name.', '/api/resources') } },
  'deactivate-ben': { userId: user.Ben.id, request: { reason: 'Left the company' }, response: { ...user.Ben, isActive: false },
    note: 'the contracts say nothing about a deactivated user\'s future bookings; they are left as they are' },
  'cancel-828': (() => {
    const b = BOOKINGS.find((x) => x.resourceId === res.Thames.id && x.start.getTime() === at(2026, 11, 25, 15).getTime() && x.forUserId === user.Ben.id);
    if (!b) problem('cancel-828: Thames 25/11 15:00 for Ben is not in the seed');
    return { bookingId: b?.id, request: { reason: 'Client postponed' }, response: { bookingId: b?.id, status: 'Cancelled', cancelledByUserId: user.Priya.id, cancellationReason: 'Client postponed' } };
  })(),
  'catering-retire': { itemId: ITEMS[3].id, response: { ...ITEMS[3], isRetired: true } },
  'reject-pending': { bookingId: pending.id, request: { reason: 'Board Room is held for a client visit then. Book Thames instead.' },
    response: { bookingId: pending.id, status: 'Rejected', decidedByUserId: user.Priya.id, decisionReason: 'Board Room is held for a client visit then. Book Thames instead.' } },
  // ---- W3 (assistant) before the wave: one variant per state the panel shows (F1/6 lesson) ----
  'assistant-answer': (() => {
    const half = derived.insights.halfEmpty;
    const pct = (x) => `${Math.round(x * 100)}%`;
    return { actor: user.Priya.id, page: 'admin-utilisation', message: 'Which rooms sit half empty?', turn: { conversationId: uid(8, 104),
      reply: `${half.map((u, i) => `${u.resourceName} [U${i + 1}] was booked ${pct(u.utilisation)} of its open hours but used ${pct(u.seatUtilisation)} of its seats`).join('; ')}, ${dateDisplay(FROM)}–${derived.period.toDisplay}.`,
      proposals: [], uiActions: [{ type: 'navigate', route: '/utilisation', query: { from: iso(FROM), to: iso(TO), type: 'Room' } }],
      citations: half.map((u, i) => ({ ref: `U${i + 1}`, kind: 'UtilisationRow', id: u.resourceId, label: `${u.resourceName}: ${u.bookedHours} of ${u.availableHours} h booked, ${pct(u.seatUtilisation)} of seats used` })) } };
  })(),
  'assistant-confirmed': { note: 'design-only: the booking the Kew proposal creates is not a seed row; its design id is outside the seed range. The page under the panel is the booking screen opened on it (openBooking, assistant C7)', actor: user.Sam.id, page: 'booking',
    response: { proposal: { id: uid(8, 102), status: 'Confirmed' }, booking: { id: uid(4, 901), resourceId: res.Kew.id, title: 'Booked by the assistant', start: iso(T0), end: iso(T1), attendees: 6, forUserId: user.Sam.id, status: 'Confirmed', startDisplay: display(T0), endDisplay: display(T1) },
      uiActions: [{ type: 'openBooking', bookingId: uid(4, 901) }] } },
  'assistant-change': (() => {
    const b = BOOKINGS.find((x) => x.resourceId === res.Hampstead.id && x.forUserId === user.Sam.id && x.start.getTime() === at(2026, 11, 25, 9).getTime());
    if (!b) problem('assistant-change: Sam\'s Hampstead 25/11 09:00 is not in the seed');
    const s = at(2026, 11, 25, 14), e = at(2026, 11, 25, 15);
    if (b && (!free(b.resourceId, s, e, b.id) || allowedFor(res.Hampstead, user.Sam, s, e, b.attendees).length)) problem('assistant-change: the new time is not free and allowed');
    const d = londonParts(s);
    return { note: 'AGENT-7, FL-10. ASSUMES: a ChangeBooking summary names the old and new times as "<resource> · <date> <old> → <new> · <n> people" (assistant C5.2 gives only the create form)', actor: user.Sam.id, page: 'my-bookings',
      message: 'Move my Hampstead on Wednesday to 2pm', turn: { conversationId: uid(8, 110),
        reply: `I'll move ${res.Hampstead.name}, ${d.wd} ${dateDisplay(s)}, from ${timeDisplay(b?.start)}–${timeDisplay(b?.end)} to ${timeDisplay(s)}–${timeDisplay(e)}, for ${b?.attendees}. Confirm?`,
        proposals: [{ id: uid(8, 111), kind: 'ChangeBooking', summary: `${res.Hampstead.name} · ${dateDisplay(s)} ${timeDisplay(b?.start)}–${timeDisplay(b?.end)} → ${timeDisplay(s)}–${timeDisplay(e)} · ${b?.attendees} people`, resourceId: res.Hampstead.id, start: iso(s), end: iso(e), attendees: b?.attendees, bookingId: b?.id, status: 'Pending', expiresAt: iso(addMin(NOW, 10)) }],
        uiActions: [{ type: 'highlightSlot', resourceId: res.Hampstead.id, start: iso(s), end: iso(e), proposalId: uid(8, 111) }], citations: [] } };
  })(),
  'assistant-refused': (() => {
    const r = res['Pool Car 2'], s = at(2026, 11, 24, 9), e = at(2026, 11, 24, 13);
    return { actor: user.Jordan.id, message: 'Book Pool Car 2 tomorrow 9 to 1 for me and one other', turn: { conversationId: uid(8, 105),
      reply: `I'll book ${r.name}, ${dateDisplay(s)}, ${timeDisplay(s)}–${timeDisplay(e)}, for 2. Confirm?`,
      proposals: [{ id: uid(8, 106), kind: 'CreateBooking', summary: `${r.name} · ${dateDisplay(s)} ${timeDisplay(s)}–${timeDisplay(e)} · 2 people`, resourceId: r.id, start: iso(s), end: iso(e), attendees: 2, bookingId: null, status: 'Pending', expiresAt: iso(addMin(NOW, 10)) }],
      uiActions: [], citations: [] },
      confirmation: { problem: { ...problemBase(422, 'CON-6', 'Drivers only', '1 rule failed.', `/api/assistant/proposals/${uid(8, 106)}/confirmation`), violations: [
        { ruleId: 'CON-6', detail: `${r.name} can be booked by drivers only, and Jordan Lee is not marked as a driver. Ask an admin to mark you as a driver, or book a room.` }] } } };
  })(),
  'assistant-clash': { note: 'Sam asked for Thames by name; Thames 14:00-15:00 was booked between the proposal and Confirm, so confirmation returns clash-409', actor: user.Sam.id, page: 'find',
    message: 'Book Thames tomorrow 2–3pm for 6 with a screen', turn: { conversationId: uid(8, 108),
      reply: `I'll book Thames, ${dateDisplay(T0)}, ${timeDisplay(T0)}–${timeDisplay(T1)}, for 6. Confirm?`,
      proposals: [{ id: uid(8, 109), kind: 'CreateBooking', summary: `Thames · ${dateDisplay(T0)} ${timeDisplay(T0)}–${timeDisplay(T1)} · 6 people`, resourceId: res.Thames.id, start: iso(T0), end: iso(T1), attendees: 6, bookingId: null, status: 'Pending', expiresAt: iso(addMin(NOW, 10)) }],
      uiActions: [{ type: 'highlightSlot', resourceId: res.Thames.id, start: iso(T0), end: iso(T1), proposalId: uid(8, 109) }], citations: [] },
    confirmation: null },
  'assistant-error': { problem: { ...problemBase(503, 'AGENT-6', 'Assistant unavailable', 'The assistant couldn’t reach OpenAI just now; the rest of the app works.', `/api/assistant/conversations/${uid(8, 101)}/messages`), type: '/problems/assistant-unavailable' } },
  'assistant-member-own': (() => {
    const from = at(2026, 11, 16, 0), to = at(2026, 11, 23, 0);
    const mine = AUDIT.filter((e) => e.action === 'booking.cancelled' && (e.actorUserId === user.Sam.id || e.onBehalfOfUserId === user.Sam.id) && e.occurredAt >= from && e.occurredAt < to);
    const lab = (e) => { const b = BOOKINGS.find((x) => x.id === e.entityId); return `Sam Okafor cancelled ${RESOURCES.find((r) => r.id === b.resourceId).name}, ${dateDisplay(b.start)} ${timeDisplay(b.start)}–${timeDisplay(b.end)} — '${e.reason}'`; };
    return { actor: user.Sam.id, page: 'my-bookings', message: 'What did I cancel last week?', turn: { conversationId: uid(8, 107),
      reply: mine.length ? `You cancelled ${mine.length} booking${mine.length === 1 ? '' : 's'} last week: ${mine.map((e, i) => `${lab(e).replace('Sam Okafor cancelled ', '')} [A${i + 1}]`).join('; ')}.` : 'You cancelled nothing last week.',
      proposals: [], uiActions: [{ type: 'navigate', route: '/activity', query: { action: 'booking.cancelled', from: iso(from), to: iso(to) } }],
      citations: mine.map((e, i) => ({ ref: `A${i + 1}`, kind: 'ActivityEntry', id: e.id, label: lab(e) })) } };
  })(),
};
variants['assistant-clash'].confirmation = { problem: { ...variants['clash-409'].problem, instance: `/api/assistant/proposals/${uid(8, 109)}/confirmation` } };
if (!variants['car-422'].problem.violations.every((v) => allowedFor(res['Pool Car 2'], user.Jordan, at(2026, 11, 24, 9), at(2026, 11, 24, 13), 2).includes(v.ruleId))) problem('car-422 violation is not real');
if (variants['find-out-of-hours'].results.length) problem('find-out-of-hours finds a room');
if (checkInSoon.start - NOW !== 15 * MIN) problem('checkInSoon does not start 15 min after now');
// clash-409: the clash really overlaps a seed booking, and each alternative is really free and allowed.
if (!overlaps(T0, T1, thamesDemo.start, thamesDemo.occupiedUntil) || !active(thamesDemo)) problem('clash-409 does not overlap a seed booking');
for (const a of clashAlts) {
  const r = RESOURCES.find((x) => x.id === a.resourceId);
  if (!free(a.resourceId, new Date(a.start), new Date(a.end)) || allowedFor(r, user.Sam, new Date(a.start), new Date(a.end), 6).length) problem(`clash-409 alternative ${a.resourceName} ${a.start} is not free and allowed`);
  if (!onGrid(new Date(a.start)) || !onGrid(new Date(a.end))) problem(`clash-409 alternative ${a.start} is off the grid`);
}
if (!clashAlts.length) problem('clash-409 has no alternatives');
if (!variants['retire-res2'].response.affectedBookings.length) problem('retire-res2 has no affected bookings');
if (!variants['block-res5'].problem.clashingBookings.length) problem('block-res5 has no clashing bookings');
if (!variants['preview-con11'].response.brokenBookings.length) problem('preview-con11 breaks no bookings');
// Design-only rows a variant creates (its 201 response), named here so nothing else may cite an unknown id.
const DESIGN_ONLY = [uid(4, 901)];
DESIGN_ONLY.forEach((id) => ids.add(id));
for (const v of Object.values(variants)) JSON.stringify(v).match(/00000000-0000-4000-8000-[1-7][0-9]{11}/g)?.forEach((id) => need(id, 'variants'));

// ---------- write ----------
const userName = (id) => USERS.find((u) => u.id === id)?.name ?? null;
const resName = (id) => RESOURCES.find((r) => r.id === id)?.name ?? null;
const out = (b) => ({
  ...b, start: iso(b.start), end: iso(b.end), occupiedUntil: iso(b.occupiedUntil), createdAt: iso(b.createdAt), cancelledAt: b.cancelledAt && iso(b.cancelledAt),
  resourceName: resName(b.resourceId), forUserName: userName(b.forUserId), madeByUserName: userName(b.madeByUserId), cancelledByUserName: userName(b.cancelledByUserId),
  startDisplay: display(b.start), endDisplay: display(b.end), cancelledAtDisplay: display(b.cancelledAt),
  catering: b.catering.map((o) => ({ ...o, itemName: ITEMS.find((i) => i.id === o.cateringItemId).name, createdAt: iso(o.createdAt), cancelledAt: o.cancelledAt && iso(o.cancelledAt) })),
});
const seed = {
  label: 'design fixture from data-model C10 (fixed seed 20261123); a design estimate, the API is the truth',
  now: iso(NOW), nowDisplay: display(NOW),
  users: USERS, resourceTypes: [{ code: 'Room', name: 'Room', isTimeExclusive: true, hasSeats: true, hasFeatures: true, hasPlate: false }, { code: 'Car', name: 'Car', isTimeExclusive: true, hasSeats: true, hasFeatures: false, hasPlate: true }, { code: 'Catering', name: 'Catering', isTimeExclusive: false, hasSeats: false, hasFeatures: false, hasPlate: false }],
  resources: RESOURCES, constraints: CONSTRAINTS, cateringItems: ITEMS,
  bookings: BOOKINGS.map(out), assistantMessages: MESSAGES,
  activity: AUDIT.map((e) => ({ ...e, occurredAt: iso(e.occurredAt), at: display(e.occurredAt), actorName: userName(e.actorUserId) ?? 'System', onBehalfOfName: userName(e.onBehalfOfUserId), resourceName: resName(e.resourceId), changes: Object.entries(e.changes).map(([field, c]) => ({ field, ...c })) })),
};
if (problems.length) {
  for (const p of problems) console.error(`fixture: ${p}`);
  process.exit(1);
}
fs.mkdirSync(path.join(OUT, 'variants'), { recursive: true });
const write = (rel, obj) => fs.writeFileSync(path.join(OUT, rel), JSON.stringify(obj, null, 2) + '\n');
write('seed.json', seed);
write('derived.json', derived);
for (const [name, v] of Object.entries(variants)) write(`variants/${name}.json`, v);
const pastCount = BOOKINGS.filter((b) => b.start < NOW && b.kind === 'Booking').length;
console.log(`fixture: OK · ${USERS.length} users · ${RESOURCES.length} resources · ${pastCount} past and ${BOOKINGS.length - pastCount} future bookings · ${AUDIT.length} activity entries · ${Object.keys(variants).length} variants`);
console.log(`fixture: rooms 4-week utilisation ${rooms.map((u) => `${u.resourceName} ${Math.round(u.utilisation * 100)}%`).join(', ')}`);
