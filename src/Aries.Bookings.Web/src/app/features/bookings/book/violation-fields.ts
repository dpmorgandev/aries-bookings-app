import type { Violation } from '../../../core/problem/problem';

// BOOK-3: one 422 lists every violation. Each is shown beside the field a person fixes it in; the words are the API's.
// This only places the API's word. It decides nothing about whether a rule holds (web-architecture C4.3).

/** The form fields a refused rule can sit beside (`bk-<name>` is the control's id). */
export type BookingField = 'date' | 'start' | 'end' | 'people' | 'title' | 'cat-item' | 'cat-head';

/** The field `violation` is shown beside, or null when it belongs to the booking as a whole (CON-6, CON-7, CON-8,
 * BOOK-2, RES-2), which the rules panel answers. CON-2 is the catering's own notice when the catering was asked for
 * and the API's words are about the catering; otherwise the booking's. */
export function fieldOfViolation(violation: Violation, withCatering: boolean): BookingField | null {
  switch (violation.ruleId) {
    case 'CON-1':
    case 'CON-4':
      return 'end';
    case 'CON-2':
      return withCatering && violation.detail.startsWith('Catering') ? 'cat-item' : 'start';
    case 'CON-3':
      return 'date';
    case 'CON-5':
      return 'people';
    default:
      return null;
  }
}
