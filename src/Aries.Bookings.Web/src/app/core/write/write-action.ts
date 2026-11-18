import { Signal } from '@angular/core';
import { Observable } from 'rxjs';

// web-architecture C5a (UX-2, API-5): every write a screen makes goes through here. Shell: green fills it in.

export interface WriteAction<T> {
  /** True from `run()` until the call succeeds or fails. */
  readonly busy: Signal<boolean>;
  /** Sends the call once with this action's key. While `busy` it sends nothing. The call is made even if nobody
   * subscribes (a template's `(click)="save.run()"`); subscribe for the result or the problem. */
  run(): Observable<T>;
}

/** One key per user action, kept after status 0, 502, 503 or 504 so a retry resends the same action; dropped after
 * any other response. No automatic retries. */
export function writeAction<T>(call: (key: string) => Observable<T>): WriteAction<T> {
  throw new Error(`Not implemented: writeAction(${call.name})`);
}
