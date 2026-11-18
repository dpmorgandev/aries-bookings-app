import { ChangeDetectionStrategy, Component } from '@angular/core';

/** The admin resources screen (docs/design/screens/admin-resources): resource table and add resource (RES-1, UX-2).
 * Shell: renders nothing; green builds it. */
@Component({
  selector: 'app-admin-resources',
  templateUrl: './admin-resources.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AdminResources {}
