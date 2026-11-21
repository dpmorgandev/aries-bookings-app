/** A 0–1 ratio from the API as a whole percentage (`0.558` → `56%`); a null (nothing to divide by) is `—`. The API
 * computes the ratio; this only writes it (web-architecture C4.3). */
export function percent(ratio: number | null): string {
  return ratio === null ? '—' : `${Math.round(ratio * 100)}%`;
}
