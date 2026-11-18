# F3 finding 10 · evidence

Source: review (round 1), the same event as F3/8. `docs/trace/F3/verdicts/1-reviewer.json`; verbatim findings in
`docs/trace/F3/findings/8-evidence.md`.

## The cause to investigate

R2, R3 (P1) and R6 (P2): the 409 details for duplicate email and duplicate resource name differ from the signed violation pages' words; some web mocks (USER-3 409/403, RES-2 409) use invented words.

## Second distinct cause named by F3/8's investigator (`docs/trace/F3/findings/8.json`, root_cause "Also")

Also (R2, R3, same cause as F3/4, reuse key sign-in-401-copy-unpinned-api-detail-diverges-from-signed-screen, with different_approach): the API's duplicate messages differ from the signed words. For a duplicate email, src/Aries.Bookings.Services/UserService.cs:138 sends 'A user with the email … already exists. Use a different email, or edit that user instead.', but the signed variant says 'maya.chen@example.com is already used by another user. Enter a different email.' (docs/design/fixture/variants/user-409.json:12, docs/design/screens/admin-users/violation.html:49). For a duplicate name, src/Aries.Bookings.Services/ResourceService.cs:159 sends 'A Room named "Thames" already exists. Use a different name, or edit that Room instead.', but the signed variant says 'A resource called Thames already exists. Choose another name.' (docs/design/fixture/variants/resource-409.json:17, docs/design/screens/admin-resources/violation.html:50). F3/4's fix pinned only the sign-in 401 in C3.5 (api-contract.md:77-80), not the general rule that a detail a signed variant shows is sent word for word. So api-contract C8.2 and C8.3 still leave the 409 words open.

Also (R6, corrected): the USER-1 and RES-1 mocks in the web specs (admin-users.spec.ts:27, admin-resource.spec.ts:152) use the signed variant words, which is right, so they are not invented. The mocks that are invented are USER-3 409 (admin-users.spec.ts:257, against the domain's own words at src/Aries.Bookings.Domain/Users/User.cs:61), USER-3 403 (admin-users.spec.ts:273) and RES-2 409 (admin-resource.spec.ts:209 and problem.spec.ts:75, against src/Aries.Bookings.Domain/Resources/Resource.cs:97). These fold into the R2/R3 finding.
