### C20/C13 · /health (no database, no auth)

```text
$ curl -s -i http://localhost:5080/health 
HTTP/1.1 200 OK
{"status":"ok"}
```

### SPA

```text
/ -> 200 text/html
/index.html -> 200 text/html
/login -> 200 text/html
```

### HAND-2 · demo picker lists the accounts

```text
$ curl -s -i http://localhost:5080/api/demo-accounts 
HTTP/1.1 200 OK
[{"name":"Priya Shah","role":"Admin"},{"name":"Sam Okafor","role":"Member"}]
```

### HAND-2 · Admin (Priya) is signed in: /api/me

```text
$ curl -s -i -H Authorization: Bearer $TOKEN http://localhost:5080/api/me 
HTTP/1.1 200 OK
{"name":"Priya Shah","email":"priya.shah@example.com","role":"Admin","active":true,"isDriver":false}
```

### HAND-2 · Admin lists the seeded resources

```text
$ curl -s -i -H Authorization: Bearer $TOKEN http://localhost:5080/api/resources?pageSize=100 
HTTP/1.1 200 OK
{"totalCount":9,"items":["Board Room","Focus Pod 1","Focus Pod 2","Hampstead","Kew","Pool Car 1","Pool Car 2","Thames","Van"]}
```

### HAND-2 · Member (Sam) is signed in: /api/me

```text
$ curl -s -i -H Authorization: Bearer $TOKEN http://localhost:5080/api/me 
HTTP/1.1 200 OK
{"name":"Sam Okafor","email":"sam.okafor@example.com","role":"Member","active":true,"isDriver":true}
```

### HAND-2 · Member lists the seeded resources

```text
$ curl -s -i -H Authorization: Bearer $TOKEN http://localhost:5080/api/resources?pageSize=100 
HTTP/1.1 200 OK
{"totalCount":9,"items":["Board Room","Focus Pod 1","Focus Pod 2","Hampstead","Kew","Pool Car 1","Pool Car 2","Thames","Van"]}
```

### C20 #10 · no OpenAI key in the served bundle

```text
$ grep -l -E "sk-[A-Za-z0-9_-]{20,}" artifacts/qa-app/wwwroot/*.js
(no file matches)
```

### F10-2.1 · F3 folder, fresh window, role=Member

```text
$ npx --yes newman@6.2.3 run tests/postman/aries-bookings.postman_collection.json -e tests/postman/local.postman_environment.json --env-var baseUrl=http://localhost:5080 --env-var role=Member --folder "F3 users and resources" --color off 
exit 0
│ requests │ 30 │ 0 │
│ test-scripts │ 23 │ 0 │
│ prerequest-scripts │ 29 │ 0 │
│ assertions │ 87 │ 0 │
POST /api/demo-sessions seen by the app: 2 · answered 429: 0
```

### F10-2.1 and F10-2.2 · F2 folder, fresh window, role=Member

```text
$ npx --yes newman@6.2.3 run tests/postman/aries-bookings.postman_collection.json -e tests/postman/local.postman_environment.json --env-var baseUrl=http://localhost:5080 --env-var role=Member --folder "F2 skeleton" --color off 
exit 0
│ requests │ 17 │ 0 │
│ test-scripts │ 15 │ 0 │
│ prerequest-scripts │ 17 │ 0 │
│ assertions │ 45 │ 0 │
POST /api/demo-sessions seen by the app: 2 · answered 429: 0
```

### F10-2.2 · F2 folder, fresh window, role=Admin

```text
$ npx --yes newman@6.2.3 run tests/postman/aries-bookings.postman_collection.json -e tests/postman/local.postman_environment.json --env-var baseUrl=http://localhost:5080 --env-var role=Admin --folder "F2 skeleton" --color off 
exit 0
│ requests │ 17 │ 0 │
│ test-scripts │ 15 │ 0 │
│ prerequest-scripts │ 17 │ 0 │
│ assertions │ 45 │ 0 │
POST /api/demo-sessions seen by the app: 2 · answered 429: 0
```

### F10-2.3 · spend the window: 10 demo sign-ins by curl

```text
POST /api/demo-sessions seen: 10 · answered 429: 0
```

### F10-2.3 · F3 folder on a spent window, role=Member

```text
$ npx --yes newman@6.2.3 run tests/postman/aries-bookings.postman_collection.json -e tests/postman/local.postman_environment.json --env-var baseUrl=http://localhost:5080 --env-var role=Member --folder "F3 users and resources" --color off --export-collection <scratch>/nm-f3-spent-collection.json
exit 0
│ requests │ 32 │ 0 │
│ test-scripts │ 23 │ 0 │
│ prerequest-scripts │ 29 │ 0 │
│ assertions │ 87 │ 0 │
POST /api/demo-sessions seen by the app: 3 · answered 429: 1
```

### F10-2.3 · collection variables after that run (values never printed)

```text
token variables after the run: token (empty), adminToken (empty), memberToken (empty) · not a string: none
signInBlockedUntil: not set
```

## Postman smoke (step 5: every folder, node order, back to back)

### Smoke · F2 skeleton

```text
$ npx --yes newman@6.2.3 run tests/postman/aries-bookings.postman_collection.json -e tests/postman/local.postman_environment.json --env-var baseUrl=http://localhost:5080 --env-var role=Member --folder "F2 skeleton" --color off 
exit 0
│ requests │ 17 │ 0 │
│ test-scripts │ 15 │ 0 │
│ prerequest-scripts │ 17 │ 0 │
│ assertions │ 45 │ 0 │
POST /api/demo-sessions seen by the app: 2 · answered 429: 0
```

### Smoke · F3 users and resources

```text
$ npx --yes newman@6.2.3 run tests/postman/aries-bookings.postman_collection.json -e tests/postman/local.postman_environment.json --env-var baseUrl=http://localhost:5080 --env-var role=Member --folder "F3 users and resources" --color off 
exit 0
│ requests │ 30 │ 0 │
│ test-scripts │ 23 │ 0 │
│ prerequest-scripts │ 29 │ 0 │
│ assertions │ 87 │ 0 │
POST /api/demo-sessions seen by the app: 2 · answered 429: 0
```

### Smoke · F10 skeleton live

```text
$ npx --yes newman@6.2.3 run tests/postman/aries-bookings.postman_collection.json -e tests/postman/local.postman_environment.json --env-var baseUrl=http://localhost:5080 --env-var role=Member --folder "F10 skeleton live" --color off 
exit 0
│ requests │ 13 │ 0 │
│ test-scripts │ 10 │ 0 │
│ prerequest-scripts │ 12 │ 0 │
│ assertions │ 29 │ 0 │
POST /api/demo-sessions seen by the app: 2 · answered 429: 0
```

