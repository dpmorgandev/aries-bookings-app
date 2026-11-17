---
name: angular-web
description: How the Angular app is written - standalone components, signals, OnPush, typed reactive forms, no business logic in components, UX-1 dates, UX-2 busy writes, UX-3 session cache, accessibility, kit-only screens. Preloaded into web-builder, web-tester, reviewer and designer.
user-invocable: false
---

# angular-web

Owning contract: `docs/contracts/web-architecture.md` (C1-C11). Kit rules: `docs/contracts/design-system.md`.
Screen rules: `docs/contracts/screens.md`.

## Shape

- Angular 22.2, zoneless. **Standalone components only**, no `NgModule`.
- `changeDetection: ChangeDetectionStrategy.OnPush` on every component.
- State in `signal()` and `computed()`. RxJS only inside `core/api/*` and where a component subscribes to them.
  No NgRx, no `BehaviorSubject` stores.
- **Typed Reactive Forms.** Validators check shape only (required, number, email). They never repeat a
  business rule.
- `inject()` for dependencies. `input()` / `output()` for component I/O.

## Folders and imports (lint enforces them)

- `app/kit/**` may import Angular core/common, other kit files and `app/core/time/**`. Nothing else.
- `app/features/**` may import the kit's index and `app/core/**`, never another feature's folder.
- `app/core/**` may import Angular and `rxjs`, never features or kit.
- `app/core/time/**` imports nothing.

## No business logic in components (web-architecture C4.3)

Screens call `core/api` services and show the result. The UI never checks overlaps, constraints, quotas,
roles-for-rules or utilisation maths. It shows what the API returns: rules text (CON-10), violations
(API-2, BOOK-3), alternatives (BOOK-9), the nudge (UTIL-4). If the UI needs a number, the API computes it.

## UX-1: dates and times

- **Every** date and time shown goes through `core/time/london-time.ts` (`formatDate` → `24/11/2026`,
  `formatTime` → `14:00`, `formatDateTime`, `parseUkDate`, `toUtcInstant`, `toLondonParts`), in templates via
  the `londonDate` and `londonTime` pipes.
- Banned: `DatePipe`, `formatDate` from `@angular/common`, `toLocale*String`, any `Intl` outside
  `core/time/`, and native `type="date"`, `type="time"`, `type="datetime-local"` inputs.
- Date entry is the kit's `ab-date-field` (dd/mm/yyyy whatever the browser locale); time is `ab-time-field`
  (24-hour, 15-minute steps). The API stays ISO 8601 UTC.

## UX-2: pessimistic writes

- Every write goes through `writeAction((key) => service.create(body, key))`, which gives `busy` and `run()`.
- The control is `ab-button [busy]="save.busy()"`: `disabled` and `aria-busy="true"` while in flight.
  A second `run()` while busy sends nothing. No `retry()` on writes.
- **No optimistic updates.** The screen changes only from the server's response or a fresh `GET`.
- Reads show a loading state: the region gets `aria-busy="true"` and a skeleton or spinner.
- The idempotency key is made by `writeAction` and kept after status 0, 502, 503, 504 (API-5).

## UX-3: reference data through the session cache

- `core/cache/session-cache.ts` caches only `me`, `resources`, `rules:<resourceId>`, `catering-items`.
- Never cached: availability, search, bookings, activity, utilisation, demo accounts, assistant calls.
- Any 2xx non-`GET` `/api/...` response clears it; sign-out clears it. Nothing in `localStorage`.

## Errors reach the user (C7)

422 → `ab-violation-list` (every violation "detail · RULE-ID") then `ab-alternatives` if any. 409 → the
conflict panel with the clash in London time, then alternatives; one click books one (BOOK-9). 400 → each
`errors{}` entry by its field. 403, 404, 429 as the contract says. Other → a banner with `traceId`.
A screen never invents an error message for a rule.

## Accessibility (A11Y-1, WCAG 2.2 AA)

- Every input has a visible label; its error is linked with `aria-describedby`.
- After a failed submit, the error summary takes focus and links to each field.
- Everything works by keyboard. Focus is visible (2 px `--c-focus` outline), never removed, never hidden
  under the top bar or the assistant panel.
- Status is a word and a glyph as well as a colour. **Never colour alone.**
- Pointer targets ≥ 24 × 24 px. Icon-only buttons carry `aria-label`.
- Landmarks: skip link, `header`, `nav`, `main`, `aside` for the assistant. `role="status"` for success,
  `role="log"` for the chat.

## Safety

- **Never `innerHTML`**, `[innerHTML]` or `bypassSecurityTrust*`. The assistant's reply is plain text.
- No secrets in `src/`, no `environment.ts` with any. The only setting is the relative base `/api`.

## Kit-only screens (C4.1, C4.2)

- A screen's template uses `ab-*` components and `k-*` / `s-*` kit classes on native elements, nothing else.
- Screen CSS only lays out (grid, flex, gap, width) with `var(--token)` values. Colour, type and borders
  come from the kit.
- **Props in, markup out**: a kit component has `input()`s and `output()`s only. It injects no service,
  calls no API, reads no router.
- A kit component has no `styles` or `styleUrl`; its host carries `k-<id>`; its template emits the sink
  snippet's parts, classes and ARIA for each state.
- The built DOM carries `data-region`, `data-req` and `data-comp` exactly as the signed pages.
- A missing component is a kit change, never a one-off in a screen.
