# bug2 finding 3 · evidence

Source: review round 2 security verdict, `docs/trace/bug2/verdicts/2-security.json` (FAIL, S1, P1), head_sha
38bb9a5. Reviewer `verdicts/2-reviewer.json` PASS (P2 R1, R2).

## S1, verbatim (two values replaced by the orchestrator before commit)

> The committed xunit report has the machine name (computer="<machine>") and the local OS user name
> (user="<user>") on its first line. The same text is copied into packet-2.md.
>
> CLAUDE.md says nothing private ships, and the evidence note says local paths were swapped for <repo> for that
> reason. The swap missed these two attributes and the pre-commit scan did not catch them. Committed evidence must
> hold no local identity.

## Where the text is

- `docs/trace/bug2/findings/2-evidence/Aries.Bookings.Architecture.Tests.xml` line 1, introduced in 1e4303b.
- `docs/trace/bug2/packet-2.md` (the diff of that file), introduced in 1742cbe.
- Not on main, not on GitHub: `git log --all -S` finds only those two bug2 commits, and bug2 has never been pushed.
  A forward fix removes it from HEAD but leaves it in both commits, which `merge --no-ff` would carry to main.

## How it got in

The orchestrator copied the failed run's xunit report into evidence (harness e2e-g4-evidence, FAIL-1 step 1). Its
redaction `sed` replaced only path prefixes. The pre-commit privacy scan (`.claude/hooks/privacy.txt`) matched the
paths, but it has no pattern for xunit's `computer=` and `user=` attributes, so it passed the file once the paths were
gone. The packet script then copied the diff into packet-2.md, and the same scan passed it too.
