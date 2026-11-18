import { HttpEventType, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { tap } from 'rxjs';
import { SessionCache } from './session-cache';

// web-architecture C5a (UX-3): clear the session cache after any 2xx response to a non-GET /api/ request.
export const cacheInterceptor: HttpInterceptorFn = (req, next) => {
  const cache = inject(SessionCache);
  const isWrite = req.method !== 'GET' && req.url.startsWith('/api/');
  return next(req).pipe(
    tap((event) => {
      if (isWrite && event.type === HttpEventType.Response) cache.clear();
    }),
  );
};
