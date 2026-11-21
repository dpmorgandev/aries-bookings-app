import { ChangeDetectionStrategy, Component, computed, effect, inject, untracked } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { SessionStore } from '../core/auth/session.store';
import { SessionCache } from '../core/cache/session-cache';
import { UiFollowStore } from '../core/follow/ui-follow.store';
import { AssistantChat } from '../features/assistant/assistant-chat';
import { AssistantPanel } from '../features/assistant/assistant-panel/assistant-panel';

interface NavLink {
  label: string;
  path: string;
}

// design-system C7 and C10, web-architecture C3, C5 and C6: the nav per role, as the signed `app-shell` snippets have it.
// The Assistant opener and the panel it opens (an aside after the main, open across screens) are F7's (web-architecture C8).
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
  imports: [AssistantPanel, RouterLink, RouterLinkActive, RouterOutlet],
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
  private readonly chat = inject(AssistantChat);
  private readonly follow = inject(UiFollowStore);

  protected readonly user = this.session.user;
  protected readonly isAssistantOpen = this.follow.panelOpen;
  protected readonly role = computed(() => this.user()?.role ?? 'Member');
  protected readonly mainId = computed(() => `main-${this.role().toLowerCase()}`);
  protected readonly links = computed(() => (this.role() === 'Admin' ? ADMIN_NAV : MEMBER_NAV));

  constructor() {
    // AGENT-6: the status is asked once after sign-in, so the panel knows at once whether the assistant is on.
    effect(() => {
      const signedIn = this.user();
      if (signedIn) untracked(() => this.chat.begin(signedIn.id));
    });
  }

  /** The skip link's href is a fragment, which under <base href="/"> would reload the app: focus the main instead. */
  protected skipToMain(event: Event, main: HTMLElement): void {
    event.preventDefault();
    main.focus();
  }

  protected toggleAssistant(): void {
    if (this.isAssistantOpen()) this.follow.closePanel();
    else this.follow.openPanel();
  }

  /** web-architecture C6; the conversation is forgotten with the session (C8). */
  protected signOut(): void {
    this.chat.forget();
    this.follow.reset();
    this.session.clear();
    this.cache.clear();
    void this.router.navigateByUrl('/sign-in');
  }
}
