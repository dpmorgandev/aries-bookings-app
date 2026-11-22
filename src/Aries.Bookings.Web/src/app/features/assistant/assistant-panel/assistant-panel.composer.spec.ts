import { HttpTestingController, TestRequest, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { sessionOf, users } from '../../../../testing/f5-constraints';
import {
  ASK_FOR_A_ROOM, CONVERSATIONS_PATH, DESIGN_NOW, STATUS_ON, STATUS_PATH, conversation, conversationIds, messagesPath, misunderstoodTurn,
} from '../../../../testing/f7-assistant';
import { isGet, isPost } from '../../../../testing/requests';
import { asAnEnUsBrowserInNewYork, screenOf } from '../../../../testing/screen-harness';
import { App } from '../../../app';
import { appConfig } from '../../../app.config';
import { SessionStore } from '../../../core/auth/session.store';

// bug3 item 1 (AGENT-1, A11Y-1): the assistant composer's keys. Enter sends the message when it is not empty and no
// turn is in flight, and adds no newline; Shift+Enter adds a newline and sends nothing; a key pressed while an input
// method is composing (IME: `isComposing`, or Safari's Enter after `compositionend` with keyCode 229) never sends.
// The app is rendered whole, as in assistant-panel.spec.ts, because the panel lives in the shell: Sam Okafor on /find,
// the header's Assistant button pressed, the status answered with a key. Every test that proves nothing is sent ends
// with a plain Enter that must send exactly one message, so it can only pass once Enter sends at all.
const created = { status: 201, statusText: 'Created' };

describe('AssistantPanel · the composer’s keys (bug3)', () => {
  asAnEnUsBrowserInNewYork();

  let fixture: ComponentFixture<App>;
  let backend: HttpTestingController;
  let s: ReturnType<typeof screenOf<App>>;

  beforeEach(async () => {
    vi.useFakeTimers({ toFake: ['Date'] });
    vi.setSystemTime(new Date(DESIGN_NOW));
    sessionStorage.clear();
    TestBed.configureTestingModule({ providers: [...appConfig.providers, provideHttpClientTesting()] });
    backend = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(App);
    s = screenOf(fixture);
    await s.settle();
  });

  afterEach(() => {
    vi.useRealTimers();
    sessionStorage.clear();
  });

  async function answerStatus() {
    for (const r of backend.match(isGet(STATUS_PATH))) r.flush(STATUS_ON);
    await s.settle();
  }

  const bar = () => [...s.host().querySelectorAll('header')].find((h) => h.closest('main') === null) ?? null;
  const panel = () => s.host().querySelector<HTMLElement>('aside');
  const region = (id: string) => panel()?.querySelector<HTMLElement>(`[data-region="${id}"]`) ?? null;
  const messageBox = () => s.control(region('composer'), 'Message') as unknown as HTMLTextAreaElement;

  /** Sam Okafor on /find, the panel opened with the header's Assistant button, a key set. */
  async function openPanel() {
    TestBed.inject(SessionStore).set(sessionOf(users.sam));
    await TestBed.inject(Router).navigateByUrl('/find');
    await s.settle();
    await answerStatus();
    s.button(bar(), /^Assistant$/).click();
    await s.settle();
    await answerStatus();
  }

  const conversationStarts = () => backend.match(isPost(CONVERSATIONS_PATH));
  const messages = () => backend.match(isPost(messagesPath(conversationIds.first)));

  /** A keydown on the message box as a person's keyboard sends it; returns the event, to read `defaultPrevented`. */
  async function press(init: KeyboardEventInit): Promise<KeyboardEvent> {
    const event = new KeyboardEvent('keydown', { bubbles: true, cancelable: true, ...init });
    messageBox().dispatchEvent(event);
    await s.settle();
    return event;
  }

  const enter = () => press({ key: 'Enter', code: 'Enter' });

  /** The one request of a kind, which must be there. */
  function one(requests: TestRequest[], what: string): TestRequest {
    expect(requests.length, what).toBe(1);
    return requests[0];
  }

  /** A plain Enter sends exactly one message, `text`: the conversation starts, then `{text}` is posted to it. */
  async function expectEnterSendsOnce(text: string): Promise<TestRequest> {
    const event = await enter();
    expect(event.defaultPrevented, 'the plain Enter adds no newline (its default is prevented)').toBe(true);
    one(conversationStarts(), 'POST /api/assistant/conversations after a plain Enter').flush(conversation(), created);
    await s.settle();
    const message = one(messages(), `POST ${messagesPath(conversationIds.first)} after a plain Enter`);
    expect(message.request.body).toStrictEqual({ text });
    return message;
  }

  it('AGENT-1 · Enter in the message box sends the message: the conversation starts and exactly {text} is posted to it, with no newline added', async () => {
    await openPanel();
    s.type(messageBox(), ASK_FOR_A_ROOM);
    await s.settle();

    const message = await expectEnterSendsOnce(ASK_FOR_A_ROOM);
    message.flush(misunderstoodTurn);
    await s.settle();
  });

  it('AGENT-1 · Shift+Enter adds a newline and sends nothing; a plain Enter then sends the message once', async () => {
    await openPanel();
    s.type(messageBox(), ASK_FOR_A_ROOM);
    await s.settle();

    const shifted = await press({ key: 'Enter', code: 'Enter', shiftKey: true });
    expect(shifted.defaultPrevented, 'Shift+Enter keeps its newline (its default is not prevented)').toBe(false);
    expect(conversationStarts().length, 'conversations started by Shift+Enter').toBe(0);
    expect(messages().length, 'messages sent by Shift+Enter').toBe(0);

    (await expectEnterSendsOnce(ASK_FOR_A_ROOM)).flush(misunderstoodTurn);
  });

  it('AGENT-1 · an Enter while an input method is composing (isComposing) sends nothing; a plain Enter after the composition sends once', async () => {
    await openPanel();
    s.type(messageBox(), ASK_FOR_A_ROOM);
    await s.settle();
    messageBox().dispatchEvent(new CompositionEvent('compositionstart', { bubbles: true, data: '' }));

    const composing = await press({ key: 'Enter', code: 'Enter', isComposing: true });
    expect(composing.defaultPrevented, 'the composing Enter is left to the input method').toBe(false);
    expect(conversationStarts().length, 'conversations started while composing').toBe(0);
    expect(messages().length, 'messages sent while composing').toBe(0);

    messageBox().dispatchEvent(new CompositionEvent('compositionend', { bubbles: true, data: '' }));
    await s.settle();
    (await expectEnterSendsOnce(ASK_FOR_A_ROOM)).flush(misunderstoodTurn);
  });

  it('AGENT-1 · the Enter that ends a composition (keyCode 229, as Safari sends it) sends nothing; the next plain Enter sends once', async () => {
    await openPanel();
    s.type(messageBox(), ASK_FOR_A_ROOM);
    await s.settle();

    await press({ key: 'Enter', code: 'Enter', keyCode: 229 } as KeyboardEventInit);
    expect(conversationStarts().length, 'conversations started by the composition’s Enter').toBe(0);
    expect(messages().length, 'messages sent by the composition’s Enter').toBe(0);

    (await expectEnterSendsOnce(ASK_FOR_A_ROOM)).flush(misunderstoodTurn);
  });

  it('AGENT-1 · Enter in an empty message box, or one of spaces only, sends nothing; with a message typed, Enter sends it once', async () => {
    await openPanel();

    await enter();
    s.type(messageBox(), '   ');
    await s.settle();
    await enter();
    expect(conversationStarts().length, 'conversations started by an Enter with no message').toBe(0);
    expect(messages().length, 'messages sent by an Enter with no message').toBe(0);

    s.type(messageBox(), ASK_FOR_A_ROOM);
    await s.settle();
    (await expectEnterSendsOnce(ASK_FOR_A_ROOM)).flush(misunderstoodTurn);
  });

  it('AGENT-1 · an Enter while the turn is in flight sends no second message; after the reply, Enter sends the next one', async () => {
    await openPanel();
    s.type(messageBox(), ASK_FOR_A_ROOM);
    await s.settle();
    const pending = await expectEnterSendsOnce(ASK_FOR_A_ROOM);

    s.type(messageBox(), 'Make it 3pm instead');
    await s.settle();
    await enter();
    expect(conversationStarts().length, 'conversations started while the turn is in flight').toBe(0);
    expect(messages().length, 'messages sent while the turn is in flight').toBe(0);

    pending.flush(misunderstoodTurn);
    await s.settle();
    s.type(messageBox(), 'Make it 3pm instead');
    await s.settle();
    await enter();
    const next = one(messages(), 'the next message, after the reply');
    expect(next.request.body).toStrictEqual({ text: 'Make it 3pm instead' });
    expect(conversationStarts().length, 'conversations started for the next message').toBe(0);
    next.flush(misunderstoodTurn);
  });
});
