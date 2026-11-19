import { AbstractControl } from '@angular/forms';
import { ApiProblem } from './problem';

// web-architecture C7: which problems belong beside a form field. The words are always the API's, except for the
// shape checks (required, number) that a form makes before it sends anything.

/** A refusal tied to one form control: a failed shape check, a 409 whose rule names a field, or an entry of a 400's
 * `errors{}`. */
export interface FieldIssue {
  /** The form control's name (`email`, `seats`). */
  field: string;
  message: string;
}

/** `$.email` → `email`; `$.features[0]` → `features`. */
function controlName(jsonPath: string): string {
  const name = jsonPath.replace(/^\$\./, '').replace(/\[.*$/, '');
  return name.charAt(0).toLowerCase() + name.slice(1);
}

/** The refusals of `problem` that belong beside a field: a 409 for a rule in `ruleFields` (rule ID → control name),
 * and every 400 `errors{}` entry by its field. Anything else is not field-bound and comes back empty. */
export function fieldIssues(problem: ApiProblem, ruleFields: Readonly<Record<string, string>>): FieldIssue[] {
  if (problem.status === 409 && problem.ruleId && problem.detail) {
    const field = ruleFields[problem.ruleId];
    return field ? [{ field, message: problem.detail }] : [];
  }
  if (problem.status !== 400) return [];
  return Object.entries(problem.errors).flatMap(([path, messages]) => messages.map((message) => ({ field: controlName(path), message })));
}

/** A 409 BOOK-1: the slot is taken (api-contract C2.5, BOOK-9). */
export function isBookingClash(problem: ApiProblem): boolean {
  return problem.status === 409 && problem.ruleId === 'BOOK-1';
}

/** An in-page link (`#signin-email`) that moves focus to its target. The app's `<base href="/">` would make a bare
 * `#fragment` href leave the page, so the click is handled here instead. */
export function goTo(event: Event, id: string): void {
  event.preventDefault();
  const target = document.getElementById(id);
  if (!target) return;
  target.scrollIntoView?.();
  const control = target.matches('input, select, textarea, button') ? target : target.querySelector<HTMLElement>('input, select, textarea, button');
  (control ?? target).focus();
}

/** One issue for each control of `controls` that fails its shape checks, worded by `messages` (control name → words). */
export function shapeIssues(controls: Readonly<Record<string, AbstractControl>>, messages: Readonly<Record<string, string>>): FieldIssue[] {
  return Object.entries(controls)
    .filter(([name, control]) => control.invalid && messages[name] !== undefined)
    .map(([name]) => ({ field: name, message: messages[name] }));
}
