import { Signal, signal } from '@angular/core';
import { Observable, ReplaySubject } from 'rxjs';

// web-architecture C5a (UX-2, API-5): every write a screen makes goes through here.

export interface WriteAction<T> {
  /** True from `run()` until the call succeeds or fails. */
  readonly busy: Signal<boolean>;
  /** Sends the call once with this action's key. While `busy` it sends nothing. The call is made even if nobody
   * subscribes (a template's `(click)="save.run()"`); subscribe for the result or the problem. */
  run(): Observable<T>;
}

/** A network failure or a gateway error: the write may or may not have happened, so a retry is the same action. */
const KEEP_KEY_STATUSES: readonly number[] = [0, 502, 503, 504];

function statusOf(error: unknown): number | null {
  const status = (error as { status?: unknown } | null)?.status;
  return typeof status === 'number' ? status : null;
}

/** One key per user action, kept after status 0, 502, 503 or 504 so a retry resends the same action; dropped after
 * any other response. No automatic retries. */
export function writeAction<T>(call: (key: string) => Observable<T>): WriteAction<T> {
  const busy = signal(false);
  let key: string | null = null;
  let inFlight: Observable<T> | null = null;

  function finish(keepKey: boolean): void {
    if (!keepKey) key = null;
    inFlight = null;
    busy.set(false);
  }

  return {
    busy: busy.asReadonly(),
    run(): Observable<T> {
      if (inFlight) return inFlight;
      key ??= crypto.randomUUID();
      busy.set(true);
      const result = new ReplaySubject<T>(1);
      const outcome = result.asObservable();
      inFlight = outcome;
      call(key).subscribe({
        next: (value) => {
          finish(false);
          result.next(value);
        },
        error: (error: unknown) => {
          const status = statusOf(error);
          finish(status !== null && KEEP_KEY_STATUSES.includes(status));
          result.error(error);
        },
        complete: () => result.complete(),
      });
      return outcome;
    },
  };
}
