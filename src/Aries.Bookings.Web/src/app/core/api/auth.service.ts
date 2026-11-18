import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { Role, Session, SessionStore, User } from '../auth/session.store';
import { SessionCache } from '../cache/session-cache';

// api-contract C8.1, web-architecture C5a and C6 (USER-2).

/** `GET /api/demo-accounts` entry. */
export interface DemoAccount {
  userId: string;
  name: string;
  role: Role;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly store = inject(SessionStore);
  private readonly cache = inject(SessionCache);
  private readonly router = inject(Router);

  /** `GET /api/demo-accounts`, never cached; a 404 means the picker is off. */
  demoAccounts(): Observable<DemoAccount[]> {
    return this.http.get<DemoAccount[]>('/api/demo-accounts');
  }

  /** `POST /api/sessions` `{ email, password }`; on 201 the session store holds the session. */
  signIn(email: string, password: string): Observable<Session> {
    return this.http.post<Session>('/api/sessions', { email, password }).pipe(tap((session) => this.store.set(session)));
  }

  /** `POST /api/demo-sessions` `{ userId }`, no password; on 201 the session store holds the session. */
  signInAs(userId: string): Observable<Session> {
    return this.http.post<Session>('/api/demo-sessions', { userId }).pipe(tap((session) => this.store.set(session)));
  }

  /** `GET /api/me` through the session cache (key `me`). */
  me(): Observable<User> {
    return this.cache.get('me', () => this.http.get<User>('/api/me'));
  }

  /** Clears the session store, sessionStorage and the session cache, then goes to /sign-in. */
  signOut(): void {
    this.store.clear();
    this.cache.clear();
    void this.router.navigateByUrl('/sign-in');
  }
}
