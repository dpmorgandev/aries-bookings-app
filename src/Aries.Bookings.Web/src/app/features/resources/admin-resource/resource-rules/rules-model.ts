import type { ConstraintSet } from '../../../../core/api/constraints.service';

// The rules form (CON-1..9) as the admin sees it, and how it becomes the ConstraintSet the API takes. Hours and days
// are what a person types; the wire is minutes and ISO weekdays (api-contract C8.5). The model only converts: it
// decides nothing about what a rule means (web-architecture C4.3).

export const WEEKDAYS: readonly string[] = ['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun'];

export type WhoMayBookChoice = '' | 'driver' | 'Admin';

/** What the form shows: numbers as typed (blank means none), the open days Mon…Sun, the window's times. */
export interface RulesModel {
  maxHours: string;
  noticeHours: string;
  horizonDays: string;
  days: readonly boolean[];
  opens: string;
  closes: string;
  who: WhoMayBookChoice;
  bufferMinutes: string;
  quota: string;
  requiresApproval: boolean;
}

export type RulesField = keyof RulesModel;

const MINUTES_PER_HOUR = 60;

const typed = (value: number | null, perUnit = 1): string => (value === null ? '' : String(value / perUnit));

function whoOf(set: ConstraintSet | null): WhoMayBookChoice {
  const who = set?.whoMayBook;
  if (who?.requiredFlag === 'driver') return 'driver';
  return who?.allowedRoles?.length === 1 && who.allowedRoles[0] === 'Admin' ? 'Admin' : '';
}

/** The form for `own` where it sets a value, else for `fallback` (the type defaults a resource's own set leaves
 * unset); the type's own form passes no fallback. */
export function modelOf(own: ConstraintSet, fallback: ConstraintSet | null): RulesModel {
  const window = own.availabilityWindow ?? fallback?.availabilityWindow ?? null;
  return {
    maxHours: typed(own.maxDurationMinutes ?? fallback?.maxDurationMinutes ?? null, MINUTES_PER_HOUR),
    noticeHours: typed(own.minNoticeMinutes ?? fallback?.minNoticeMinutes ?? null, MINUTES_PER_HOUR),
    horizonDays: typed(own.horizonDays ?? fallback?.horizonDays ?? null),
    days: WEEKDAYS.map((_, index) => window?.days.includes(index + 1) ?? false),
    opens: window?.opens ?? '',
    closes: window?.closes ?? '',
    who: whoOf(own.whoMayBook ? own : fallback),
    bufferMinutes: typed(own.bufferMinutes ?? fallback?.bufferMinutes ?? null),
    quota: typed(own.quota ?? fallback?.quota ?? null),
    requiresApproval: own.requiresApproval || (fallback?.requiresApproval ?? false),
  };
}

/** A typed number as the wire's, or null when blank. A value that is not a number is null too; the screen refuses it
 * beforehand (`unreadable`). */
function numberOf(typedValue: string, perUnit = 1): number | null {
  const value = Number(typedValue);
  return typedValue.trim() === '' || Number.isNaN(value) ? null : Math.round(value * perUnit);
}

/** The fields whose text is not a number the form can send. */
export function unreadable(model: RulesModel): RulesField[] {
  const numbers: RulesField[] = ['maxHours', 'noticeHours', 'horizonDays', 'bufferMinutes', 'quota'];
  return numbers.filter((field) => {
    const text = String(model[field]).trim();
    return text !== '' && (Number.isNaN(Number(text)) || Number(text) < 0);
  });
}

const changed = (field: RulesField, now: RulesModel, shown: RulesModel): boolean => JSON.stringify(now[field]) !== JSON.stringify(shown[field]);

function windowOf(now: RulesModel): ConstraintSet['availabilityWindow'] {
  const days = WEEKDAYS.flatMap((_, index) => (now.days[index] ? [index + 1] : []));
  return days.length === 0 ? null : { days, opens: now.opens, closes: now.closes };
}

function whoMayBookOf(choice: WhoMayBookChoice): ConstraintSet['whoMayBook'] {
  if (choice === 'driver') return { allowedRoles: null, requiredFlag: 'driver' };
  return choice === 'Admin' ? { allowedRoles: ['Admin'], requiredFlag: null } : null;
}

/** The scope's own set with only what the admin changed from what the form showed: a value shown from a default and
 * left alone stays as it was in `own` (null stays null). */
export function setOf(own: ConstraintSet, now: RulesModel, shown: RulesModel): ConstraintSet {
  const set: ConstraintSet = { ...own };
  if (changed('maxHours', now, shown)) set.maxDurationMinutes = numberOf(now.maxHours, MINUTES_PER_HOUR);
  if (changed('noticeHours', now, shown)) set.minNoticeMinutes = numberOf(now.noticeHours, MINUTES_PER_HOUR);
  if (changed('horizonDays', now, shown)) set.horizonDays = numberOf(now.horizonDays);
  if (changed('days', now, shown) || changed('opens', now, shown) || changed('closes', now, shown)) set.availabilityWindow = windowOf(now);
  if (changed('who', now, shown)) set.whoMayBook = whoMayBookOf(now.who);
  if (changed('bufferMinutes', now, shown)) set.bufferMinutes = numberOf(now.bufferMinutes);
  if (changed('quota', now, shown)) set.quota = numberOf(now.quota);
  if (changed('requiresApproval', now, shown)) set.requiresApproval = now.requiresApproval;
  return set;
}

