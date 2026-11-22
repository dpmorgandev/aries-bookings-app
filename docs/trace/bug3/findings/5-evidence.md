# bug3 finding 5 · evidence

Source: review round 1, security verdict FAIL at packet commit d18a45b (`docs/trace/bug3/verdicts/1-security.json`), finding S2, P1.

- Rule: API8:2023
- File: `docs/trace/bug3/findings/2-evidence/e2e.log` line 22
- What: The committed e2e logs hold absolute local paths (drive, profile folder, project and worktree directories). The OS user name is a placeholder, but the paths remain.
- Why: CLAUDE.md hard rule: nothing private ships, no local paths. Hits: findings/2-evidence/e2e.log lines 22-40 and 380 (8 lines); findings/3-evidence/e2e.log lines 22-40 and 434-436 (10 lines). Other nodes' traces have none. The pre-commit scan did not stop them. Replace the paths with repo-relative text before the trail ships.

The packet: `docs/trace/bug3/packet-1.md`. The trail: `docs/trace/bug3/gates.log`.
