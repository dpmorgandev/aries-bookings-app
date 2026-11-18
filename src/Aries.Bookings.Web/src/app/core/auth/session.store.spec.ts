import { TestBed } from '@angular/core/testing';
import { SESSION_STORAGE_KEY, Session, SessionStore } from './session.store';

// web-architecture C6, testing C9. The browser clock is pinned to TestClock.Now (2026-11-24T09:00:00Z).
const priya: Session = {
  accessToken: 'token-for-priya',
  expiresAt: '2026-11-24T17:00:00Z',
  user: { id: '00000000-0000-4000-8000-100000000001', name: 'Priya Shah', email: 'priya.shah@example.com', role: 'Admin', isDriver: false, active: true },
};

describe('SessionStore', () => {
  beforeEach(() => {
    vi.useFakeTimers({ toFake: ['Date'] });
    vi.setSystemTime(new Date('2026-11-24T09:00:00Z'));
    sessionStorage.clear();
    localStorage.clear();
  });

  afterEach(() => {
    vi.useRealTimers();
    sessionStorage.clear();
  });

  it('USER-2 · set holds the token, user and expiry as signals', () => {
    const store = TestBed.inject(SessionStore);

    store.set(priya);

    expect(store.accessToken()).toBe('token-for-priya');
    expect(store.user()?.name).toBe('Priya Shah');
    expect(store.expiresAt()).toBe('2026-11-24T17:00:00Z');
    expect(store.isSignedIn()).toBe(true);
  });

  it('USER-2 · set writes the session to sessionStorage under aries.session and nothing to localStorage', () => {
    TestBed.inject(SessionStore).set(priya);

    expect(sessionStorage.getItem(SESSION_STORAGE_KEY)).not.toBeNull();
    expect(localStorage.length).toBe(0);
  });

  it('USER-2 · a stored session that has not expired is read back on start', () => {
    TestBed.inject(SessionStore).set(priya);
    TestBed.resetTestingModule();

    const restarted = TestBed.inject(SessionStore);

    expect(restarted.isSignedIn()).toBe(true);
    expect(restarted.user()?.email).toBe('priya.shah@example.com');
  });

  it('USER-2 · a stored session whose expiresAt has passed is dropped on start', () => {
    TestBed.inject(SessionStore).set({ ...priya, expiresAt: '2026-11-24T08:59:00Z' });
    TestBed.resetTestingModule();

    const restarted = TestBed.inject(SessionStore);

    expect(restarted.isSignedIn()).toBe(false);
    expect(restarted.accessToken()).toBeNull();
    expect(sessionStorage.getItem(SESSION_STORAGE_KEY)).toBeNull();
  });

  it('USER-2 · clear forgets the session and removes the sessionStorage key', () => {
    const store = TestBed.inject(SessionStore);
    store.set(priya);

    store.clear();

    expect(store.isSignedIn()).toBe(false);
    expect(store.user()).toBeNull();
    expect(sessionStorage.getItem(SESSION_STORAGE_KEY)).toBeNull();
  });
});
