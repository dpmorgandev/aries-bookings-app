// Inside mcr.microsoft.com/playwright:v1.65.1-noble only (e2e C1, Secure context, F3/2): the app runs on the host and
// the container reaches it at E2E_APP_ORIGIN (http://host.docker.internal:<port>), a plain-HTTP origin the browser
// does not treat as a secure context, so crypto.randomUUID() (web-architecture C5a) is missing there. Playwright's
// headless Chromium ignores --unsafely-treat-insecure-origin-as-secure (checked in this image), so instead this
// forwards BASE_URL's loopback port (http://127.0.0.1:<port>, a secure context, as in CI) to the app, then runs
// `npx playwright test <args>` and exits with its status.
import { spawn } from 'node:child_process';
import net from 'node:net';

const listen = new URL(process.env.BASE_URL ?? '');
const target = new URL(process.env.E2E_APP_ORIGIN ?? '');
if (listen.hostname !== '127.0.0.1' || !listen.port || !target.hostname || !target.port) {
  console.error(`loopback: needs BASE_URL=http://127.0.0.1:<port> and E2E_APP_ORIGIN=http://<host>:<port> (got ${listen.href} and ${target.href})`);
  process.exit(1);
}

const server = net.createServer((client) => {
  const upstream = net.connect(Number(target.port), target.hostname);
  client.pipe(upstream);
  upstream.pipe(client);
  const drop = () => { client.destroy(); upstream.destroy(); };
  client.on('error', drop);
  upstream.on('error', drop);
  client.on('close', drop);
  upstream.on('close', drop);
});

server.on('error', (err) => {
  console.error(`loopback: could not listen on ${listen.origin}: ${err.message}`);
  process.exit(1);
});

server.listen(Number(listen.port), '127.0.0.1', () => {
  const tests = spawn('npx', ['playwright', 'test', ...process.argv.slice(2)], { stdio: 'inherit' });
  tests.on('exit', (code, signal) => process.exit(code ?? (signal ? 1 : 0)));
  for (const sig of ['SIGINT', 'SIGTERM']) process.on(sig, () => tests.kill(sig));
});
