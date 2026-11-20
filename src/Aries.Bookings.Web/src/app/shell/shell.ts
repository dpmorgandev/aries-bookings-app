import { ChangeDetectionStrategy, Component } from '@angular/core';

// design-system C7 and C10, web-architecture C3, C5 and C6: the app-shell every signed-in screen renders inside (the
// skip link, the header with the product link and the Primary nav for the session's role, the user's name and role,
// Sign out, and the one main landmark). F11 red: a shell that renders nothing; green builds it.
@Component({
  selector: 'app-shell',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: '',
})
export class Shell {}
