import { HttpInterceptorFn } from '@angular/common/http';

// web-architecture C6: `Authorization: Bearer <accessToken>` on `/api/` requests only. Shell: green fills it in.
export const authInterceptor: HttpInterceptorFn = (req) => {
  throw new Error(`Not implemented: authInterceptor(${req.method} ${req.url})`);
};
