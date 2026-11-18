import { Injectable, Signal, computed } from '@angular/core';

// web-architecture C6: the signed-in session as signals, kept in sessionStorage under one key. Shell: green fills it in.

export type Role = 'Admin' | 'Member';

/** api-contract C9 `User`. */
export interface User {
  id: string;
  name: string;
  email: string;
  role: Role;
  isDriver: boolean;
  active: boolean;
}

/** api-contract C9 `Session`. */
export interface Session {
  accessToken: string;
  expiresAt: string;
  user: User;
}

/** The one sessionStorage key (web-architecture C6). */
export const SESSION_STORAGE_KEY = 'aries.session';

const notImplemented = (what: string) => computed<never>(() => {
  throw new Error(`Not implemented: SessionStore.${what}`);
});

@Injectable({ providedIn: 'root' })
export class SessionStore {
  readonly accessToken: Signal<string | null> = notImplemented('accessToken');
  readonly user: Signal<User | null> = notImplemented('user');
  readonly expiresAt: Signal<string | null> = notImplemented('expiresAt');
  /** True while a session is held and its `expiresAt` hasn't passed. */
  readonly isSignedIn: Signal<boolean> = notImplemented('isSignedIn');

  /** Holds the session and writes it to sessionStorage. */
  set(session: Session): void {
    throw new Error(`Not implemented: SessionStore.set(${session.user.id})`);
  }

  /** Forgets the session and removes it from sessionStorage. */
  clear(): void {
    throw new Error('Not implemented: SessionStore.clear');
  }
}
