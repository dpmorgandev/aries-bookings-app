import { asAnEnUsBrowserInNewYork } from '../../../../testing/screen-harness';
import { valueWords } from './activity-words';

// F6/2 (F6-2.3): an activity change's before and after values as people read them. An instant the API sent is shown in
// London time (UX-1) through core/time's formatIfInstant; anything else comes back as sent, and none (null) stays null.
// 2026-12-03T10:00:00Z is seed 968's start (GMT); 2026-07-01T09:15:00Z is a BST instant; 'Refit: new screen' is seed
// 818's reason. The browser is en-US in New York, so a value read in the browser's own zone fails.
describe('activity-words · valueWords', () => {
  asAnEnUsBrowserInNewYork();

  it('AUDIT-2 · F6-2.3 · valueWords shows the GMT instant 2026-12-03T10:00:00Z as 03/12/2026 10:00', () => {
    expect(valueWords('2026-12-03T10:00:00Z')).toBe('03/12/2026 10:00');
  });

  it('AUDIT-2 · F6-2.3 · valueWords shows the BST instant 2026-07-01T09:15:00Z as 01/07/2026 10:15', () => {
    expect(valueWords('2026-07-01T09:15:00Z')).toBe('01/07/2026 10:15');
  });

  it('AUDIT-2 · F6-2.3 · valueWords gives Refit: new screen back unchanged', () => {
    expect(valueWords('Refit: new screen')).toBe('Refit: new screen');
  });

  it('AUDIT-2 · F6-2.3 · valueWords gives the bare time 10:00 back unchanged', () => {
    expect(valueWords('10:00')).toBe('10:00');
  });

  it('AUDIT-2 · F6-2.3 · valueWords gives 6 back unchanged', () => {
    expect(valueWords('6')).toBe('6');
  });

  it('AUDIT-2 · F6-2.3 · valueWords gives null (no value) back as null', () => {
    expect(valueWords(null)).toBeNull();
  });

  it('AUDIT-2 · F6-2.3 · valueWords across the spring change: 2026-03-29T01:00:00Z is 29/03/2026 02:00 BST', () => {
    expect(valueWords('2026-03-29T00:59:00Z')).toBe('29/03/2026 00:59');
    expect(valueWords('2026-03-29T01:00:00Z')).toBe('29/03/2026 02:00');
  });

  it('AUDIT-2 · F6-2.3 · valueWords across the autumn change: 2026-10-25T00:30:00Z and 01:30:00Z both read 25/10/2026 01:30', () => {
    expect(valueWords('2026-10-25T00:30:00Z')).toBe('25/10/2026 01:30');
    expect(valueWords('2026-10-25T01:30:00Z')).toBe('25/10/2026 01:30');
  });

  // core/time's rule, through valueWords: a date-time with no offset names no instant, so it is not read in the
  // browser's own zone (New York here, which would show 15:00).
  it('AUDIT-2 · F6-2.3 · valueWords gives a date-time with no offset, 2026-12-03T10:00:00, back unchanged', () => {
    expect(valueWords('2026-12-03T10:00:00')).toBe('2026-12-03T10:00:00');
  });
});

// F6/6 (F6-6.2): a change's value can be free text a Member typed (a booking title, a reason) shaped like an instant
// but naming no real date. valueWords gives it back as sent, as its own comment says, and never throws.
describe('activity-words · valueWords on text shaped like an instant that is no real date', () => {
  asAnEnUsBrowserInNewYork();

  it('AUDIT-2 · F6-6.2 · valueWords gives 9999-99-99T99:99Z back unchanged and does not throw', () => {
    let shown: string | null | undefined;
    expect(() => (shown = valueWords('9999-99-99T99:99Z'))).not.toThrow();
    expect(shown).toBe('9999-99-99T99:99Z');
  });
});
