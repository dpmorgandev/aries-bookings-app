# F3 finding 9 · evidence

Source: david. Change request during FAIL-1 for F3/8, at HEAD 6e20441, answering the security verdict's note
(`docs/trace/F3/verdicts/1-security.json`, notes: "Not raised: an admin can deactivate or demote themselves,
including the last admin, which would lock admin access out. The contracts do not forbid it").

## David's words, verbatim

> admin cannot deactivate or demote themselves they can to another admin

## Reading (for the investigator to confirm against the code and contracts)

- The signed-in admin's own deactivation and own role change (Admin to Member) are refused.
- An admin may deactivate or demote a different admin.
- Touches USER-3 (deactivate) and USER-1 (role). Today nothing refuses either (security note above).
