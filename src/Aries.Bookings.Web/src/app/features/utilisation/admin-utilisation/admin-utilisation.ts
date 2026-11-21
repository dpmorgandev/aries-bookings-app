import { ChangeDetectionStrategy, Component } from '@angular/core';

/** The admin-utilisation screen (docs/design/screens/admin-utilisation; UTIL-1, UTIL-3, UTIL-4). Red shell (F6): it
 * renders nothing until the web-builder builds it from the kit. */
@Component({
  selector: 'app-admin-utilisation',
  templateUrl: './admin-utilisation.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AdminUtilisation {}
