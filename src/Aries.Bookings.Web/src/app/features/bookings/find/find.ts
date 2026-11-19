import { ChangeDetectionStrategy, Component } from '@angular/core';

/** The find screen (docs/design/screens/find): search by type, slot, people and features; the results are only the
 * resources free and allowed for that slot, as the API sends them (RES-3). Red shell (F4): renders nothing. */
@Component({
  selector: 'app-find',
  templateUrl: './find.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Find {}
