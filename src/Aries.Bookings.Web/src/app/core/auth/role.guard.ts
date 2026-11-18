import { CanActivateFn } from '@angular/router';
import { Role } from './session.store';

// web-architecture C5: the wrong role is turned away (the not-found screen's forbidden state, flows FL-1 step 5).
// Guards are for the user, not for security: the API checks every route. Shell: green fills it in.
export function roleGuard(role: Role): CanActivateFn {
  return (_route, state) => {
    throw new Error(`Not implemented: roleGuard(${role}) for ${state.url}`);
  };
}
