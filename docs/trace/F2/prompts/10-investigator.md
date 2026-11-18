# 10 · investigator · F2 · fail-1 · round 2

Node: F2 · Skeleton deployed and working
Worktree: .claude/worktrees/F2 (HEAD fbfd532)

## Rules

| ID | Pri | Requirement | Interpretation |
|---|---|---|---|
| API-1 | MUST | REST, resource-oriented | Plural nouns, standard verbs and status codes; actions that aren't CRUD are sub-resources (e.g. `POST /bookings/{id}/cancellation`, as uInsure's `/cancellation`). OpenAPI published. Routes in the api-contract spec. |

## Task

Same event as finding F2/2 (evidence docs/trace/F2/findings/2-evidence.md, verdicts docs/trace/F2/verdicts/1-*.json).
Your F2/2 notes named a second distinct cause: R4, the dev proxy and the API launch profile disagree on the port
(`src/Aries.Bookings.Web/proxy.conf.json`, written by the orchestrator in SETUP, and
`src/Aries.Bookings.Api/Properties/launchSettings.json`). Write the finding for R4 only. Earlier findings:
docs/trace/F2/findings/1.json, 2.json.

## Reply: one JSON object as your agent file says
