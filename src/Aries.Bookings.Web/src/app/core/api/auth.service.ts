import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Role, Session, User } from '../auth/session.store';

// api-contract C8.1, web-architecture C6 (USER-2). Shell: green fills it in.

/** `GET /api/demo-accounts` entry. */
export interface DemoAccount {
  userId: string;
  name: string;
  role: Role;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  /** `GET /api/demo-accounts`, never cached; a 404 means the picker is off. */
  demoAccounts(): Observable<DemoAccount[]> {
    throw new Error('Not implemented: AuthService.demoAccounts');
  }

  /** `POST /api/sessions` `{ email, password }`; on 201 the session store holds the session. */
  signIn(email: string, password: string): Observable<Session> {
    throw new Error(`Not implemented: AuthService.signIn(${email}, ${password.length} chars)`);
  }

  /** `POST /api/demo-sessions` `{ userId }`, no password; on 201 the session store holds the session. */
  signInAs(userId: string): Observable<Session> {
    throw new Error(`Not implemented: AuthService.signInAs(${userId})`);
  }

  /** `GET /api/me` through the session cache (key `me`). */
  me(): Observable<User> {
    throw new Error('Not implemented: AuthService.me');
  }

  /** Clears the session store, sessionStorage and the session cache, then goes to /sign-in. */
  signOut(): void {
    throw new Error('Not implemented: AuthService.signOut');
  }
}
