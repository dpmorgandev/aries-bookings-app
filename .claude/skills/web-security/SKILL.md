---
name: web-security
description: Browser-side security for the Angular app - XSS through Angular escaping only, token storage as the web contract says, the CSP, and no secrets or keys in the bundle. Preloaded into web-builder and security.
user-invocable: false
---

# web-security

Owning contract: `docs/contracts/web-architecture.md` (C2, C5, C6, C8, C11), with the CSP header in
`docs/contracts/deployment.md`.

## XSS

- Angular's interpolation (`{{ }}`) and property binding escape for you. Use only them.
- **Never** `innerHTML`, `[innerHTML]`, `outerHTML`, `insertAdjacentHTML`, `document.write`.
- **Never** `DomSanitizer.bypassSecurityTrustHtml`, `…Script`, `…Style`, `…Url`, `…ResourceUrl`.
- Never build a template or a URL from API or assistant text. The assistant's reply renders as plain text
  (AGENT-1); free text from the database (reasons, names) is data, never markup.
- Router navigation from assistant `uiActions` goes through `router.navigate([route], { queryParams })` with
  routes the app defines. An unknown action type is ignored (AGENT-4).
- No `eval`, `new Function`, or string `setTimeout`.

## Tokens and the session

- The session (`accessToken`, `user`, `expiresAt`) lives in `session.store.ts` signals and in
  `sessionStorage` under the one key `aries.session`. Nothing else goes in web storage. Nothing in
  `localStorage`. No cookies.
- On start, an expired session is dropped. Sign-out clears the store and `sessionStorage`.
- `auth.interceptor.ts` adds `Authorization: Bearer …` to `/api/` URLs only, never to another origin.
- On 401 the error interceptor clears the session and goes to `/sign-in`.
- The demo picker sends a `userId`, never a password.
- Guards are for the user; the API enforces every role (USER-2).

## CSP

- The API sends `Content-Security-Policy: default-src 'self'; style-src 'self' 'unsafe-inline'`.
  `'unsafe-inline'` is for styles only, because Angular adds component styles inline.
- So: no third-party script at runtime, no CDN, no inline `<script>`, no inline event handler
  attributes in `index.html`. Fonts are self-hosted in the kit. No analytics or telemetry.
- Do not ask to loosen the CSP to make something work. Change the thing instead.

## No secrets in the bundle

- `src/` holds no API key, signing key, password, connection string or OpenAI key. There is no
  `environment.ts` with any.
- The only setting the app needs is the relative base `/api`.
- The OpenAI key never reaches the browser (AGENT-6): the app knows only `GET /api/assistant/status`'s
  `enabled` and `model`.
- A secret pattern in `dist/` fails deployment's secret scan.

## Dependencies

Only the packages in web-architecture C1. Banned: component libraries, CSS frameworks, date libraries,
state libraries, analytics, any runtime CDN script. A new package is a `requests[]` item for David.

## What security looks for in a diff

- `innerHTML`, `bypassSecurityTrust`, `localStorage`, `document.cookie`, `eval(` in `src/Aries.Bookings.Web/`.
- Any absolute `http://` or `https://` URL in `src/app/` (every call is a relative `/api/...`).
- `Authorization` added outside `auth.interceptor.ts`.
- An OpenAI-style key, a password or signing key with a value, or a long base64 literal anywhere under `src/`.
