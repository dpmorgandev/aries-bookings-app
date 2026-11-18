import { Injectable, Signal, computed, signal } from '@angular/core';

// web-architecture C6: the signed-in session as signals, kept in sessionStorage under one key.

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

function isSession(value: unknown): value is Session {
  if (typeof value !== 'object' || value === null) return false;
  const candidate = value as Partial<Session>;
  return typeof candidate.accessToken === 'string' && typeof candidate.expiresAt === 'string'
    && typeof candidate.user === 'object' && candidate.user !== null;
}

function isLive(session: Session): boolean {
  return Date.parse(session.expiresAt) > Date.now();
}

/** The stored session, or null when there is none, it is unreadable or it has expired (the key is then removed). */
function readStored(): Session | null {
  const stored = sessionStorage.getItem(SESSION_STORAGE_KEY);
  if (stored === null) return null;
  let parsed: unknown = null;
  try {
    parsed = JSON.parse(stored);
  } catch (error) {
    if (!(error instanceof SyntaxError)) throw error;
  }
  if (isSession(parsed) && isLive(parsed)) return parsed;
  sessionStorage.removeItem(SESSION_STORAGE_KEY);
  return null;
}

@Injectable({ providedIn: 'root' })
export class SessionStore {
  private readonly session = signal<Session | null>(readStored());

  readonly accessToken: Signal<string | null> = computed(() => this.session()?.accessToken ?? null);
  readonly user: Signal<User | null> = computed(() => this.session()?.user ?? null);
  readonly expiresAt: Signal<string | null> = computed(() => this.session()?.expiresAt ?? null);
  /** True while a session is held and its `expiresAt` hasn't passed. */
  readonly isSignedIn: Signal<boolean> = computed(() => {
    const held = this.session();
    return held !== null && isLive(held);
  });

  /** Holds the session and writes it to sessionStorage. */
  set(session: Session): void {
    sessionStorage.setItem(SESSION_STORAGE_KEY, JSON.stringify(session));
    this.session.set(session);
  }

  /** Forgets the session and removes it from sessionStorage. */
  clear(): void {
    sessionStorage.removeItem(SESSION_STORAGE_KEY);
    this.session.set(null);
  }
}
