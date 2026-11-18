import { ChangeDetectionStrategy, Component } from '@angular/core';

/** The sign-in screen (docs/design/screens/sign-in): demo picker and email form (USER-2, USER-3, UX-2).
 * Shell: renders nothing; green builds it. */
@Component({
  selector: 'app-sign-in',
  templateUrl: './sign-in.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SignIn {}
