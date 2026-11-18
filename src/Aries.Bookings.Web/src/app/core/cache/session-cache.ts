import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

// web-architecture C5a (UX-3): reference data held in memory for the session. Shell: green fills it in.

/** The only keys that may be cached. Availability, search, bookings, activity, utilisation, users, demo accounts and
 * assistant calls never are. */
export type CacheKey = 'me' | 'resources' | 'catering-items' | `rules:${string}`;

@Injectable({ providedIn: 'root' })
export class SessionCache {
  /** The cached value for `key`, or `load()` called once and shared (`shareReplay(1)`). A failed load is not kept. */
  get<T>(key: CacheKey, load: () => Observable<T>): Observable<T> {
    throw new Error(`Not implemented: SessionCache.get(${key}, ${load.name})`);
  }

  /** Forgets everything: after any 2xx non-GET /api call, and on sign-out. */
  clear(): void {
    throw new Error('Not implemented: SessionCache.clear');
  }
}
