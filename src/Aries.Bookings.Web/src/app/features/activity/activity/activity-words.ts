import type { ActivityChange, ActivityEntry, Channel, EntityType } from '../../../core/api/activity.service';
import { formatDate, formatDateTime, formatTime } from '../../../core/time/london-time';

// The words of one activity entry (AUDIT-1, AUDIT-4): what the API sent, set out as a sentence, with every instant in
// London time (UX-1). Nothing here decides what happened; it only names it.

const VERBS: Readonly<Record<string, string>> = {
  'user.created': 'added',
  'user.updated': 'updated',
  'user.deactivated': 'deactivated',
  'resource.created': 'added',
  'resource.updated': 'updated',
  'resource.retired': 'retired',
  'constraint.set': 'set rules for',
  'constraint.removed': 'removed a rule from',
  'block.created': 'blocked',
  'block.cancelled': 'cancelled the block on',
  'booking.created': 'booked',
  'booking.changed': 'changed',
  'booking.cancelled': 'cancelled',
  'booking.approved': 'approved',
  'booking.rejected': 'rejected',
  'booking.released': 'released',
  'booking.checked_in': 'checked in',
  'catering.ordered': 'ordered',
  'catering.cancelled': 'cancelled catering',
  'catering_item.created': 'added',
  'catering_item.updated': 'updated',
  'catering_item.retired': 'retired',
};

const SYSTEM = 'System';
const INSTANT = /^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}/;

export interface Sentence {
  actor: string;
  verb: string;
  /** What it was done to: the API's `entityLabel`, without the slot when the slot is shown on its own. */
  subject: string;
  slot: string | null;
  forWhom: string | null;
}

const afterOf = (changes: ActivityChange[], field: string): string | null => changes.find((change) => change.field === field)?.after ?? null;

/** `03/12/2026 10:00–12:00`, or both ends in full when it spans days: the start and end an entry's changes set. */
function slotOf(changes: ActivityChange[]): string | null {
  const [start, end] = [afterOf(changes, 'start'), afterOf(changes, 'end')];
  if (!start || !end) return null;
  return formatDate(start) === formatDate(end)
    ? `${formatDateTime(start)}–${formatTime(end)}`
    : `${formatDateTime(start)}–${formatDateTime(end)}`;
}

function verbOf(entry: ActivityEntry): string {
  const asked = entry.action === 'booking.created' && afterOf(entry.changes, 'status') === 'Pending';
  if (asked) return 'requested';
  return VERBS[entry.action] ?? entry.action.split('.').pop()?.replaceAll('_', ' ') ?? entry.action;
}

/** `Priya Shah booked Board Room 03/12/2026 10:00–12:00 for Jordan Lee`, as its parts. */
export function sentenceOf(entry: ActivityEntry): Sentence {
  const slot = slotOf(entry.changes);
  const label = entry.entityLabel ?? entry.entityType;
  const subject = slot && label.endsWith(` ${slot}`) ? label.slice(0, -slot.length - 1) : label;
  return { actor: entry.actor?.name ?? SYSTEM, verb: verbOf(entry), subject, slot, forWhom: entry.onBehalfOf?.name ?? null };
}

/** A change's field as a label: `start` → `Start`, `isDriver` → `Is driver`. */
export function fieldWords(field: string): string {
  const spaced = field.replace(/([a-z])([A-Z])/g, '$1 $2').replaceAll('_', ' ').toLowerCase();
  return spaced.charAt(0).toUpperCase() + spaced.slice(1);
}

/** A before or after value as people read it: an instant in London time, anything else as sent; null (none) is null. */
export function valueWords(value: unknown): string | null {
  if (value === null || value === undefined) return null;
  const text = String(value);
  return INSTANT.test(text) ? formatDateTime(text) : text;
}

export const CHANNEL_WORDS: Readonly<Record<Channel, string>> = { Ui: 'UI', Api: 'API', Assistant: 'Assistant', System: SYSTEM };

export const CHANNEL_ICONS: Readonly<Record<Channel, string>> = { Ui: 'user', Api: 'shield', Assistant: 'bot', System: 'shield' };

/** The words a person picks an entity by (AUDIT-2), and the API's entity type each asks for. */
export const ENTITY_CHOICES: readonly { label: string; wire: EntityType; member: boolean }[] = [
  { label: 'Booking', wire: 'Booking', member: true },
  { label: 'Catering order', wire: 'CateringOrder', member: true },
  { label: 'Block', wire: 'Block', member: false },
  { label: 'User', wire: 'User', member: false },
];

/** The actions a person picks by (AUDIT-2), and the API's action each asks for. */
export const ACTION_CHOICES: readonly { label: string; wire: string; member: boolean }[] = [
  { label: 'Booking created', wire: 'booking.created', member: true },
  { label: 'Booking cancelled', wire: 'booking.cancelled', member: true },
  { label: 'Booking released', wire: 'booking.released', member: true },
  { label: 'Catering ordered', wire: 'catering.ordered', member: true },
  { label: 'Block created', wire: 'block.created', member: false },
  { label: 'User deactivated', wire: 'user.deactivated', member: false },
];

export const CHANNEL_CHOICES: readonly { label: string; wire: Channel }[] = [
  { label: 'UI', wire: 'Ui' },
  { label: 'Assistant', wire: 'Assistant' },
  { label: 'System', wire: 'System' },
];
