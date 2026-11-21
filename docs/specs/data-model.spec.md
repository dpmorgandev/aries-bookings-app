---
spec: data-model
status: decided
written: 2026-11-17
depends-on: [architecture, api-contract, assistant, testing]
rules: [USER-1, USER-3, RES-1, RES-2, RES-4, RES-5, CON-1, CON-2, CON-3, CON-4, CON-5, CON-6, CON-7, CON-8, CON-9,
  CON-11, BOOK-1, BOOK-2, BOOK-4, BOOK-5, BOOK-7, BOOK-10, UTIL-1, UTIL-2, UTIL-3, UTIL-4, AUDIT-1, AUDIT-4, DATA-1,
  DATA-2, API-5]
---

# data-model.spec.md

## Dependencies

- **architecture**: layers, `Result<T>`, `Actor`, the one-`SaveChanges` unit of work (C7), `OfficeTime`, ids made
  with `Guid.CreateVersion7(now)`, Postgres error codes turned into rule IDs in Services (C5), seeding via
  `UseAsyncSeeding` at start (C11), and the idempotency filter and sweep (C16) that use C12's table.
- ASSUMES (assistant): the assistant inserts a row in `assistant_messages` for each user message before it proposes
  a write, and passes that row's id as `Actor.AssistantMessageId` when the user confirms (AUDIT-4).
- ASSUMES (api-contract): list endpoints page with `page` + `pageSize` (API-4); audit filters map one-to-one onto
  the indexed columns in C9.
- ASSUMES (testing): Api.Tests run the real migrations (so the exclusion constraint and the audit trigger are under
  test) and seed their own data.

## Research

- DATA-1 (ruled 2026-11-17): Postgres on Neon, not SQLite. SQLite *can* enforce BOOK-1 with a trigger under its
  one-writer lock, but a Postgres exclusion constraint on resource + time range (`btree_gist`) is the stronger,
  simpler guarantee; EF Core's SQLite provider can't translate `DateTimeOffset` comparisons, which every overlap and
  utilisation query needs; and SQLite on a free host loses its file on every restart.
- PostgreSQL 18 docs, "Range Types" §8.17.10 (fetched 2026-11-17): `EXCLUDE USING GIST (room WITH =, during WITH &&)`
  with `CREATE EXTENSION btree_gist` rejects overlaps only for the same room; the two-argument constructor is
  `'[)'` (lower inclusive, upper exclusive), which is BOOK-1's half-open interval.
- Neon extensions page (fetched): `btree_gist` supported on PG 14–18 (1.7 on PG 17).
- pgsql-general, "timestamp with timezone + interval is not immutable" (Tom Lane, 2011; fetched via search):
  `timestamptz + interval` is STABLE (it depends on the `TimeZone` setting), so it can't appear in an index,
  exclusion or generated-column expression. This decides how CON-7 buffers enter the range (C4).
- Npgsql date/time docs (fetched): `DateTimeOffset` ↔ `timestamptz` with offset 0 only. Npgsql concurrency docs:
  a `uint` with `IsRowVersion()` maps to `xmin`.
