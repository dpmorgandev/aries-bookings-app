import { Injectable } from '@angular/core';
import { Observable, shareReplay, tap } from 'rxjs';

// web-architecture C5a (UX-3): reference data held in memory for the session.

/** The only keys that may be cached. Availability, search, bookings, activity, utilisation, users, demo accounts and
 * assistant calls never are. */
export type CacheKey = 'me' | 'resources' | 'catering-items' | `rules:${string}`;

@Injectable({ providedIn: 'root' })
export class SessionCache {
  private readonly entries = new Map<CacheKey, Observable<unknown>>();

  /** The cached value for `key`, or `load()` called once and shared (`shareReplay(1)`). A failed load is not kept. */
  get<T>(key: CacheKey, load: () => Observable<T>): Observable<T> {
    const cached = this.entries.get(key);
    if (cached) return cached as Observable<T>;
    const shared = load().pipe(
      tap({ error: () => this.entries.delete(key) }),
      shareReplay(1),
    );
    this.entries.set(key, shared);
    return shared;
  }

  /** Forgets everything: after any 2xx non-GET /api call, and on sign-out. */
  clear(): void {
    this.entries.clear();
  }
}
