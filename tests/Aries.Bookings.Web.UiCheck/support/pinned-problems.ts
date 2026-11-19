// api-contract C2.8 "Signed words" (F3/10; David, 2026-11-18): the problem bodies a UI check answers a route with
// are these rows, word for word, as the API sends them. A new row is added here only after api-contract C2.8 has it.

/** 403 USER-2, wrong role (C3.4): the API's one sentence for every route (a screen's forbidden state shows its own
 * signed line instead, web-architecture C7). */
export const roleRefused = (instance: string) => ({
  type: '/problems/user-2', title: 'Not allowed', status: 403,
  detail: "Your role can't use this route. Sign in as an Admin to continue.",
  instance, ruleId: 'USER-2', traceId: '00-design-fixture',
});

/** The detail of the role refusal, which a forbidden state must not show (web-architecture C7). */
export const ROLE_REFUSED_DETAIL = roleRefused('/api').detail;
