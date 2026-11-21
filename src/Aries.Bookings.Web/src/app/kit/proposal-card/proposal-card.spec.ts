import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ids } from '../../../testing/f4-bookings';
import {
  KEW_BOOKING_ID, hampsteadChange, kewConfirmed, kewProposal, kewRejected, poolCarProposal, thamesProposal,
} from '../../../testing/f7-assistant';
import { asAnEnUsBrowserInNewYork, screenOf, words } from '../../../testing/screen-harness';
import type { Proposal, ResourceSummary } from '../api-shapes';
import { ProposalCard, type ProposalRefusal } from './proposal-card';

// design-system C8, C15 (AGENT-3, AGENT-7, UX-2): one assistant proposal as the signed article, its state read from the
// inputs: refusal set, or status Failed or Expired → refused; Confirmed → confirmed; Rejected → declined; Pending and
// busy → confirming; Pending otherwise → proposed. The signed parts are
// docs/design/stylekit/components/proposal-card/*.html and the assistant pages (proposal, change, busy, success,
// violation, clash). Proposals are the design fixture's (testing/f7-assistant.ts); seats are seed.json's.

const asProposal = (p: unknown) => p as Proposal;

const summaryOf = (id: string, name: string, type: string, seats: number): ResourceSummary => ({ id, name, type, seats, plate: null });
const kew = summaryOf(ids.kew, 'Kew', 'Room', 6);
const thames = summaryOf(ids.thames, 'Thames', 'Room', 8);
const hampstead = summaryOf(ids.hampstead, 'Hampstead', 'Room', 4);
const poolCar2 = { ...summaryOf(poolCarProposal.resourceId, 'Pool Car 2', 'Car', 5), plate: 'AR24 BKB' };

const kewPending = asProposal(kewProposal);
const kewBookedHref = `/bookings/${KEW_BOOKING_ID}`;

const variants = ['k-proposal-card--confirmed', 'k-proposal-card--declined', 'k-proposal-card--refused'];

interface Mount {
  proposal: Proposal;
  resource: ResourceSummary | null;
  busy: boolean;
  disabled: boolean;
  refusal: ProposalRefusal | null;
  href: string | null;
}

