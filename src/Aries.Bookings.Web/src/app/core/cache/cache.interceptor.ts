import { HttpInterceptorFn } from '@angular/common/http';

// web-architecture C5a (UX-3): clear the session cache after any 2xx response to a non-GET /api/ request.
// Shell: green fills it in.
export const cacheInterceptor: HttpInterceptorFn = (req) => {
  throw new Error(`Not implemented: cacheInterceptor(${req.method} ${req.url})`);
};
