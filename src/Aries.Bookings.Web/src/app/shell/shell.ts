import { ChangeDetectionStrategy, Component, computed, inject } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { SessionStore } from '../core/auth/session.store';
import { SessionCache } from '../core/cache/session-cache';

interface NavLink {
  label: string;
  path: string;
}

// design-system C7 and C10, web-architecture C3, C5 and C6: the nav per role, as the signed `app-shell` snippets have it.
// The Assistant opener is F7's.
const MEMBER_NAV: NavLink[] = [
  { label: 'Find', path: '/find' },
  { label: 'My bookings', path: '/bookings' },
  { label: 'Activity', path: '/activity' },
];
const ADMIN_NAV: NavLink[] = [
  { label: 'Find', path: '/find' },
  { label: 'My bookings', path: '/bookings' },
  { label: 'All bookings', path: '/admin/bookings' },
  { label: 'Resources', path: '/admin/resources' },
  { label: 'Users', path: '/admin/users' },
  { label: 'Utilisation', path: '/admin/utilisation' },
  { label: 'Activity', path: '/activity' },
];

@Component({
  selector: 'app-shell',
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [RouterLink, RouterLinkActive, RouterOutlet],
  templateUrl: './shell.html',
  host: {
    class: 'k-app-shell',
    '[attr.data-comp]': '"app-shell · layout · " + role().toLowerCase()',
  },
})
export class Shell {
  private readonly session = inject(SessionStore);
  private readonly cache = inject(SessionCache);
  private readonly router = inject(Router);

  protected readonly user = this.session.user;
  protected readonly role = computed(() => this.user()?.role ?? 'Member');
  protected readonly mainId = computed(() => `main-${this.role().toLowerCase()}`);
  protected readonly links = computed(() => (this.role() === 'Admin' ? ADMIN_NAV : MEMBER_NAV));

  /** The skip link's href is a fragment, which under <base href="/"> would reload the app: focus the main instead. */
  protected skipToMain(event: Event, main: HTMLElement): void {
    event.preventDefault();
    main.focus();
  }

  /** web-architecture C6. */
  protected signOut(): void {
    this.session.clear();
    this.cache.clear();
    void this.router.navigateByUrl('/sign-in');
  }
}
