import { ChangeDetectionStrategy, Component } from '@angular/core';

/** The admin users screen (docs/design/screens/admin-users): user table, add user, deactivate (USER-1, USER-3, UX-2).
 * Shell: renders nothing; green builds it. */
@Component({
  selector: 'app-admin-users',
  templateUrl: './admin-users.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AdminUsers {}
