import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Type } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { Routes, provideRouter, withComponentInputBinding } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { Session, SessionStore } from '../app/core/auth/session.store';
import { cacheInterceptor } from '../app/core/cache/cache.interceptor';
import { errorInterceptor } from '../app/core/problem/error.interceptor';
import { idempotencyInterceptor } from '../app/core/write/idempotency.interceptor';
import { screenOf } from './screen-harness';

// F6: a screen opened through the router at its own path, with web-architecture C5's input binding, so a screen that
// keeps its filters, page or open dialog in the URL (the signed filter-bar is a GET form; the pagination and the
// row's Cancel are `?page=` and `?cancel=` links) and one that keeps them in signals are tested alike. Test code only.

export interface Routed {
  harness: RouterTestingHarness;
  backend: HttpTestingController;
  s: ReturnType<typeof screenOf<unknown>>;
}

/** Opens `url` signed in as `session`'s user, with `path` routed to `component` and every other path to nothing. */
export async function openRouted(path: string, component: Type<unknown>, url: string, session: Session | null): Promise<Routed> {
  const routes: Routes = [{ path, component }, { path: '**', children: [] }];
  TestBed.configureTestingModule({
    providers: [
      provideRouter(routes, withComponentInputBinding()),
      provideHttpClient(withInterceptors([idempotencyInterceptor, cacheInterceptor, errorInterceptor])),
      provideHttpClientTesting(),
    ],
  });
  if (session) TestBed.inject(SessionStore).set(session);
  const backend = TestBed.inject(HttpTestingController);
  const harness = await RouterTestingHarness.create();
  await harness.navigateByUrl(url);
  const s = screenOf(harness.fixture);
  await s.settle();
  return { harness, backend, s };
}
