// F11/2: the probe's sockets, on a thread of their own (scripts/probe.mjs starts it). It runs the loopback HTTP server
// and makes each ask the main thread sends, on a new connection. A socket call the host holds then holds this thread,
// not the one that keeps the probe's clock, so probe.log keeps a line every 500 ms through a stall.
import http from 'node:http';
import { parentPort } from 'node:worker_threads';

const asks = new Map();

const server = http.createServer((request, response) => {
  request.resume();
  response.writeHead(200, { 'Content-Type': 'text/plain', Connection: 'close' });
  response.end('ok');
});

server.once('error', (err) => parentPort.postMessage({ type: 'error', message: err.message }));
server.listen(0, '127.0.0.1', () => {
  parentPort.postMessage({ type: 'ready', url: `http://127.0.0.1:${server.address().port}/probe` });
});

function answer(id, status) {
  const request = asks.get(id);
  if (!asks.delete(id)) return;
  request?.destroy();
  parentPort.postMessage({ type: 'answer', id, status });
}

parentPort.on('message', (message) => {
  if (message.type === 'ask') {
    try {
      const request = http.get(message.url, { agent: false, headers: { Connection: 'close' } }, (response) => {
        response.resume();
        response.on('end', () => answer(message.id, response.statusCode ?? null));
        response.on('error', () => answer(message.id, null));
      });
      asks.set(message.id, request);
      request.setTimeout(message.timeoutMs, () => answer(message.id, null));
      request.on('error', () => answer(message.id, null));
    } catch {
      parentPort.postMessage({ type: 'answer', id: message.id, status: null });
    }
  } else if (message.type === 'cancel') {
    answer(message.id, null);
  } else if (message.type === 'stop') {
    for (const id of [...asks.keys()]) answer(id, null);
    server.closeAllConnections();
    server.close(() => {
      parentPort.postMessage({ type: 'stopped' });
      parentPort.close();
    });
  }
});
