import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { Role, SessionStore } from './session.store';

// web-architecture C5: the wrong role is turned away to the not-found screen's forbidden state, which names the path
// (flows FL-1 step 5). Guards are for the user, not for security: the API checks every route.
export function roleGuard(role: Role): CanActivateFn {
  return (_route, state) => {
    if (inject(SessionStore).user()?.role === role) return true;
    return inject(Router).createUrlTree(['/forbidden'], { queryParams: { path: state.url } });
  };
}
