import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { SessionStore } from '../auth/session.store';
import { SessionCache } from '../cache/session-cache';
import { toProblem } from './problem';

const SIGN_IN = '/sign-in';

// web-architecture C7: on 401 clear the session and go to /sign-in; on any error rethrow toProblem(err).
// It shows nothing itself.
export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const session = inject(SessionStore);
  const cache = inject(SessionCache);
  const router = inject(Router);
  return next(req).pipe(
    catchError((err: unknown) => {
      if (!(err instanceof HttpErrorResponse)) return throwError(() => err);
      if (err.status === 401) {
        session.clear();
        cache.clear();
        returnToSignIn(router);
      }
      return throwError(() => toProblem(err));
    }),
  );
};

/** Already on the sign-in page (a refused sign-in is also a 401): stay, so its `returnUrl` is kept. */
function returnToSignIn(router: Router): void {
  const here = router.url;
  if (here.startsWith(SIGN_IN)) return;
  const returnUrl = here === '/' ? undefined : here;
  void router.navigate([SIGN_IN], { queryParams: returnUrl ? { returnUrl } : undefined });
}
