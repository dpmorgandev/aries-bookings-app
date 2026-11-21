import { ChangeDetectionStrategy, Component } from '@angular/core';

/** The activity screen (docs/design/screens/activity; AUDIT-2, API-4): every user's entries for an Admin, a Member's
 * own for a Member. Red shell (F6): it renders nothing until the web-builder builds it from the kit. */
@Component({
  selector: 'app-activity',
  templateUrl: './activity.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Activity {}