describe('ab-proposal-card', () => {
  asAnEnUsBrowserInNewYork();

  let fixture: ComponentFixture<ProposalCard>;
  let s: ReturnType<typeof screenOf<ProposalCard>>;
  let confirmed: Proposal[];
  let dismissed: Proposal[];
  let opens: number;

  async function mount(set: Partial<Mount> = {}) {
    fixture = TestBed.createComponent(ProposalCard);
    fixture.componentRef.setInput('proposal', set.proposal ?? kewPending);
    fixture.componentRef.setInput('resource', set.resource === undefined ? kew : set.resource);
    fixture.componentRef.setInput('busy', set.busy ?? false);
    fixture.componentRef.setInput('disabled', set.disabled ?? false);
    fixture.componentRef.setInput('refusal', set.refusal ?? null);
    fixture.componentRef.setInput('href', set.href ?? null);
    s = screenOf(fixture);
    confirmed = [];
    dismissed = [];
    opens = 0;
    fixture.componentInstance.confirm.subscribe((p) => confirmed.push(p));
    fixture.componentInstance.dismiss.subscribe((p) => dismissed.push(p));
    fixture.componentInstance.opened.subscribe(() => (opens += 1));
    await s.settle();
  }

  async function set(name: keyof Mount, value: unknown) {
    fixture.componentRef.setInput(name, value);
    await s.settle();
  }

  const part = (name: string) => s.host().querySelector<HTMLElement>(`.k-proposal-card__${name}`);
  const text = (name: string) => words(part(name));
  const actionButtons = () => [...(part('actions')?.querySelectorAll<HTMLButtonElement>('button') ?? [])];
  const allButtons = () => [...s.host().querySelectorAll<HTMLButtonElement>('button')];
  const confirmButton = () => s.mustFind(actionButtons()[0], 'the Confirm button');
  const dismissButton = () => s.mustFind(actionButtons()[1], 'the Dismiss button');
  const openUntil = () => [...(part('facts')?.querySelectorAll<HTMLElement>('.k-num') ?? [])].map((el) => words(el));
  const chips = () => [...(part('reason')?.querySelectorAll<HTMLElement>('.k-rule-chip') ?? [])];
  const link = () => s.mustFind(part('actions')?.querySelector<HTMLAnchorElement>('a.k-link'), 'the booked link');
  const otherVariants = (keep: string | null) => variants.filter((v) => v !== keep && s.host().classList.contains(v));

  /** The root carries `k-proposal-card` and the state's variant; the article (the host by role, or the element the
   * host renders) is labelled by the summary, which shows as the server wrote it. */
  function expectCard(state: string, variant: string | null, kind: string, summary: string) {
    expect(s.host().classList.contains('k-proposal-card')).toBe(true);
    expect(s.host().getAttribute('data-comp')).toBe(`proposal-card · pattern · ${state}`);
    if (variant) expect(s.host().classList.contains(variant), variant).toBe(true);
    expect(otherVariants(variant)).toEqual([]);
    const article = s.mustFind(s.host().matches('article, [role="article"]') ? s.host() : s.host().querySelector('article'), 'the article');
    const sum = s.mustFind(part('summary'), 'the summary');
    expect(sum.id).not.toBe('');
    expect(article.getAttribute('aria-labelledby')).toBe(sum.id);
    expect(sum.classList.contains('k-num')).toBe(true);
    expect(words(sum)).toBe(summary);
    expect(text('kind')).toBe(kind);
  }

  /** Status is a word and a glyph as well as a colour (A11Y-1); the outcomes are announced (role="status"). */
  function expectStatus(word: string, icon: string, announced: boolean) {
    const status = s.mustFind(part('status'), 'the status');
    expect(status.parentElement?.classList.contains('k-proposal-card__head')).toBe(true);
    expect(words(status)).toBe(word);
    const glyph = s.mustFind(status.querySelector<HTMLElement>('.k-icon[aria-hidden="true"]'), 'the status glyph');
    expect(glyph.getAttribute('data-icon')).toBe(icon);
    expect(status.getAttribute('role')).toBe(announced ? 'status' : null);
  }

  /** The fit figure: the proposal's attendees over the resource's seats. */
  function expectFit(people: number, seats: number) {
    const fit = s.mustFind(part('fit'), 'the fit figure');
    expect(words(fit.querySelector(':scope > span:first-child'))).toBe(String(people));
    expect(text('seats')).toBe(`/ ${seats}`);
    expect(text('unit')).toBe('people / seats');
  }

  function expectNoButtons() {
    expect(allButtons()).toEqual([]);
  }

  // --- proposed ----------------------------------------------------------------------------------------------------

  it('AGENT-3 · proposed: New booking, Waiting for you, the summary as written, 6 / 6, Open until 10:10, Confirm booking and Dismiss', async () => {
    await mount();

    expectCard('proposed', null, 'New booking', 'Kew · 24/11/2026 14:00–15:00 · 6 people');
    expectStatus('Waiting for you', 'hourglass', false);
    expectFit(6, 6);
    expect(openUntil()).toEqual(['Open until 10:10']);
    expect(actionButtons()).toHaveLength(2);
    const confirm = confirmButton();
    expect(confirm.type).toBe('button');
    expect(confirm.classList.contains('k-button')).toBe(true);
    expect(confirm.classList.contains('k-button--primary')).toBe(true);
    expect(words(confirm)).toBe('Confirm booking');
    expect(confirm.querySelector('.k-icon[data-icon="check"][aria-hidden="true"]')).not.toBeNull();
    expect(confirm.disabled).toBe(false);
    expect(confirm.getAttribute('aria-busy')).toBeNull();
    expect(confirm.querySelector('.k-spinner')).toBeNull();
    const dismiss = dismissButton();
    expect(dismiss.type).toBe('button');
    expect(dismiss.classList.contains('k-button')).toBe(true);
    expect(dismiss.classList.contains('k-button--primary')).toBe(false);
    expect(words(dismiss)).toBe('Dismiss');
    expect(dismiss.disabled).toBe(false);
    expect(dismiss.getAttribute('aria-busy')).toBeNull();
    expect(part('reason')).toBeNull();
    expect(s.host().querySelector('a')).toBeNull();
  });

  it('UX-1 · proposed: "Open until" is the London time of expiresAt under an en-US browser in New York, in BST too', async () => {
    await mount({ proposal: asProposal({ ...kewProposal, expiresAt: '2027-06-15T09:10:00Z' }) });

    expect(openUntil()).toEqual(['Open until 10:10']);
  });

  it('AGENT-3 · the summary shows as plain text: markup in it is text, not elements', async () => {
    const summary = 'Kew <b>free</b> <img src="x" alt="x"> · 24/11/2026 14:00–15:00 · 6 people';
    await mount({ proposal: asProposal({ ...kewProposal, summary }) });

    const sum = s.mustFind(part('summary'), 'the summary');
    expect(sum.textContent?.trim()).toBe(summary);
    expect(sum.querySelector('b, img')).toBeNull();
  });

  it('AGENT-3 · one click on Confirm emits the proposal, once, and Dismiss emits nothing', async () => {
    await mount();

    confirmButton().click();
    await s.settle();

    expect(confirmed).toEqual([kewPending]);
    expect(dismissed).toEqual([]);
  });

  it('AGENT-3 · one click on Dismiss emits the proposal, once, and Confirm emits nothing', async () => {
    await mount();

    dismissButton().click();
    await s.settle();

    expect(dismissed).toEqual([kewPending]);
    expect(confirmed).toEqual([]);
  });

  // --- confirming (busy, UX-2, C15) --------------------------------------------------------------------------------

  it('UX-2 · confirming: Confirm is disabled with aria-busy="true", the spinner and "Confirming…"; Dismiss is disabled and not busy', async () => {
    await mount({ busy: true });

    expectCard('confirming', null, 'New booking', 'Kew · 24/11/2026 14:00–15:00 · 6 people');
    expectStatus('Waiting for you', 'hourglass', false);
    expectFit(6, 6);
    expect(openUntil()).toEqual(['Open until 10:10']);
    const confirm = confirmButton();
    expect(confirm.disabled).toBe(true);
    expect(confirm.getAttribute('aria-busy')).toBe('true');
    expect(confirm.querySelector('.k-spinner .k-icon[data-icon="loader-circle"][aria-hidden="true"]')).not.toBeNull();
    expect(words(confirm)).toBe('Confirming…');
    const dismiss = dismissButton();
    expect(dismiss.disabled).toBe(true);
    expect(dismiss.getAttribute('aria-busy')).toBeNull();
    expect(dismiss.querySelector('.k-spinner')).toBeNull();
    expect(words(dismiss)).toBe('Dismiss');
  });

  it('UX-2 · Finding F4/9 · while busy a click on either button emits nothing: one confirm for a click, then a second Confirm and a Dismiss', async () => {
    await mount();
    confirmButton().click();
    await s.settle();
    await set('busy', true);

    const confirm = confirmButton();
    const dismiss = dismissButton();
    for (const button of [confirm, dismiss]) {
      button.click();
      button.dispatchEvent(new MouseEvent('click', { bubbles: true, cancelable: true, button: 0 }));
    }
    await s.settle();

    expect(confirmed).toEqual([kewPending]);
    expect(dismissed).toEqual([]);
    expect(confirm.disabled).toBe(true);
    expect(dismiss.disabled).toBe(true);
  });

  it('UX-2 · once the write settles (busy false again) both buttons are enabled with their labels, and Confirm emits again', async () => {
    await mount({ busy: true });
    expect(confirmButton().disabled, 'busy first').toBe(true);

    await set('busy', false);

    expect(s.host().getAttribute('data-comp')).toBe('proposal-card · pattern · proposed');
    expect(confirmButton().disabled).toBe(false);
    expect(confirmButton().getAttribute('aria-busy')).toBeNull();
    expect(words(confirmButton())).toBe('Confirm booking');
    expect(dismissButton().disabled).toBe(false);
    confirmButton().click();
    await s.settle();
    expect(confirmed).toEqual([kewPending]);
  });

  // --- disabled (another write for this proposal is in flight, Finding F4/9) ---------------------------------------

  it('UX-2 · Finding F4/9 · disabled: both buttons are disabled with their usual labels, no aria-busy and no spinner, and a click on either emits nothing', async () => {
    await mount({ disabled: true });

    expectCard('proposed', null, 'New booking', 'Kew · 24/11/2026 14:00–15:00 · 6 people');
    const confirm = confirmButton();
    const dismiss = dismissButton();
    expect(confirm.disabled).toBe(true);
    expect(dismiss.disabled).toBe(true);
    expect(words(confirm)).toBe('Confirm booking');
    expect(words(dismiss)).toBe('Dismiss');
    for (const button of [confirm, dismiss]) {
      expect(button.getAttribute('aria-busy')).toBeNull();
      expect(button.querySelector('.k-spinner')).toBeNull();
    }

    for (const button of [dismiss, confirm]) {
      button.click();
      button.dispatchEvent(new MouseEvent('click', { bubbles: true, cancelable: true, button: 0 }));
    }
    await s.settle();

    expect(confirmed).toEqual([]);
    expect(dismissed).toEqual([]);
  });

  it('UX-2 · disabled, then enabled again: one click on Dismiss emits once', async () => {
    await mount({ disabled: true });
    expect(dismissButton().disabled, 'disabled first').toBe(true);

    await set('disabled', false);
    dismissButton().click();
    await s.settle();

    expect(dismissed).toEqual([kewPending]);
    expect(confirmed).toEqual([]);
  });

  // --- confirmed (only after the server says so) -------------------------------------------------------------------

  it('AGENT-3 · confirmed: the --confirmed variant, Booked (announced), no buttons, and "Open the Kew booking" linking to its page', async () => {
    await mount({ proposal: asProposal(kewConfirmed.proposal), href: kewBookedHref });

    expectCard('confirmed', 'k-proposal-card--confirmed', 'New booking', 'Kew · 24/11/2026 14:00–15:00 · 6 people');
    expectStatus('Booked', 'circle-check', true);
    expectFit(6, 6);
    expect(openUntil()).toEqual([]);
    expectNoButtons();
    expect(words(link())).toBe('Open the Kew booking');
    expect(link().getAttribute('href')).toBe(kewBookedHref);
  });

  async function clickLink(init: MouseEventInit) {
    let prevented = false;
    const seen = (e: Event) => {
      prevented = e.defaultPrevented;
      e.preventDefault();
    };
    document.addEventListener('click', seen);
    link().dispatchEvent(new MouseEvent('click', { bubbles: true, cancelable: true, button: 0, ...init }));
    document.removeEventListener('click', seen);
    await s.settle();
    return prevented;
  }

  it('AGENT-3 · confirmed: a plain left click on the booked link emits opened once and leaves navigation to the screen', async () => {
    await mount({ proposal: asProposal(kewConfirmed.proposal), href: kewBookedHref });

    const prevented = await clickLink({});

    expect(opens).toBe(1);
    expect(prevented, 'the screen navigates, not the browser').toBe(true);
    expect(confirmed).toEqual([]);
    expect(dismissed).toEqual([]);
  });

  it('AGENT-3 · confirmed: a Ctrl, Cmd, Shift or middle click on the booked link is left to the browser: opened is not emitted', async () => {
    await mount({ proposal: asProposal(kewConfirmed.proposal), href: kewBookedHref });
    expect(link().getAttribute('href')).toBe(kewBookedHref);

    const prevented = [
      await clickLink({ ctrlKey: true }),
      await clickLink({ metaKey: true }),
      await clickLink({ shiftKey: true }),
      await clickLink({ button: 1 }),
    ];

    expect(opens).toBe(0);
    expect(prevented).toEqual([false, false, false, false]);
  });

  // --- declined ----------------------------------------------------------------------------------------------------

  it('AGENT-3 · declined: the --declined variant, Dismissed, no buttons, no link and no "Open until"', async () => {
    await mount({ proposal: asProposal(kewRejected.proposal) });

    expectCard('declined', 'k-proposal-card--declined', 'New booking', 'Kew · 24/11/2026 14:00–15:00 · 6 people');
    expectStatus('Dismissed', 'circle-minus', false);
    expectFit(6, 6);
    expect(openUntil()).toEqual([]);
    expectNoButtons();
    expect(s.host().querySelector('a')).toBeNull();
    expect(part('reason')).toBeNull();
  });

  // --- refused -----------------------------------------------------------------------------------------------------

  it('AGENT-3 · refused (status Failed, CON-6): the --refused variant, Refused (announced), the reason and a violated CON-6 chip, no buttons', async () => {
    await mount({
      proposal: asProposal({ ...poolCarProposal, status: 'Failed' }), resource: poolCar2,
      refusal: { reason: 'Drivers only. 1 rule failed. Nothing was booked.', ruleIds: ['CON-6'] },
    });

    expectCard('refused', 'k-proposal-card--refused', 'New booking', 'Pool Car 2 · 24/11/2026 09:00–13:00 · 2 people');
    expectStatus('Refused', 'ban', true);
    expectFit(2, 5);
    expect(openUntil()).toEqual([]);
    expect(text('reason')).toBe('Drivers only. 1 rule failed. Nothing was booked. CON-6');
    expect(chips().map((c) => words(c))).toEqual(['CON-6']);
    expect(chips()[0]?.classList.contains('k-rule-chip--violated')).toBe(true);
    expect(chips()[0]?.querySelector('.k-icon[data-icon="circle-alert"][aria-hidden="true"]')).not.toBeNull();
    expectNoButtons();
    expect(s.host().querySelector('a')).toBeNull();
  });

  it('AGENT-3 · refused (status Failed, BOOK-1): Thames taken at confirmation, "Nothing was booked. Pick a free time in the table above." and a BOOK-1 chip', async () => {
    await mount({
      proposal: asProposal({ ...thamesProposal, status: 'Failed' }), resource: thames,
      refusal: { reason: 'Nothing was booked. Pick a free time in the table above.', ruleIds: ['BOOK-1'] },
    });

    expectCard('refused', 'k-proposal-card--refused', 'New booking', 'Thames · 24/11/2026 14:00–15:00 · 6 people');
    expectStatus('Refused', 'ban', true);
    expectFit(6, 8);
    expect(text('reason')).toBe('Nothing was booked. Pick a free time in the table above. BOOK-1');
    expect(chips().map((c) => words(c))).toEqual(['BOOK-1']);
    expectNoButtons();
  });

  it('AGENT-3 · refused while still Pending: a refusal set (409 AGENT-3, no longer open) is the refused state with no buttons', async () => {
    await mount({ refusal: { reason: 'This proposal is no longer open. Ask again for a fresh one.', ruleIds: ['AGENT-3'] } });

    expectCard('refused', 'k-proposal-card--refused', 'New booking', 'Kew · 24/11/2026 14:00–15:00 · 6 people');
    expectStatus('Refused', 'ban', true);
    expect(text('reason')).toBe('This proposal is no longer open. Ask again for a fresh one. AGENT-3');
    expect(chips().map((c) => words(c))).toEqual(['AGENT-3']);
    expect(openUntil()).toEqual([]);
    expectNoButtons();
  });

  it('AGENT-3 · refused: every rule ID of the refusal is its own violated chip, in order', async () => {
    await mount({
      proposal: asProposal({ ...poolCarProposal, status: 'Failed' }), resource: poolCar2,
      refusal: { reason: '2 rules failed. Nothing was booked.', ruleIds: ['CON-6', 'BOOK-2'] },
    });

    expect(chips().map((c) => words(c))).toEqual(['CON-6', 'BOOK-2']);
    expect(chips().every((c) => c.classList.contains('k-rule-chip--violated'))).toBe(true);
  });

  it('AGENT-3 · refused (status Expired, no refusal given): the --refused variant, Refused, no buttons and no chips', async () => {
    await mount({ proposal: asProposal({ ...kewProposal, status: 'Expired' }) });

    expectCard('refused', 'k-proposal-card--refused', 'New booking', 'Kew · 24/11/2026 14:00–15:00 · 6 people');
    expectStatus('Refused', 'ban', true);
    expect(openUntil()).toEqual([]);
    expect(chips()).toEqual([]);
    expectNoButtons();
  });

  // --- ChangeBooking (AGENT-7) -------------------------------------------------------------------------------------

  it('AGENT-7 · a change proposal reads "Move booking" and "Confirm change", Hampstead 2 / 4, and Confirm emits it once', async () => {
    const change = asProposal(hampsteadChange);
    await mount({ proposal: change, resource: hampstead });

    expectCard('proposed', null, 'Move booking', 'Hampstead · 25/11/2026 09:00–10:00 → 14:00–15:00 · 2 people');
    expectStatus('Waiting for you', 'hourglass', false);
    expectFit(2, 4);
    expect(openUntil()).toEqual(['Open until 10:10']);
    expect(words(confirmButton())).toBe('Confirm change');
    expect(words(dismissButton())).toBe('Dismiss');

    confirmButton().click();
    await s.settle();
    expect(confirmed).toEqual([change]);
  });

  it('AGENT-7 · a change proposal while busy: "Confirming…" with aria-busy="true", and Dismiss disabled', async () => {
    await mount({ proposal: asProposal(hampsteadChange), resource: hampstead, busy: true });

    expectCard('confirming', null, 'Move booking', 'Hampstead · 25/11/2026 09:00–10:00 → 14:00–15:00 · 2 people');
    expect(words(confirmButton())).toBe('Confirming…');
    expect(confirmButton().getAttribute('aria-busy')).toBe('true');
    expect(dismissButton().disabled).toBe(true);
  });
});
