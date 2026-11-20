# 05 · web-tester · F11 · red · round 2 (finding F11/1) · after F11/1 criterion amendment

Node: F11 · App shell
Worktree: .claude/worktrees/F11 (HEAD f1ced7a)

## Task

Follow-up to 04. Your criterion conflict is ruled: F11-1.1's meta is amended in
`docs/trace/F11/findings/1.json` (commit f1ced7a). The loading header's meta must read what the ready state shows
from the API: `Room · London office · L4, 8 seats · Times are UK time.` (the API has no floor field; the signed
page's "L4" gap is left to David, outside F11).

Change only the two UiCheck meta tests in `tests/Aries.Bookings.Web.UiCheck/parity/book.spec.ts` (≈ line 216-220)
to expect exactly that text (whitespace-normalised). Keep everything else from round 04 as it is. Run those two tests
alone and say how they fail at HEAD (they should still fail: the header has no resource while the read is held).
Nothing staged or committed.

## Reply: one JSON object as your agent file says
