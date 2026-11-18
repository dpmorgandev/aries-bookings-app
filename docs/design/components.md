# Components (ui-research C7)

Derived from `screens.json`. `Uses` and `Screens` are recomputed by `check.mjs --write`; do not edit them by hand.

## Primitives

| Component | States | Seed | Uses | Screens |
|---|---|---|---|---|
| `button` | default, hover, focus, disabled, busy | PA-3, PA-18, DT-45 | 27 | sign-in, find, book, my-bookings, booking, assistant, activity, admin-resources, admin-resource, admin-users, admin-bookings, admin-utilisation |
| `text-field` | default, focus, invalid, disabled | PA-1, PA-9 | 6 | sign-in, book, admin-resources, admin-resource, admin-users |
| `number-field` | default, focus, invalid, disabled | PA-9, DT-25 | 7 | find, book, booking, admin-resources, admin-resource |
| `select` | default, focus, invalid, disabled | PA-9 | 9 | find, book, activity, admin-resources, admin-resource, admin-users, admin-bookings, admin-utilisation |
| `checkbox` | default, focus, invalid, disabled | PA-3, PA-9 | 6 | find, book, admin-resources, admin-resource, admin-users |
| `textarea` | default, focus, invalid, disabled | PA-9 | 7 | book, booking, assistant, admin-resource, admin-bookings |
| `date-field` | default, focus, invalid, disabled, open | PA-4, PA-6, PA-7, DT-46 | 7 | find, book, booking, activity, admin-resource, admin-bookings, admin-utilisation |
| `time-field` | default, focus, invalid, disabled | PA-8, DT-23, DT-46 | 5 | find, book, booking, admin-resource |
| `status-tag` | confirmed, pending, cancelled, released, block, retired, deactivated | PA-10, DT-15, CI-5 | 10 | book, my-bookings, booking, admin-resources, admin-resource, admin-users, admin-bookings |
| `rule-chip` | default, violated | DT-12, DT-21 | 8 | find, book, booking, assistant, admin-resource, admin-bookings |
| `spinner` | default | PA-17, PA-18 | 2 | book, assistant |
| `skeleton` | default | PA-19, DT-45 | 12 | find, book, my-bookings, booking, activity, admin-resources, admin-resource, admin-users, admin-bookings, admin-utilisation |
| `link` | default, hover, focus, visited | PA-11 | 17 | find, book, my-bookings, booking, not-found, assistant, activity, admin-resources, admin-resource, admin-users, admin-bookings, admin-utilisation |

## Patterns

| Component | States | Seed | Uses | Screens |
|---|---|---|---|---|
| `field` | default, invalid, disabled | PA-1, PA-9 | 9 | sign-in, book, booking, admin-resources, admin-resource, admin-users |
| `error-summary` | one, many | PA-1, PA-9 | 6 | sign-in, book, admin-resources, admin-resource, admin-users |
| `violation-list` | one, many | DT-21, PA-2 | 2 | book, booking |
| `rules-preview` | default, violated | DT-12, CP-1, CP-15 | 1 | book |
| `resource-card` | default, highlighted, smaller-alternative | CI-3, CI-7, DT-11 | 1 | find |
| `availability-strip` | free, busy, out-of-hours, block | CI-2, CI-4, CP-4, PA-10 | 1 | find |
| `clash-panel` | default | DT-19, PA-2, CI-16 | 3 | book, booking, assistant |
| `alternative-card` | default, busy, booked, gone | DT-20, CI-16, CP-5 | 3 | book, booking, assistant |
| `nudge` | default, dismissed | DT-29, CP-6 | 2 | find, book |
| `catering-addon` | default, invalid, disabled | DT-28, CI-13 | 1 | book |
| `booking-card` | upcoming, past, cancelled, pending, released, block | DT-14, DT-32, CI-26 | 3 | book, my-bookings, booking |
| `impact-list` | empty, some, many | DT-30, DT-9, DT-10 | 3 | admin-resource |
| `confirm-dialog` | plain, reason-required, busy | PA-20, DT-17 | 6 | booking, admin-resource, admin-users, admin-bookings |
| `data-table` | default, loading, empty, overflow | PA-14, PA-15, CI-24 | 6 | activity, admin-resources, admin-users, admin-bookings, admin-utilisation |
| `filter-bar` | default, applied | CI-21, CI-25, DT-36 | 4 | find, activity, admin-bookings, admin-utilisation |
| `pagination` | first, middle, last | DT-47 | 5 | my-bookings, activity, admin-resources, admin-users, admin-bookings |
| `success-banner` | default | PA-17 | 7 | book, admin-resources, admin-resource, admin-users, admin-bookings |
| `empty-state` | default | DT-47 | 8 | find, my-bookings, not-found, activity, admin-resources, admin-users, admin-bookings, admin-utilisation |
| `inline-alert` | error, info | new: one component for a failed read, the no-key notice and a 403 line (DT-37, PA-17) | 10 | find, my-bookings, booking, assistant, activity, admin-resources, admin-resource, admin-users, admin-bookings, admin-utilisation |
| `meter` | default, low, high | DT-33, PA-16 | 3 | admin-resource, admin-utilisation |
| `ranking-list` | default | DT-34, CI-20 | 1 | admin-utilisation |
| `hour-bars` | default | DT-34, CI-20, PA-16 | 1 | admin-utilisation |
| `activity-entry` | default, expanded, assistant | DT-35, DT-43, CI-25 | 1 | activity |
| `demo-picker` | default, busy | DT-3 | 1 | sign-in |
| `chat-log` | empty, some | PA-5, DT-38 | 1 | assistant |
| `chat-message` | user, assistant, thinking, misunderstood, refused | DT-38, DT-40, PA-21 | 1 | assistant |
| `proposal-card` | proposed, confirming, confirmed, declined, refused | DT-39, PA-21, PA-22 | 1 | assistant |
| `citation-list` | default | DT-42, PA-23 | 1 | assistant |

## Layouts

| Component | States | Seed | Uses | Screens |
|---|---|---|---|---|
| `app-shell` | member, admin | CP-13, DT-6 | 12 | find, book, my-bookings, booking, not-found, assistant, activity, admin-resources, admin-resource, admin-users, admin-bookings, admin-utilisation |
| `page-header` | default | new: the title and one primary action on every screen (interface-craft) | 12 | sign-in, find, book, my-bookings, booking, not-found, activity, admin-resources, admin-resource, admin-users, admin-bookings, admin-utilisation |
| `form-with-aside` | default, stacked | CP-1, DT-12 | 1 | book |
| `assistant-panel` | side (1440), sheet (390), off | DT-37, PA-12 | 1 | assistant |
