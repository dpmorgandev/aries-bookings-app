import { ChangeDetectionStrategy, Component, input } from '@angular/core';

/** One resource for an admin (docs/design/screens/admin-resource): edit, retire, block (RES-1, RES-2; block's
 * behaviour is RES-5, a later node). Shell: renders nothing; green builds it. */
@Component({
  selector: 'app-admin-resource',
  templateUrl: './admin-resource.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AdminResource {
  /** The `:id` route parameter (withComponentInputBinding). */
  readonly id = input<string>('');
}
