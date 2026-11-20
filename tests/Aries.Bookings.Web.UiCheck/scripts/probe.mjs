// F11/2 (bug2-5.1): the loopback probe of an e2e run. scripts/e2e.mjs starts a small HTTP server of its own on
// 127.0.0.1 and, from the API's first 200 from GET /health until the API has stopped, asks both it and the API's
// /health every 500 ms, each on a new connection (no keep-alive), and writes one line per ask to probe.log in the
// run's folder:
//
//   <UTC time the ask was sent> <target URL> <status, or 'no answer'> <elapsed> ms
//
// A stall the API takes no part in (a host filter holding loopback connections) then shows on the server of its own
// too. A line holds only a time, a loopback URL, a status and a number: never a header, a body, a token or a setting.
//
// The sockets (the server and every ask) live on a worker thread (scripts/probe-worker.mjs); this thread only keeps
// the clock, times each ask out and writes the lines. The first e2e-probe run showed why: twice a socket call held
// the one thread that did both for 10.0 s, and no ask was even sent until it let go, so the log had a 10 s hole where
// it should have had twenty lines saying 'no answer'.
import fs from 'node:fs';
import { Worker } from 'node:worker_threads';

export const PROBE_INTERVAL_MS = 500;
/** How long one ask waits before its line says 'no answer'. */
export const PROBE_TIMEOUT_MS = 10_000;
/** At stop, how long the asks still in flight get to answer before they are given up. */
const STOP_GRACE_MS = 2_000;

const sleep = (ms) => new Promise((resolve) => setTimeout(resolve, ms).unref());

/**
 * Starts the probe's thread with its loopback HTTP server (answers every request 200 at once, on a port of its own).
 * Returns the server's URL, `ask(url)` and `stop()` (closes the server and ends the thread; safe to call twice).
 */
export async function startProbeThread() {
  const worker = new Worker(new URL('./probe-worker.mjs', import.meta.url));
  worker.unref();
  const waiting = new Map();
  let next = 0;
  let stoppedMessage;
  const stoppedSeen = new Promise((resolve) => (stoppedMessage = resolve));
  const url = await new Promise((resolve, reject) => {
    worker.once('error', reject);
    worker.on('message', (message) => {
      if (message.type === 'ready') resolve(message.url);
      else if (message.type === 'error') reject(new Error(`the probe's loopback server did not start: ${message.message}`));
      else if (message.type === 'answer') waiting.get(message.id)?.(message.status);
      else if (message.type === 'stopped') stoppedMessage();
    });
  });
  worker.on('error', (err) => console.error(`e2e: the probe's thread failed (${err.message}); its asks now read 'no answer'`));

  /**
   * One GET of `url` on a new connection. `done` resolves (never rejects) with when it was sent, the status (null for
   * no answer: refused, reset, or nothing within `timeoutMs`) and the ms until it answered or was given up, all on
   * this thread's clock. `cancel()` gives up at once.
   */
  const ask = (target, timeoutMs = PROBE_TIMEOUT_MS) => {
    const id = next++;
    const at = Date.now();
    const started = performance.now();
    let settle;
    const done = new Promise((resolve) => {
      const timer = setTimeout(() => settle(null), timeoutMs);
      timer.unref();
      settle = (status) => {
        if (!waiting.delete(id)) return;
        clearTimeout(timer);
        resolve({ at, status, elapsed: Math.round(performance.now() - started) });
      };
      waiting.set(id, settle);
    });
    try {
      worker.postMessage({ type: 'ask', id, url: target, timeoutMs });
    } catch {
      settle(null);
    }
    return {
      done,
      cancel: () => {
        settle(null);
        try { worker.postMessage({ type: 'cancel', id }); } catch { /* the thread has ended */ }
      },
    };
  };

  let stopped = null;
  const stop = () => (stopped ??= (async () => {
    for (const settle of [...waiting.values()]) settle(null);
    try { worker.postMessage({ type: 'stop' }); } catch { /* the thread has ended */ }
    await Promise.race([stoppedSeen, sleep(2_000)]);
    await worker.terminate();
  })());

  return { url, ask, stop };
}

const line = (target, { at, status, elapsed }) => `${new Date(at).toISOString()} ${target} ${status ?? 'no answer'} ${elapsed} ms`;

/**
 * Starts probing `targets` with `ask` every PROBE_INTERVAL_MS into `file`. `first` (optional) is an ask already made,
 * written as its target's first line: the run's first 200 from /health. `stop()` (call it once the API has stopped)
 * makes one last ask of each target, gives any ask still in flight STOP_GRACE_MS, then gives it up (its line says
 * 'no answer'), and resolves with every target's rows once probe.log is complete and closed.
 */
export function startProbe(file, targets, ask, first = null) {
  const out = fs.createWriteStream(file);
  const rows = new Map(targets.map((t) => [t, []]));
  // Per target, lines are written in the order the asks were sent, whenever each answers.
  const chains = new Map(targets.map((t) => [t, Promise.resolve()]));
  const inFlight = new Set();
  const record = (target, row) => {
    rows.get(target).push(row);
    out.write(`${line(target, row)}\n`);
  };
  if (first) record(first.target, first);

  const tick = () => {
    for (const target of targets) {
      const one = ask(target);
      inFlight.add(one);
      chains.set(target, chains.get(target).then(() => one.done).then((row) => {
        inFlight.delete(one);
        record(target, row);
      }));
    }
  };
  tick();
  const timer = setInterval(tick, PROBE_INTERVAL_MS);
  timer.unref();

  let stopped = null;
  const stop = () => (stopped ??= (async () => {
    clearInterval(timer);
    tick();
    const all = () => Promise.all(chains.values());
    await Promise.race([all(), sleep(STOP_GRACE_MS)]);
    for (const one of inFlight) one.cancel();
    await all();
    await new Promise((resolve) => out.end(resolve));
    return rows;
  })());
  return { stop };
}

/**
 * Each target's longest time between two answers (arrival to arrival) and when it started (the earlier answer's
 * arrival), as one console line each. A target with fewer than two answers says so.
 */
export function longestGaps(rows, file) {
  const said = [];
  for (const [target, own] of rows) {
    const answered = own.filter((r) => r.status !== null).map((r) => r.at + r.elapsed).sort((a, b) => a - b);
    const unanswered = own.length - answered.length;
    if (own.length === 0) {
      said.push(`e2e: probe ${target}: longest gap unknown, the probe made no ask`);
      continue;
    }
    if (answered.length < 2) {
      said.push(`e2e: probe ${target}: longest gap ${own[own.length - 1].at - own[0].at} ms from ${new Date(own[0].at).toISOString()}, ` +
        `${answered.length === 0 ? 'no answer at all' : 'one answer only'} (${own.length} asks; ${file})`);
      continue;
    }
    let gap = -1;
    let from = answered[0];
    for (let i = 1; i < answered.length; i++) {
      if (answered[i] - answered[i - 1] > gap) {
        gap = answered[i] - answered[i - 1];
        from = answered[i - 1];
      }
    }
    said.push(`e2e: probe ${target}: longest gap ${gap} ms between two answers, from ${new Date(from).toISOString()} ` +
      `(${own.length} asks, ${unanswered} with no answer; ${file})`);
  }
  return said;
}
