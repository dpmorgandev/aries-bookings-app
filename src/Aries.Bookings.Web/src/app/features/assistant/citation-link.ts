import type { Citation, UiAction } from '../../core/api/assistant.service';

/** One entry of the panel's "Sources" list: its `[ref]`, the server's label and the screen it opens (assistant C7.2). */
export interface CitationLink {
  ref: string;
  label: string;
  route: string;
  query: Record<string, string | number | boolean | readonly string[]>;
}

type Query = Record<string, string | number | boolean | readonly string[]>;

const withoutNulls = (query: Record<string, string | number | boolean | readonly string[] | null>): Query =>
  Object.fromEntries(Object.entries(query).filter(([, value]) => value !== null)) as Query;

/** An activity entry opens the activity page at its id; a utilisation row opens the utilisation page for the period the
 * turn followed (the server's `navigate /utilisation`), so the figure can be checked where it comes from. */
export function citationLink(citation: Citation, actions: readonly UiAction[]): CitationLink {
  const { ref, label } = citation;
  if (citation.kind === 'ActivityEntry') return { ref, label, route: '/activity', query: { entryId: citation.id } };
  const period = actions.find((action) => action.type === 'navigate' && action.route === '/utilisation');
  return { ref, label, route: '/admin/utilisation', query: period?.type === 'navigate' ? withoutNulls(period.query) : {} };
}
