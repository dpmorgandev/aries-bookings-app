# 20 · designer · F11 · kit change · round 5 (review round 1 R3)

Node: F11 · App shell
Worktree: .claude/worktrees/F11 (HEAD 751829b)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| A11Y-1 | MUST | Accessible to WCAG 2.2 AA | Contrast, visible focus, 24 px targets, reduced motion, keyboard use, labelled errors; checked by the kit and screens audits and the UI check (ruled Q7, 2026-11-17). |
| USER-2 | MUST | Users sign in and see only what their role allows | **Ruled D3 (2026-11-17):** seeded accounts with a password; the API issues a token carrying the user's role, and every route checks it (401 not signed in, 403 wrong role). The login page has a **"sign in as" demo picker** (Admin, Member) so reviewers can try both roles in one click. No SSO (mocked, see OUT-2); the README names real company sign-in as the next step. Token format and storage: the specs decide. |

## Acceptance

The signed shell pages (`docs/design/screens/*/*.html`) draw `.k-app-shell` straight under `body`, with the bar edge
to edge and no body margin; sign-in draws `main.s-page` straight under `body`. In the Angular app both sit inside
`app-root` (the shell one level further, in `app-shell`'s host), so the body rules never match. David ruled
(2026-11-20, `tests/ratchet.rulings.txt`) to fix it now: every page moves by the 8 px user-agent body margin, and the
QA shots after this change are the new baselines.

## Task

Review round 1's R3 (`docs/trace/F11/verdicts/1-reviewer.json`, the P2 at `kit/css/data-assistant.css:130`) and the
investigator's notes in `docs/trace/F11/findings/4.json`. In `src/Aries.Bookings.Web/src/app/kit/css/`:

1. Make the page-level rules for the app-shell (`body:has(> .k-app-shell)` and `body > .k-app-shell`, ~:130-135) and
   for a page drawn without the shell (`body:has(> .s-page)`, ~:96) also match when the element sits inside the
   Angular app (`app-root`, and the shell inside its component host), so the app's body has no margin and the shell
   gets its min-height, exactly as on the signed pages. The signed HTML pages must still render as before.
2. Reword the two lines that contradict the signed shell pages: the kit comment at ~:92 that lists not-found as a page
   drawn without the shell (its signed pages draw the shell), and `docs/design/screens/_preamble.md:357` "`<main>`
   carries `s-page`", which holds only for a page with no shell.

No component styles, no change to tokens or other kit parts, no screen template. Then, in
`tests/Aries.Bookings.Web.UiCheck`, run `npx -y -p node@24 npm run e2e -- --ignore-snapshots` and report its counts,
plus `npm run build` in `src/Aries.Bookings.Web`. Say in notes the body margin and the shell bar's box at 1440 on
/bookings before and after. Nothing staged or committed.

## Reply: one JSON object as your agent file says
