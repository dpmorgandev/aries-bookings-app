import { CanActivateFn } from '@angular/router';

// web-architecture C5: no live session → /sign-in?returnUrl=…  Shell: green fills it in.
export const authGuard: CanActivateFn = (_route, state) => {
  throw new Error(`Not implemented: authGuard(${state.url})`);
};
