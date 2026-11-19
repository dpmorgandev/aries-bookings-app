# Postman

By-hand exploration of the API and the QA smoke check (e2e C3).

## In Postman

1. Import the three files here: `aries-bookings.postman_collection.json`, `local.postman_environment.json` and
   `live.postman_environment.json`.
2. Pick an environment (top right). `local` points at `http://localhost:5080`; `live` at the Render app.
3. Set `role` in the environment to `Member` or `Admin`.
4. Open a folder (one per node, `F2 skeleton` first) and run it.

You never type a password. Before each request the collection signs in through the demo picker
(`GET /api/demo-accounts`, then `POST /api/demo-sessions`) as `{{role}}` and keeps the token until a minute before
it expires. Requests that need one particular role sign in as that role themselves. No password or key is stored in
these files.

## From the command line (QA)

```sh
npx --yes newman@6.2.3 run tests/postman/aries-bookings.postman_collection.json \
  -e tests/postman/local.postman_environment.json \
  --env-var baseUrl=http://localhost:<port> --folder "F2 skeleton"
```

The app must run with the demo seed on (`Seed:Enabled=true`) and the picker on (`Demo:PickerEnabled=true`). QA
never runs the collection against `live`; that environment is for exploring by hand.

`F3 users and resources` runs in order (later requests use the user and room the first ones create) and signs in as
Admin or Member itself, once each. It writes: each run adds a user and a room named with the run's timestamp, then
deactivates and retires them, so it can run again against the same database. Its last two requests try the demo
Admin's own change to Member and own deactivation (F3/9); both must be 422 and change nothing. Against an API built
before F3/9's fix they would demote and deactivate the demo Admin, so run the folder only against a build that has it.
