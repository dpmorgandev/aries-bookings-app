import { BrowserContext, Page, test } from '@playwright/test';
import { ParityOptions, expectParity, regionsInScope, shoot } from '../parity';
import { WIDTHS, accessibilityProblems, preparePage } from './app';

/** Reaches one state of a screen on a fresh page and returns once the state is on screen. */
export type Reach = (page: Page) => Promise<void>;

const HEIGHT: Record<number, number> = { 1440: 900, 390: 844 };

/**
 * e2e C1 for one screen: a parity test per state × width, titled `<screen> · <state> · <width>`, each reaching the
 * state on the seeded app, calling expectParity and ending with the pixel shot. A later node that adds states or
 * regions to the screen adds entries to `states`; the existing ones stay as they are.
 */
export function parityTests(screen: string, states: Record<string, Reach>, options: ParityOptions = {}) {
  const inScope = regionsInScope(screen);
  for (const width of WIDTHS) {
    for (const [state, reach] of Object.entries(states)) {
      test(`${screen} · ${state} · ${width}`, async ({ page }) => {
        await preparePage(page);
        await reach(page);
        await expectParity(page, screen, state, inScope, options);
        await shoot(page, screen, state, width);
      });
    }
  }
}

/** e2e C1, A11Y-1: every state at both widths, each on a fresh page; the problems found, one line each. The
 * `A11Y-1 · <screen> · axe` test itself is written in the screen's spec (rule coverage reads titles there). */
export async function accessibilityOfEveryState(context: BrowserContext, screen: string, states: Record<string, Reach>): Promise<string[]> {
  test.setTimeout(Object.keys(states).length * WIDTHS.length * 30_000);
  const problems: string[] = [];
  for (const width of WIDTHS) {
    for (const [state, reach] of Object.entries(states)) {
      const page = await context.newPage();
      try {
        await page.setViewportSize({ width, height: HEIGHT[width] });
        await preparePage(page);
        await reach(page);
        problems.push(...(await accessibilityProblems(page, `${screen} · ${state} · ${width}`)));
      } finally {
        await page.close();
      }
    }
  }
  return problems;
}
