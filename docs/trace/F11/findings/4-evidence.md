# F11 finding 4 · evidence

Source: blind review round 1, `docs/trace/F11/verdicts/1-reviewer.json` (FAIL), head_sha
d49785b3e88a5646932eef97d0e50269e9a18136, packet `docs/trace/F11/packet-1.md`. Security round 1 passed
(`verdicts/1-security.json`).

```text
2026-11-20T03:10:19Z · review-1 · verdicts/1-reviewer.json FAIL (P1 R1 doubled s-page frame inside the shell's main; P2 R2 router options, R3 kit selectors) · verdicts/1-security.json PASS · head_sha d49785b · patch-id 357ca7add3a169015af0b098f6380ca40ae7365e · exit 1 · HEAD d49785b
```

R1 (P1, A11Y-1), verbatim from the verdict:

> what: The eight screens' roots are now div.s-page (id main-<screen>) inside the shell's main. No signed shell page
> has this, and it applies the frame's padding and max-width twice.
>
> why: The kit says s-page is the frame for a page drawn without the app-shell, the same frame as
> k-app-shell__main (kit/css/data-assistant.css:92-106, 290-297). Every signed shell page puts s-stack-loose straight
> inside main.k-app-shell__main; only sign-in uses s-page. That is screens C3 composition and design-system C7. The
> same wrapper is at find.html:14, book.html:24, booking.html:23, not-found.html:1, admin-resource.html:49,
> admin-resources.html:11 and admin-users.html:26. The gutters double (24+24 px at 1440, 16+16 px at 390) and the
> content gets narrower below the header. David's baseline rulings (tests/ratchet.rulings.txt:3-10) say they cover
> the shell's header only, so the QA shots would record a layout change he has not ruled on. The leftover
> main-<screen> ids on non-landmark divs are misleading. Root cause is the brief: 02-web-builder.md item 4 told the
> builder to keep s-page.

P2s in the same verdict (not failing the node, listed for the investigator):

- R2 (USER-2, `app.config.ts:14`): `onSameUrlNavigation: 'reload'` and `runGuardsAndResolvers: 'always'` were added;
  no acceptance line needs them, only app.spec's /find-to-/find case; web-architecture C5 names
  `provideRouter(routes, withComponentInputBinding())`.
- R3 (A11Y-1, `kit/css/data-assistant.css:130`): `body:has(> .k-app-shell)` and `body > .k-app-shell` never match with
  the shell inside `app-root`; the body keeps its default margin and the shell has no min-height. The reviewer asks
  for the designer before the QA baselines are shot.

The orchestrator's own note: item 4 of `docs/trace/F11/prompts/02-web-builder.md` reads "Change each root to a
non-landmark element that keeps its `s-page` class and its regions, so parity's region and class checks still
match." The orchestrator wrote that line.
