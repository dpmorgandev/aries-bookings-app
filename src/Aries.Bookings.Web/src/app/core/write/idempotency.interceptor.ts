import { HttpContextToken, HttpInterceptorFn } from '@angular/common/http';

// web-architecture C5a, api-contract C11 (API-5).

/** The key `writeAction` made for this user action; an api service puts it on the request's context. */
export const IDEMPOTENCY_KEY = new HttpContextToken<string | null>(() => null);

const HEADER = 'Idempotency-Key';

/** The five create calls of api-contract C11.1. No other route reads the header. */
const CREATE_ROUTES: readonly RegExp[] = [
  /^\/api\/(bookings|users|resources)$/,
  /^\/api\/resources\/[^/]+\/blocks$/,
  /^\/api\/assistant\/proposals\/[^/]+\/confirmation$/,
];

function isCreateCall(method: string, url: string): boolean {
  const path = url.split('?')[0];
  return method === 'POST' && CREATE_ROUTES.some((route) => route.test(path));
}

/** Copies IDEMPOTENCY_KEY to the `Idempotency-Key` header on the five create calls of api-contract C11.1 (and no
 * other request); a create call with no key gets a fresh one here. */
export const idempotencyInterceptor: HttpInterceptorFn = (req, next) => {
  if (!isCreateCall(req.method, req.url)) return next(req);
  const key = req.context.get(IDEMPOTENCY_KEY) ?? crypto.randomUUID();
  return next(req.clone({ setHeaders: { [HEADER]: key } }));
};
