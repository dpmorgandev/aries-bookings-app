import { HttpInterceptorFn } from '@angular/common/http';

// api-contract C3.6 (AUDIT-1): every /api call from the app says `X-Client: web`, so the audit records the UI channel.
export const clientInterceptor: HttpInterceptorFn = (req, next) => {
  if (!req.url.startsWith('/api/')) return next(req);
  return next(req.clone({ setHeaders: { 'X-Client': 'web' } }));
};
