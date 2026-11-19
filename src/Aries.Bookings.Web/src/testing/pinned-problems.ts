// api-contract C2.8 "Signed words" (F3/10; David, 2026-11-18): every problem body a web spec mocks is one of these
// rows, word for word, filled with seed.json's values (docs/design/fixture/seed.json). Web specs mock a refusal only
// from here. A new row is added here only after api-contract C2.8 has it. Test data only: no app code imports this.

const priya = '00000000-0000-4000-8000-100000000001';
const ben = '00000000-0000-4000-8000-100000000007';
const hampstead = '00000000-0000-4000-8000-200000000004';

export const PINNED_PROBLEMS = {
  /** 401 sign-in (C3.5). */
  signInRefused: {
    type: '/problems/unauthenticated', title: 'Not signed in', status: 401,
    detail: 'Email or password not recognised', instance: '/api/sessions', ruleId: 'USER-2', traceId: '00-c2-8-sign-in-401',
  },
  /** 409 USER-1, `POST /api/users` with seed Maya Chen's email. */
  duplicateEmail: {
    type: '/problems/user-1', title: 'Email already used', status: 409,
    detail: 'maya.chen@example.com is already used by another user. Enter a different email.',
    instance: '/api/users', ruleId: 'USER-1', traceId: '00-c2-8-user-1-409',
  },
  /** 409 RES-1, `POST /api/resources` (or `PUT`) with seed Thames's name. */
  duplicateName: {
    type: '/problems/res-1', title: 'Name already used', status: 409,
    detail: 'A resource called Thames already exists. Choose another name.',
    instance: '/api/resources', ruleId: 'RES-1', traceId: '00-c2-8-res-1-409',
  },
  /** 403 USER-2, wrong role (C3.4): one sentence for every route. */
  roleRefused: {
    type: '/problems/user-2', title: 'Not allowed', status: 403,
    detail: "Your role can't use this route. Sign in as an Admin to continue.",
    instance: '/api/resources', ruleId: 'USER-2', traceId: '00-c2-8-user-2-403',
  },
  /** 403 USER-3, a write by a deactivated user (C3.5). */
  deactivatedActor: {
    type: '/problems/user-3', title: 'Not allowed', status: 403,
    detail: "Your account is deactivated, so it can't make changes. Sign in with an active account to continue.",
    instance: '/api/users', ruleId: 'USER-3', traceId: '00-c2-8-user-3-403',
  },
  /** 409 USER-3, seed Ben Carter deactivated a second time. */
  alreadyDeactivated: {
    type: '/problems/user-3', title: 'Conflict', status: 409,
    detail: 'Ben Carter is already deactivated, so nothing changed. Pick an active user to deactivate.',
    instance: `/api/users/${ben}/deactivation`, ruleId: 'USER-3', traceId: '00-c2-8-user-3-409',
  },
  /** 422 USER-3, seed admin Priya Shah deactivating her own account (C8.2). */
  ownDeactivation: {
    type: '/problems/user-3', title: 'Rule not met', status: 422,
    detail: "You can't deactivate your own account, Priya Shah. Ask another admin to deactivate it.",
    instance: `/api/users/${priya}/deactivation`, ruleId: 'USER-3',
    violations: [{ ruleId: 'USER-3', detail: "You can't deactivate your own account, Priya Shah. Ask another admin to deactivate it." }],
    traceId: '00-c2-8-user-3-422',
  },
  /** 422 USER-1, seed admin Priya Shah changing her own role from Admin to Member (C8.2). */
  ownDemotion: {
    type: '/problems/user-1', title: 'Rule not met', status: 422,
    detail: "You can't change your own role from Admin to Member, Priya Shah. Ask another admin to change it.",
    instance: `/api/users/${priya}`, ruleId: 'USER-1',
    violations: [{ ruleId: 'USER-1', detail: "You can't change your own role from Admin to Member, Priya Shah. Ask another admin to change it." }],
    traceId: '00-c2-8-user-1-422',
  },
  /** 409 RES-2, seed Hampstead retired a second time. */
  alreadyRetired: {
    type: '/problems/res-2', title: 'Conflict', status: 409,
    detail: 'Hampstead is already retired, so nothing changed. Pick a resource that is still active.',
    instance: `/api/resources/${hampstead}/retirement`, ruleId: 'RES-2', traceId: '00-c2-8-res-2-409',
  },
  /** 422 RES-1 attributes, one violation: a Car with no plate. */
  carNeedsPlate: {
    type: '/problems/res-1', title: 'Rule not met', status: 422,
    detail: 'A Car needs a plate. Give its number plate.',
    instance: '/api/resources', ruleId: 'RES-1',
    violations: [{ ruleId: 'RES-1', detail: 'A Car needs a plate. Give its number plate.' }],
    traceId: '00-c2-8-res-1-422-one',
  },
  /** 422 RES-1 attributes, two violations of a Car (features, then plate: the domain's order). */
  carAttributes: {
    type: '/problems/res-1', title: 'Rule not met', status: 422, detail: '2 rules failed.',
    instance: '/api/resources', ruleId: 'RES-1',
    violations: [
      { ruleId: 'RES-1', detail: 'A Car has no features, but Screen was given. Remove the features.' },
      { ruleId: 'RES-1', detail: 'A Car needs a plate. Give its number plate.' },
    ],
    traceId: '00-c2-8-res-1-422-car',
  },
  /** 422 RES-1 attributes, two violations of a Room (seats, then plate: the domain's order). */
  roomAttributes: {
    type: '/problems/res-1', title: 'Rule not met', status: 422, detail: '2 rules failed.',
    instance: '/api/resources', ruleId: 'RES-1',
    violations: [
      { ruleId: 'RES-1', detail: 'A Room needs at least 1 seat; none was given. Give its seats as a whole number of 1 or more.' },
      { ruleId: 'RES-1', detail: 'A Room has no plate, but "AR24 BKA" was given. Remove the plate.' },
    ],
    traceId: '00-c2-8-res-1-422-room',
  },
} as const;
