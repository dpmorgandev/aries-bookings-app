import type { ApiProblem } from '../../core/problem/problem';

// web-architecture C7 and assistant C8.3, C9: a message the server refused is told in the composer, never hidden. The
// words of a 503 and of a daily cap are the API's `detail`; the rate limit's are C7's "Too many tries, wait N s".

/** What to do next after a refused message: send it again, or start a fresh conversation. */
export type NoticeAction = 'resend' | 'new-conversation' | null;

export interface MessageNotice {
  title: string;
  text: string;
  traceId: string | undefined;
  action: NoticeAction;
}

const TURN_LIMIT = '/problems/assistant-turn-limit';
const DAILY_CAP = '/problems/assistant-daily-cap';
const RATE_LIMITED = '/problems/rate-limited';
const NO_ANSWER = 'The server didn’t answer. Try again; if it fails again, quote the trace ID.';

const waitWords = (seconds: number | undefined) => (seconds === undefined ? 'Too many tries, wait a moment' : `Too many tries, wait ${seconds} s`);

export function noticeOf(problem: ApiProblem): MessageNotice {
  const { traceId, detail } = problem;
  switch (problem.type) {
    case TURN_LIMIT:
      return { title: 'Conversation limit reached', text: detail ?? 'Start a new conversation to carry on.', traceId, action: 'new-conversation' };
    case DAILY_CAP:
      return { title: 'Assistant limit reached', text: detail ?? 'The assistant has reached its limit for today.', traceId, action: null };
    case RATE_LIMITED:
      return { title: 'Too many messages', text: waitWords(problem.retryAfterSeconds), traceId, action: 'resend' };
    default:
      return { title: problem.title, text: detail ?? NO_ANSWER, traceId, action: 'resend' };
  }
}
