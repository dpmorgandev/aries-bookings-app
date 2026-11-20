/** The id of the `index`th message under the field `base` (`bk-end-error`, `bk-end-error-2`, and so on). */
export function errorId(base: string, index: number): string {
  return index === 0 ? `${base}-error` : `${base}-error-${index + 1}`;
}

/** The `aria-describedby` of a field: its hint, if any, then each of its messages. */
export function describedBy(base: string, messages: readonly unknown[], hint?: string): string | null {
  const ids = [...(hint ? [hint] : []), ...messages.map((_, index) => errorId(base, index))];
  return ids.length > 0 ? ids.join(' ') : null;
}
