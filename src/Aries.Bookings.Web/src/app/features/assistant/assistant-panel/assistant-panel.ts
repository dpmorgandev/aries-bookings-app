import { ChangeDetectionStrategy, Component } from '@angular/core';

/** The assistant panel (docs/design/screens/assistant; web-architecture C8; AGENT-1, 3, 4, 6, AUDIT-3), hosted by the
 * shell as a right-side drawer. F7 red: a shell that renders nothing. */
@Component({
  selector: 'app-assistant-panel',
  templateUrl: './assistant-panel.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AssistantPanel {}
