import { HttpContextToken, HttpInterceptorFn } from '@angular/common/http';

// web-architecture C5a, api-contract C11 (API-5). Shell: green fills in the interceptor.

/** The key `writeAction` made for this user action; an api service puts it on the request's context. */
export const IDEMPOTENCY_KEY = new HttpContextToken<string | null>(() => null);

/** Copies IDEMPOTENCY_KEY to the `Idempotency-Key` header on the five create calls of api-contract C11.1 (and no
 * other request); a create call with no key gets a fresh one here. */
export const idempotencyInterceptor: HttpInterceptorFn = (req) => {
  throw new Error(`Not implemented: idempotencyInterceptor(${req.method} ${req.url})`);
};
