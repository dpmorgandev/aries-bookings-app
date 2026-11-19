### SPA

```text
/ -> 200 text/html
/index.html -> 200 text/html
/login -> 200 text/html
```

### demo picker lists the accounts

```text
$ curl -s -i http://localhost:5080/api/demo-accounts 
HTTP/1.1 200 OK
[{"name":"Priya Shah","role":"Admin"},{"name":"Sam Okafor","role":"Member"}]
```

### A11Y-1 (bug1) · Admin lists the users the admin-users screen shows: the 8 seeded, Ben Carter active

```text
$ curl -s -i -H Authorization: Bearer $TOKEN http://localhost:5080/api/users?pageSize=100 
HTTP/1.1 200 OK
{"totalCount":8,"items":["Aisha Rahman","Ben Carter","Jordan Lee","Lucy Evans (inactive)","Maya Chen","Priya Shah","Sam Okafor","Tom Hughes"]}
```

### A11Y-1 (bug1) · Admin reads Hampstead, the resource the admin-resource screen retires: in service as seeded

```text
$ curl -s -i -H Authorization: Bearer $TOKEN http://localhost:5080/api/resources/00000000-0000-4000-8000-200000000004 
HTTP/1.1 200 OK
{"type":"Room","name":"Hampstead","retired":false,"seats":4,"plate":null}
```

## Postman smoke (step 5: every folder, node order, back to back)

### Smoke · F2 skeleton

```text
$ npx --yes newman@6.2.3 run tests/postman/aries-bookings.postman_collection.json -e tests/postman/local.postman_environment.json --env-var baseUrl=http://localhost:5080 --folder "F2 skeleton" --color off
exit 0
│ requests │ 17 │ 0 │
│ test-scripts │ 15 │ 0 │
│ prerequest-scripts │ 17 │ 0 │
│ assertions │ 45 │ 0 │
```

### Smoke · F3 users and resources

```text
$ npx --yes newman@6.2.3 run tests/postman/aries-bookings.postman_collection.json -e tests/postman/local.postman_environment.json --env-var baseUrl=http://localhost:5080 --folder "F3 users and resources" --color off
exit 0
│ requests │ 30 │ 0 │
│ test-scripts │ 23 │ 0 │
│ prerequest-scripts │ 29 │ 0 │
│ assertions │ 87 │ 0 │
```

### Smoke · F10 skeleton live

```text
$ npx --yes newman@6.2.3 run tests/postman/aries-bookings.postman_collection.json -e tests/postman/local.postman_environment.json --env-var baseUrl=http://localhost:5080 --folder "F10 skeleton live" --color off
exit 0
│ requests │ 13 │ 0 │
│ test-scripts │ 10 │ 0 │
│ prerequest-scripts │ 12 │ 0 │
│ assertions │ 29 │ 0 │
```