export const WHO_CHOICES: readonly { value: WhoMayBookChoice; label: string }[] = [
  { value: '', label: 'Everyone' },
  { value: 'driver', label: 'Drivers only' },
  { value: 'Admin', label: 'Admins only' },
];

/** The fields that carry a hint and a rule chip beneath them. */
export type HintField = 'max' | 'notice' | 'horizon' | 'days' | 'opens' | 'closes' | 'who' | 'buffer' | 'quota' | 'approval';

export const RULE_OF: Record<HintField, string> = {
  max: 'CON-1', notice: 'CON-2', horizon: 'CON-3', days: 'CON-4', opens: 'CON-4', closes: 'CON-4', who: 'CON-6', buffer: 'CON-7',
  quota: 'CON-8', approval: 'CON-9',
};

const FIELD_OF: Record<HintField, RulesField> = {
  max: 'maxHours', notice: 'noticeHours', horizon: 'horizonDays', days: 'days', opens: 'opens', closes: 'closes', who: 'who',
  buffer: 'bufferMinutes', quota: 'quota', approval: 'requiresApproval',
};

const IS_SET: Record<HintField, (set: ConstraintSet) => boolean> = {
  max: (set) => set.maxDurationMinutes !== null,
  notice: (set) => set.minNoticeMinutes !== null,
  horizon: (set) => set.horizonDays !== null,
  days: (set) => set.availabilityWindow !== null,
  opens: (set) => set.availabilityWindow !== null,
  closes: (set) => set.availabilityWindow !== null,
  who: (set) => set.whoMayBook !== null,
  buffer: (set) => set.bufferMinutes !== null,
  quota: (set) => set.quota !== null,
  approval: (set) => set.requiresApproval,
};

const SHOWN_AS: Record<HintField, (model: RulesModel) => string> = {
  max: (model) => (model.maxHours ? `${model.maxHours} h` : 'none'),
  notice: (model) => (model.noticeHours ? `${model.noticeHours} h` : 'none'),
  horizon: (model) => (model.horizonDays ? `${model.horizonDays} days` : 'none'),
  days: (model) => WEEKDAYS.filter((_, index) => model.days[index]).join(', ') || 'none',
  opens: (model) => model.opens || 'none',
  closes: (model) => model.closes || 'none',
  who: (model) => WHO_CHOICES.find((choice) => choice.value === model.who)?.label ?? 'none',
  buffer: (model) => (model.bufferMinutes ? `${model.bufferMinutes} min` : 'none'),
  quota: (model) => model.quota || 'none',
  approval: (model) => (model.requiresApproval ? 'needed' : 'not needed'),
};

const LABEL_OF: Record<HintField, string> = {
  max: 'Max', notice: 'Notice', horizon: 'Horizon', days: 'Open days', opens: 'Opens', closes: 'Closes', who: 'Who may book', buffer: 'Gap',
  quota: 'Quota', approval: 'Approval',
};

/** "Max 4 h to 2 h": each field the admin changed, from what it showed to what it shows now. */
export function changesOf(now: RulesModel, shown: RulesModel): string[] {
  return (Object.keys(FIELD_OF) as HintField[])
    .filter((field) => changed(FIELD_OF[field], now, shown))
    .map((field) => `${LABEL_OF[field]} ${SHOWN_AS[field](shown)} to ${SHOWN_AS[field](now)}`);
}

/** What the hint under a field needs to say where its value comes from. */
export interface HintContext {
  scope: 'resource' | 'type';
  /** The scope's own set: the resource's, or the type's defaults. */
  own: ConstraintSet;
  /** The type defaults a resource's own set leaves unset. */
  defaults: ConstraintSet | null;
  now: RulesModel;
  shown: RulesModel;
  resourceName: string;
  /** `Room`; lower-cased for running text. */
  typeName: string;
}

/** "Set for Board Room", "Room default", "None set", or for a type's change "Was 4 h, the room default". */
export function hintOf(field: HintField, context: HintContext): string {
  const { scope, own, defaults, now, shown, resourceName, typeName } = context;
  const typeWord = typeName.toLowerCase();
  if (scope === 'resource') {
    if (IS_SET[field](own)) return `Set for ${resourceName}`;
    return defaults && IS_SET[field](defaults) ? `${typeName} default` : 'None set';
  }
  if (changed(FIELD_OF[field], now, shown)) return `Was ${SHOWN_AS[field](shown)}, the ${typeWord} default`;
  return IS_SET[field](own) ? `${typeName} default` : `None set for ${typeWord}s`;
}
