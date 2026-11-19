import { ComponentFixture } from '@angular/core/testing';
import { afterEach, beforeEach, expect } from 'vitest';

// Shared DOM helpers for screen specs (Vitest, jsdom), and the en-US / America/New_York browser of UX-1. Test code
// only: no app code imports this. Vitest's functions are imported, not global, because tsconfig.app.json type-checks
// this folder with no test types.

export const words = (el: Element | null | undefined) => (el?.textContent ?? '').replace(/\s+/g, ' ').trim();

/** UX-1 "whatever the browser's locale": every Intl.DateTimeFormat made with no locale or zone defaults to en-US in
 * New York for the test, so a screen that leans on the browser's settings shows US dates and fails. Call inside a
 * describe. */
export function asAnEnUsBrowserInNewYork() {
  const real = Intl.DateTimeFormat;
  // Node's own zone too, so a `Date#getHours()` reads New York (the test runs in Node; no Node types here).
  const env = (globalThis as { process?: { env: Record<string, string | undefined> } }).process?.env ?? {};
  const realTz = env['TZ'];
  beforeEach(() => {
    env['TZ'] = 'America/New_York';
  });
  afterEach(() => {
    if (realTz === undefined) delete env['TZ'];
    else env['TZ'] = realTz;
  });
  function usDefault(locales?: string | string[], options?: Intl.DateTimeFormatOptions) {
    return new real(locales ?? 'en-US', { timeZone: 'America/New_York', ...options });
  }
  beforeEach(() => {
    Object.assign(usDefault, { supportedLocalesOf: real.supportedLocalesOf });
    Object.defineProperty(Intl, 'DateTimeFormat', { value: usDefault, configurable: true, writable: true });
  });
  afterEach(() => {
    Object.defineProperty(Intl, 'DateTimeFormat', { value: real, configurable: true, writable: true });
  });
}

/** The DOM of a component fixture, searched the way a person reads it: by region, label and button name. */
export function screenOf<T>(fixture: ComponentFixture<T>) {
  const host = () => fixture.nativeElement as HTMLElement;
  const region = (id: string) => host().querySelector<HTMLElement>(`[data-region="${id}"]`);

  function mustFind<E>(found: E | null | undefined, what: string): E {
    expect(found, what).toBeTruthy();
    return found as E;
  }

  /** The control a visible label names (exactly, after trimming), inside `root`. */
  function findControl(root: ParentNode | null, label: string): HTMLInputElement | null {
    if (!root) return null;
    const tag = [...root.querySelectorAll('label')].find((l) => words(l) === label || words(l).startsWith(`${label} (`));
    if (!tag) return null;
    const forId = tag.getAttribute('for');
    return (forId ? host().querySelector(`#${CSS.escape(forId)}`) : tag.querySelector('input, select, textarea')) as HTMLInputElement | null;
  }

  const control = (root: ParentNode | null, label: string) => mustFind(findControl(root, label), `the control labelled "${label}"`);

  function buttons(root: ParentNode | null, name: RegExp): HTMLButtonElement[] {
    return [...(root?.querySelectorAll('button') ?? [])].filter((b) => name.test(words(b)) || name.test(b.getAttribute('aria-label') ?? ''));
  }

  const button = (root: ParentNode | null, name: RegExp) => mustFind(buttons(root, name)[0], `a button ${name}`);

  function links(root: ParentNode | null, name: RegExp): HTMLAnchorElement[] {
    return [...(root?.querySelectorAll('a') ?? [])].filter((a) => name.test(words(a)));
  }

  /** Types `value` as a person does: the input's value, then input, change and blur. */
  function type(el: HTMLInputElement | HTMLTextAreaElement | HTMLSelectElement, value: string) {
    el.value = value;
    el.dispatchEvent(new Event('input', { bubbles: true }));
    el.dispatchEvent(new Event('change', { bubbles: true }));
    el.dispatchEvent(new FocusEvent('blur'));
    el.dispatchEvent(new FocusEvent('focusout', { bubbles: true }));
  }

  /** The text of the elements an input's `aria-describedby` names. */
  function describedBy(el: Element): string {
    return (el.getAttribute('aria-describedby') ?? '').split(/\s+/).filter(Boolean)
      .map((id) => words(host().querySelector(`#${CSS.escape(id)}`))).join(' ');
  }

  async function settle() {
    fixture.detectChanges();
    await fixture.whenStable();
    fixture.detectChanges();
  }

  return { host, region, mustFind, findControl, control, buttons, button, links, type, describedBy, settle };
}

/** `2026-11-24T14:00:00Z` and `2026-11-24T14:00:00.000Z` are one instant; compare instants, not their spelling. */
export const instant = (value: unknown) => (typeof value === 'string' && !Number.isNaN(Date.parse(value)) ? new Date(value).toISOString() : value);
