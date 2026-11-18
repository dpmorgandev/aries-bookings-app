import { HttpInterceptorFn } from '@angular/common/http';

// web-architecture C7: on 401 clear the session and go to /sign-in; on any error rethrow toProblem(err).
// It shows nothing itself. Shell: green fills it in.
export const errorInterceptor: HttpInterceptorFn = (req) => {
  throw new Error(`Not implemented: errorInterceptor(${req.method} ${req.url})`);
};
