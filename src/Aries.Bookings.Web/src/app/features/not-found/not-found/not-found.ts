import { ChangeDetectionStrategy, Component } from '@angular/core';

/** The not-found screen (docs/design/screens/not-found): an unknown page (empty) and the wrong role (forbidden), each
 * naming the path (USER-2). Shell: renders nothing; green builds it. */
@Component({
  selector: 'app-not-found',
  templateUrl: './not-found.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class NotFound {}