- API-5 and David, 2026-11-17 (round 2): `Idempotency-Key` stored with the response for 24 h; the IETF
  idempotency-key draft (-08, see architecture's Research) leaves the expiry to the server.
- uInsure's Persistence: internal mutable `*Record` classes with database keys; EF configurations map records,
  never domain types; a mapper turns records into domain objects through `Restore(...)` (runs no rule) and copies
  domain state back onto the tracked record before `SaveChanges`; the repository translates EF exceptions.

## Options

**O1 Where typed constraints live.**
A. One `constraints` table, one row per (scope, kind), typed nullable value columns plus a check per kind; scope is a
   resource type (the default) or one resource (an override). *(recommended: one query loads them, CON-10 and CON-11
   read the same rows)*
B. A `jsonb` column of constraints on `resources` and `resource_types`. Fewer tables, but no database checks and
   every reader parses JSON.
C. One column per constraint on `resources`. Simplest SQL, but type defaults need a copy on every resource.

**O2 How CON-7 buffers enter the BOOK-1 range.**
A. Store `occupied_until = ends_at + buffer`, computed by the domain, and exclude on
   `tstzrange(starts_at, occupied_until)`. *(recommended)*
B. A generated column or an index expression `ends_at + buffer * interval '1 minute'`. Postgres refuses it:
   `timestamptz + interval` is not immutable.
C. Store bounds as `timestamp` (no zone) to make the arithmetic immutable. Works, but every instant loses its UTC
   type and Npgsql's guard.

**O3 Catering add-ons.** A. `catering_orders` child rows of a room booking, with `catering_items` *(ruled D2)*.

## Recommendation

O1 A, O2 A. A trailing buffer only: each booking carries its own turnaround after it, which is enough to keep every
pair of bookings at least one buffer apart (C4). Utilisation is computed in the domain from one query, not in SQL,
so the DST and window arithmetic is unit-testable.

## Decision — DECIDED (David, 2026-11-17: "approve", which counts for all specs)

- [ ] O1 constraints table with type defaults and resource overrides (A) / jsonb (B) / columns (C)
- [ ] O2 stored `occupied_until` (A) / generated column (B, not possible) / `timestamp` columns (C)
- [ ] RES-5 + BOOK-1: a block can't share time with an active booking, so creating a block cancels the clashing
      bookings it lists, in the same transaction, with the block's reason (C5). See the requirements change below.

## Contract

**C1 Conventions.** Postgres 17. Table and column names snake_case (`UseSnakeCaseNamingConvention()`), tables
plural. Keys `uuid` (v7, made in Services) except `audit_entries.id` (`bigint` identity, gives the order). Instants
`timestamptz`, always UTC. Local wall-clock times (CON-4) `time`. Enums stored as `text` with a `CHECK` listing the
values (`HasConversion<string>()` + `ToTable(t => t.HasCheckConstraint(...))`). Case-insensitive uniqueness is done by
storing a normalised key (`lower(trim(x))`) made in the domain, not with `citext`. Optimistic concurrency on
`users`, `resources`, `bookings` with `xmin` (`uint Version`, `IsRowVersion()`), on the record only.

**C2 Domain types** (`Aries.Bookings.Domain`; entities have private setters and a `Restore` factory; value objects
are records).

| Type | Kind | Fields |
|---|---|---|
| `User` | entity | Id, Name, Email (normalised), PasswordHash, Role, Flags (`IReadOnlySet<string>`, e.g. `driver`), IsActive |
| `Role` | enum | `Admin`, `Member` |
| `ResourceType` | entity (reference data) | Code (`Room`, `Car`, `Catering`), Name, IsTimeExclusive, HasSeats, HasFeatures, HasPlate |
| `Resource` | entity | Id, TypeCode, Name, Location, Description, Seats?, Features (`RoomFeature` set), Plate?, IsRetired, RetiredAt? |
| `RoomFeature` | enum | `Screen`, `VideoConference`, `Whiteboard` |
| `Constraint` | abstract record + one record per kind | see C3 |
| `ConstraintSet` | value object | the effective constraints for one resource; `Check(...)` returns every violation; `Describe()` gives CON-10's words |
| `Booking` | entity (aggregate root) | Id, Kind, ResourceId, Start, End, BufferMinutes, OccupiedUntil, Status, ForUserId?, MadeByUserId, Attendees?, SeatsAtBooking?, Title?, Reason?, cancellation, decision and check-in fields, CateringOrders |
| `BookingKind` | enum | `Booking`, `Block` (RES-5) |
| `BookingStatus` | enum | `Pending` (CON-9), `Confirmed`, `Cancelled` (BOOK-4), `Rejected` (CON-9), `Released` (BOOK-7). **Active** = `Pending`, `Confirmed` |
| `CateringOrder` | entity, child of `Booking` | Id, CateringItemId, Headcount, Notes?, Status (`Active`, `Cancelled`) |
| `CateringItem` | entity (RES-4's menu item) | Id, Name, Description, IsRetired |
| `AuditEntry` | entity, append-only | see C8 |
| `Channel` | enum | `Ui`, `Api`, `Assistant`, `System` (seed, BOOK-7 job) |
| `FieldChange` | value object | Field, Before?, After? (strings) |

Type-specific attributes (RES-1): rooms use Seats + Features; cars use Seats + Plate; `Resource.Create` returns a
RES-1 violation if a field is given that the type's `Has*` flags don't allow, or a required one is missing. A new
type is a new `resource_types` row (and, if it has a new attribute, a new column).

**C3 Typed constraints (CON-1..11).** One `constraints` row per (scope, kind). The effective set for a resource is,
per kind, the resource's own row if it has one, else its type's default row, else none.

| Kind (`kind` value) | Rule | Value columns used | Check |
|---|---|---|---|
| `MaxDuration` | CON-1 | `minutes` | `end − start ≤ minutes` |
| `MinNotice` | CON-2 | `minutes` | `start − now ≥ minutes` (catering: room booking's start − order time) |
| `Horizon` | CON-3 | `days` | `start ≤ now + days` |
| `AvailabilityWindow` | CON-4 | `window_days int[]` (ISO 1=Mon…7=Sun), `window_opens`, `window_closes` (local `time`; `closes = 00:00` means midnight) | `[start, end)` lies inside the union of open periods: each open local day's `[opens, closes)` in Europe/London; a midnight close joins the next open day |
| — | CON-5 | none: uses `resources.seats` | `attendees ≤ seats` (catering: `headcount ≤` the room's seats) |
| `WhoMayBook` | CON-6 | `allowed_roles text[]` and/or `required_flag text` | the **for** user (BOOK-10) has an allowed role and carries the flag |
| `Buffer` | CON-7 | `minutes` | enters BOOK-1's range (C4) |
| `Quota` | CON-8 | `count` | the for user's active bookings with `start > now` on this resource **type** (excluding this one) `< count` |
| `RequiresApproval` | CON-9 | none | new booking starts `Pending` |

CON-10 reads `ConstraintSet.Describe()` (e.g. "max 4 h · book 24 h ahead · Mon–Fri 08:00–19:00"). CON-11 runs
`Check` against the future active bookings with the proposed set instead of the saved one; it changes no rows.
Constraints are checked on create and on change (BOOK-3, BOOK-5); a tightened constraint never rewrites stored rows.

**C4 BOOK-1 in the database** (hand-written in the migration with `migrationBuilder.Sql`; EF can't model it):
```sql
CREATE EXTENSION IF NOT EXISTS btree_gist;

ALTER TABLE bookings ADD CONSTRAINT ex_bookings_no_overlap
  EXCLUDE USING gist (
    resource_id WITH =,
    tstzrange(starts_at, occupied_until, '[)') WITH &&
  )
  WHERE (status IN ('Pending', 'Confirmed'));

ALTER TABLE bookings ADD CONSTRAINT ck_bookings_interval
  CHECK (ends_at > starts_at AND occupied_until >= ends_at);
```
- **Half-open:** `'[)'`, so 10:00–11:00 and 11:00–12:00 don't overlap.
- **Active only:** the partial `WHERE` means cancelled, rejected and released rows free their slot (BOOK-4).
  Pending holds it (CON-9). Blocks are rows of kind `Block` with status `Confirmed`, so they are covered with no
  extra code (RES-5).
- **Buffers (CON-7):** `Booking` sets `OccupiedUntil = End + BufferMinutes` when it is created or rescheduled, from
  the effective `Buffer` at that moment, and stores `BufferMinutes` beside it. Blocks have buffer 0. The buffer is
  trailing only. That suffices: if A is before B, A's own range reaches `A.end + buffer`, so B can start no earlier
  than one buffer after A ends, whichever was booked first. The buffer counts for clashes only: it is never shown as
  booked time and never counted in UTIL-1.
- **Change (BOOK-5):** an `UPDATE` of the row is checked against the *other* rows, so the booking ignores itself.
- The domain also checks overlap first (architecture C4); the constraint is the backstop for two simultaneous
  requests. Its error (`23P01`) becomes BOOK-1's 409 in Services (architecture C5).
- The GiST index behind the constraint also serves "what overlaps [from, to) on resource R" for BOOK-9 and RES-3.

**C5 Blocks and retirement (RES-2, RES-5).** Retiring sets `is_retired`, refuses new bookings (RES-2 violation) and
returns the future active bookings for the admin; they stay unless the admin cancels them. A block can't coexist with
an active booking (C4), so `CreateBlock(resource, from, to, reason, cancelClashes)` returns the clashing bookings as a
409 BOOK-1 list when `cancelClashes` is false, and when true cancels them (reason = the block's reason, audit entry
each) and inserts the block in one save.

**C6 Tables.**

| Table | Columns (type, null) | Keys, checks, indexes |
|---|---|---|
| `users` | id uuid, name text, email text (normalised), password_hash text, role text, flags text[] default `'{}'`, is_active bool default true, created_at timestamptz | PK id; `ux_users_email` unique (email) → USER-1 409; ck role |
| `resource_types` | code text, name text, is_time_exclusive bool, has_seats bool, has_features bool, has_plate bool | PK code; rows `Room`, `Car` (time-exclusive), `Catering` (not) inserted by the migration (`HasData`). No resource has type `Catering`: that row only holds catering's constraint defaults (CON-2); the API's resource `type` is `Room` or `Car` |
| `resources` | id uuid, type_code text, name text, name_key text, location text, description text, seats int null, features text[] default `'{}'`, plate text null, is_retired bool, retired_at timestamptz null, created_at | PK id; FK type_code; `ux_resources_type_name` unique (type_code, name_key) → RES-1 409; ck seats > 0 |
| `constraints` | id uuid, resource_type_code text null, resource_id uuid null, kind text, minutes int null, days int null, count int null, window_days int[] null, window_opens time null, window_closes time null, allowed_roles text[] null, required_flag text null, updated_at | PK id; FKs; ck exactly one of type/resource set; ck per kind (the value columns it needs are not null, and positive); unique (resource_type_code, kind) where resource_id is null; unique (resource_id, kind) where resource_type_code is null |
| `bookings` | id uuid, kind text, resource_id uuid, starts_at, ends_at, occupied_until timestamptz, buffer_minutes int default 0, status text, for_user_id uuid null, made_by_user_id uuid, attendees int null, seats_at_booking int null, title text null, reason text null, created_at, cancelled_at null, cancelled_by_user_id null, cancellation_reason null, decided_at null, decided_by_user_id null, checked_in_at null | PK id; FKs to resources, users; C4 constraints; ck kind/status; ck `kind='Block'` ⇒ for_user_id, attendees null and reason not null; ck `kind='Booking'` ⇒ for_user_id not null; ix (for_user_id, starts_at) for BOOK-6/CON-8; ix (resource_id, starts_at) for UTIL-2 history |
| `catering_items` | id uuid, name text, name_key text, description text, is_retired bool | PK; unique name_key |
| `catering_orders` | id uuid, booking_id uuid, catering_item_id uuid, headcount int, notes text null, status text, created_at, cancelled_at null | PK; FKs; ck headcount > 0; ix booking_id |
| `audit_entries` | C8 | C8 |
| `assistant_messages` | id uuid, user_id uuid, conversation_id uuid, text text, created_at | PK; FK user; ix (user_id, created_at) for the per-user daily cap; ix (created_at) for the global cap (assistant C9) |
| `idempotency_keys` | C12 | C12 |

Nothing is ever deleted, apart from expired `idempotency_keys` rows (a 24 h replay record, not business data) and a
`constraints` row whose kind a PUT removes (its `constraint.removed` entry keeps the row's id and scope): users deactivate (USER-3), resources and catering items retire (RES-2, RES-4), bookings and
orders change status. FKs are `ON DELETE RESTRICT`. `seats_at_booking` copies the resource's seats when the booking is
made, so a later seat change doesn't rewrite UTIL-4 history.

**C7 Booking fields per rule.** `for_user_id` is who it is for (CON-5, CON-6, CON-8 apply to them; BOOK-6 lists by
it); `made_by_user_id` is who made it (equal unless an admin booked on behalf, BOOK-10). Cancelling (BOOK-4) sets
status, `cancelled_at`, `cancelled_by_user_id`, `cancellation_reason` (required when the canceller is an admin
cancelling someone else's), and sets every active catering order on it to `Cancelled` in the same save (RES-4).
BOOK-7 auto-release sets `Released` (actor `System`). CON-9 sets `decided_*` and `Confirmed` or `Rejected`.
`attendees` is required (≥ 1) for bookings of a type with seats.
- **CON-8 in the database (Q14).** Create and change lock the for-user's `users` row with `SELECT … FOR UPDATE`
  inside their transaction before counting that user's active future bookings of the type (architecture C7), so two
  simultaneous requests for one user run one after the other and the second sees the first. No extra table.

**C8 Audit entries (AUDIT-1, AUDIT-4).**
```text
audit_entries: id bigint identity PK, occurred_at timestamptz, actor_user_id uuid null (null only for System),
  on_behalf_of_user_id uuid null (BOOK-10), channel text (Ui|Api|Assistant|System), action text,
  entity_type text (User|Resource|Constraint|Booking|Block|CateringOrder|CateringItem), entity_id uuid (the id of
  the changed row in its own table; for Constraint, the constraints.id of the (scope, kind) row),
  resource_type_code text null (set only on a type-default Constraint entry: the type whose default changed),
  resource_id uuid null (the resource the change concerns, for AUDIT-2's filter), changes jsonb,
  reason text null, assistant_message_id uuid null FK assistant_messages
```
- `action` is `<entity>.<verb>`: `user.created|updated|deactivated`, `resource.created|updated|retired`,
  `constraint.set|removed`, `block.created|cancelled`, `booking.created|changed|cancelled|approved|rejected|released|
  checked_in`, `catering.ordered|cancelled`, `catering_item.created|updated|retired`.
- `constraint.set|removed`: one entry per changed kind. `entity_id` is that kind's `constraints.id`: the row written
  for set, the row that held the value for removed. A resource's own constraint sets `resource_id` to the resource and
  `resource_type_code` null. A type default sets `resource_id` null and `resource_type_code` to the type (Room, Car or
  Catering). Services makes a new row's id with `Guid.CreateVersion7(now)` and passes the row ids and now to the
  repository, so the entry and the row share one id and one instant.
- `changes` is `{"<field>": {"before": …, "after": …}}`; on create, `before` is null. The password hash is never
  written; a password change records `"password": {"before": null, "after": "changed"}`.
- Written by Services in the same save as the change (architecture C7). Append-only in the database too:
```sql
CREATE FUNCTION audit_entries_append_only() RETURNS trigger LANGUAGE plpgsql AS
$$ BEGIN RAISE EXCEPTION 'audit_entries is append-only'; END $$;
CREATE TRIGGER trg_audit_entries_no_change BEFORE UPDATE OR DELETE ON audit_entries
  FOR EACH ROW EXECUTE FUNCTION audit_entries_append_only();
CREATE TRIGGER trg_audit_entries_no_truncate BEFORE TRUNCATE ON audit_entries
  FOR EACH STATEMENT EXECUTE FUNCTION audit_entries_append_only();
```
- Indexes: (occurred_at desc), (actor_user_id, occurred_at desc), (entity_type, entity_id, occurred_at desc),
  (resource_id, occurred_at desc). A Member's view filters `actor_user_id = me OR on_behalf_of_user_id = me`.

**C9 Utilisation (UTIL-1, UTIL-3, UTIL-4).** Pure `UtilisationCalculator` in the Domain; Services load the rows with
one query: rows of the resources asked, both kinds, `status = 'Confirmed'` (blocks are always `Confirmed`), and
`starts_at < to AND ends_at > from`. For resource R and period `[from, to)` (UTC, from local dates):
1. **Open time O:** for each local date in the period whose ISO day is in R's CON-4 `window_days`, the interval
   `[ToUtc(date + opens), ToUtc(date + closes))`, clipped to `[from, to)`. Converting each day separately makes
   23 h and 25 h DST days right. No CON-4 → O is the whole period.
2. **Available hours A** = |O| − |blocks ∩ O|.
3. **Booked hours H** = Σ |[start, end) ∩ O| over `Booking` rows with status `Confirmed`. Buffers, `Pending`,
   `Cancelled`, `Rejected` and `Released` don't count. Rows can't overlap (C4), so a plain sum is exact.
4. **UTIL-1** = H ÷ A (null when A = 0). Rooms Mon–Fri 08:00–19:00 → A = 55 h a week; 22 h booked → 40%.
5. **UTIL-4 seat utilisation** = Σ(attendees × hᵢ) ÷ Σ(seats_at_booking × hᵢ), hᵢ each booking's hours in O.
   **Right-size nudge:** when `attendees ÷ seats < 0.5`, the booking flow offers the free resource of the same type
   with the fewest seats ≥ attendees and the features asked (RES-3's search). The user may ignore it.
6. **UTIL-3:** most and least used = resources ranked by UTIL-1; peak hours = booked hours bucketed by local weekday
   × hour.

**C10 Seed data (DATA-2).** `Persistence/Seed/DemoSeed.cs`, run by `UseAsyncSeeding` only when `Seed:Enabled` and
`users` is empty. It writes records directly (past bookings would fail BOOK-2 through the domain); the C4 constraint
still guards it. Times are relative to the first start (`TimeProvider`), on the 15-minute grid, inside the windows,
generated with a fixed seed (`new Random(20261123)`) so every fresh database looks the same.
- **Users** (all password `Seed:DemoPassword`, emails `@example.com`): Priya Shah (Admin, office manager, flag
  `demo`), Sam Okafor (Member, flags `driver`, `demo`; `demo` is what the picker lists, architecture C9), Maya Chen (Member, `driver`), Jordan Lee, Tom Hughes, Aisha Rahman,
  Ben Carter (Members), Lucy Evans (Member, deactivated, with past bookings: USER-3's history stays).
- **Type defaults:** Room: CON-1 240 min, CON-3 60 days, CON-4 Mon–Fri 08:00–19:00. Car: CON-1 4320 min (3 days),
  CON-3 60 days, CON-6 flag `driver`, CON-7 30 min, CON-8 2. Catering: CON-2 1440 min (24 h).
- **Rooms** (location "London office"): Board Room (L5, 12 seats, Screen, VideoConference, Whiteboard), Thames
  (L4, 8, Screen, VideoConference), Kew (L4, 6, Screen, Whiteboard), Hampstead (L3, 4, Screen), Focus Pod 1 and
  Focus Pod 2 (L3, 2, none; override CON-1 120 min). Board Room carries CON-9 only if CON-9 ships.
- **Cars:** Pool Car 1 (5 seats, plate `AR24 BKA`), Pool Car 2 (5, `AR24 BKB`), Van (3, `AR73 VAN`). Plates are made up.
- **Catering items:** Coffee and tea, Breakfast pastries, Sandwich platter, Fruit bowl, Vegan lunch box.
- **Past bookings:** the last 8 full weeks, about 300. Shaped so the screens have a story: the pods ~70% booked
  (most used), Board Room ~55% booked with 2–4 attendees (UTIL-4's "booked, half empty" and the nudge), Thames ~45%,
  Kew ~35%, Hampstead ~10% (least used); peaks 10:00–12:00 and 14:00–16:00; cars 1–3 trips a week, the van rare.
  About 10% cancelled with reasons ("Meeting moved online", "Client postponed"), one cancelled by Priya for someone
  else. Catering on about 15% of room bookings.
- **Future:** about 20 bookings over the next 2 weeks, including Thames tomorrow 14:00–15:00 (the double-booking
  demo) and a Block on Kew next week, reason "Refit: new screen".
- **Catering orders:** each seeded room booking's catering lines as `docs/design/fixture/seed.json`'s
  `bookings[].catering` (ids kind 6, item, headcount, status, created and cancelled times), shifted with their booking.
- **Audit:** the entries of `seed.json`'s `activity`, in its order, each with its `occurred_at`, actor, on-behalf-of
  user, channel (`Ui`, `Assistant` or `System`), action, entity type and id, resource, changes and reason. That is one
  `booking.created` (or `block.created`) per seeded booking, the cancellation entries, one `catering.ordered` per
  seeded catering order, Lucy Evans's `user.deactivated`, and a `booking.released` per seeded Released booking, so
  AUDIT-2 has on day one the history the signed activity screens show.

**C11 EF Core mapping (as uInsure's Persistence).**
- `Persistence/Records/*Record.cs`: `internal sealed`, mutable, `{ get; set; }`, one per table, with `Version` on the
  three concurrency tables. `Configurations/*Configuration.cs` map records only (architecture A9).
- `Mappers/*Mapper.cs` (Mapperly `[Mapper] internal static partial` classes, architecture C12 and C15, as uInsure):
  `ToRecord(domain)` on add and `Apply(domain, record)` onto the tracked record before save are generated;
  `ToDomain(record)` stays hand-written and calls the domain's `Restore(...)`, which runs no rule.
  Repositories keep the record they loaded per domain object for the request, as uInsure, so `xmin` checks work.
- Arrays (`flags`, `features`, `window_days`, `allowed_roles`) map as Npgsql arrays; `changes` as `jsonb` from a
  `string` holding serialised JSON. Feature search uses `features @> ARRAY[...]` (Npgsql translates
  `features.Contains(x)` for each asked feature).
- Overlap queries are plain comparisons, `b.StartsAt < to && b.OccupiedUntil > from`; no `NpgsqlRange` in the model.
- The exclusion constraint, the audit trigger and the extension are raw SQL in the first migration (`InitialSchema`),
  with matching `Down` statements.

**C12 Idempotency keys (API-5; used by architecture C16).**
```text
idempotency_keys: user_id uuid FK users, key text (1–64 chars), method text, route text (the request path),
  request_hash text (64 hex, SHA-256), status_code int null (null = in progress), location text null,
  response_body text null (the JSON written on a 2xx), created_at timestamptz, expires_at timestamptz
PK (user_id, key); ix (expires_at); ck char_length(key) between 1 and 64; ck expires_at > created_at
```
- `expires_at = created_at + Idempotency:Hours` (24), both from `TimeProvider`.
- A key belongs to one user: the same key from two users is two rows, never a replay of someone else's response.
- Only 2xx responses are kept; any other outcome deletes the row (architecture C16.3).
- **Cleanup:** no timer. At start-up after migrations, `DELETE FROM idempotency_keys WHERE expires_at <= @now`
  (EF `ExecuteDeleteAsync`); on each reserve, the same delete for that user only. Lookups also ignore rows with
  `expires_at <= now`, so an unswept row never replays.
- Not a Domain type and not audited (it changes no business data): `Persistence/Records/IdempotencyKeyRecord.cs`
  (internal) behind Services' `IIdempotencyStore` port. Its writes are `ExecuteUpdateAsync`/`ExecuteDeleteAsync` or
  a lone insert, never part of a use case's `SaveChanges`.
- Added by the F2 migration, with the first tables.

## Open questions

- Decided by David, 2026-11-17 (Q15): no `Seed:Reset` switch. The README says "drop the database to reseed", and
  Neon is reseeded by hand before the handover.
