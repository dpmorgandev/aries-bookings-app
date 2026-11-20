import { provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { By } from '@angular/platform-browser';
import { Router } from '@angular/router';
import { App } from './app';
import { appConfig } from './app.config';
import { Session, SessionStore } from './core/auth/session.store';
import { Shell } from './shell/shell';

// seed.json's demo member; the browser clock is pinned to TestClock.Now (2026-11-24T09:00:00Z), inside the session.
const sam: Session = {
  accessToken: 'token-for-sam', expiresAt: '2026-11-24T17:00:00Z',
  user: { id: '00000000-0000-4000-8000-100000000002', name: 'Sam Okafor', email: 'sam.okafor@example.com', role: 'Member', isDriver: true, active: true },
};

describe('App', () => {
  it('creates the shell with its router outlet', async () => {
    await TestBed.configureTestingModule({ imports: [App] }).compileComponents();
    const fixture = TestBed.createComponent(App);
    expect(fixture.nativeElement.querySelector('router-outlet')).not.toBeNull();
  });

  // design-system C7, web-architecture C3 and C5 (F11): the app draws the app-shell around a signed-in route, with the
  // routed screen inside the shell's main, and no shell once there is no session.
  describe('where the app-shell sits', () => {
    beforeEach(() => {
      vi.useFakeTimers({ toFake: ['Date'] });
      vi.setSystemTime(new Date('2026-11-24T09:00:00Z'));
      sessionStorage.clear();
      TestBed.configureTestingModule({ providers: [...appConfig.providers, provideHttpClientTesting()] });
    });

    afterEach(() => {
      vi.useRealTimers();
      sessionStorage.clear();
    });

    async function at(url: string) {
      const fixture = TestBed.createComponent(App);
      await TestBed.inject(Router).navigateByUrl(url);
      fixture.detectChanges();
      await fixture.whenStable();
      fixture.detectChanges();
      return fixture;
    }

    it('USER-2 · a signed-in member on /find gets the app-shell, with the Find screen inside the shell’s main', async () => {
      TestBed.inject(SessionStore).set(sam);

      const fixture = await at('/find');

      const shell = fixture.debugElement.query(By.directive(Shell));
      expect(shell, 'the app-shell').not.toBeNull();
      const main = (shell?.nativeElement as HTMLElement | undefined)?.querySelector('main');
      expect(main, 'the shell’s main').toBeTruthy();
      expect(main?.querySelector('[data-region="page-header"]'), 'the Find screen’s page-header inside it').not.toBeNull();
    });

    // Review round 1, R2: after the session ends the app goes to a different guarded URL, as a person does (F4-6.4:
    // Sign out, then /bookings), so the default router runs authGuard; no same-URL reload is needed for this.
    it('USER-2 · when the session ends the app stops drawing the app-shell: /find, then /bookings lands on /sign-in with none', async () => {
      TestBed.inject(SessionStore).set(sam);
      const fixture = await at('/find');
      expect(fixture.debugElement.query(By.directive(Shell)), 'the app-shell while signed in').not.toBeNull();

      TestBed.inject(SessionStore).clear();
      await TestBed.inject(Router).navigateByUrl('/bookings');
      fixture.detectChanges();
      await fixture.whenStable();
      fixture.detectChanges();

      expect(TestBed.inject(Router).url).toBe('/sign-in?returnUrl=%2Fbookings');
      expect(fixture.debugElement.query(By.directive(Shell)), 'the app-shell after the session ended').toBeNull();
    });
  });
});
