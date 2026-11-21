import type { ProposalRefusal } from '../../kit';
import type { ApiProblem } from '../../core/problem/problem';
import { isBookingClash } from '../../core/problem/problem-issues';

// web-architecture C7, assistant C5.4: a confirmation the server refuses for a rule is the same problem as
// `POST /api/bookings`. The card draws it as "Refused" with the reason and each rule ID (the signed assistant
// violation, clash and no-longer-open states); the words of the rule itself stay the API's.

const NOTHING_BOOKED = 'Nothing was booked.';
const ASK_AGAIN = 'Ask again for a fresh one.';
const PICK_FREE_TIME = 'Pick a free time in the table above.';
const AGENT_3_RULE = 'AGENT-3';

const endWithStop = (sentence: string) => (/[.!?]$/.test(sentence) ? sentence : `${sentence}.`);

/** The rule IDs of a 422, each once, in the order the API sent them. */
const ruleIdsOf = (problem: ApiProblem) => [...new Set(problem.violations.map((violation) => violation.ruleId))];

function rulesFailed(problem: ApiProblem): string {
  const count = problem.violations.length;
  const named = count === 1 ? `${endWithStop(problem.title)} ` : '';
  return `${named}${count === 1 ? '1 rule' : `${count} rules`} failed. ${NOTHING_BOOKED}`;
}

/** The refused card's reason and rule IDs for a problem that names a rule, or null when it does not (a 5xx, a 429:
 * those are shown as a notice and the card stays open for a retry). */
export function refusalOf(problem: ApiProblem): ProposalRefusal | null {
  if (isBookingClash(problem)) {
    return { reason: problem.alternatives.length > 0 ? `${NOTHING_BOOKED} ${PICK_FREE_TIME}` : NOTHING_BOOKED, ruleIds: ['BOOK-1'] };
  }
  if (problem.status === 422 && problem.violations.length > 0) return { reason: rulesFailed(problem), ruleIds: ruleIdsOf(problem) };
  if (!problem.ruleId) return null;
  const said = endWithStop(problem.detail ?? problem.title);
  return { reason: `${said} ${problem.ruleId === AGENT_3_RULE ? ASK_AGAIN : NOTHING_BOOKED}`, ruleIds: [problem.ruleId] };
}

/** What the chat log says beside a refused card: the API's own words for every rule that stopped it. */
export function refusedWords(problem: ApiProblem): string {
  if (problem.violations.length > 0) return problem.violations.map((violation) => violation.detail).join(' ');
  return problem.detail ?? problem.title;
}
