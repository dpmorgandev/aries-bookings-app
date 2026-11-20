import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';
import { provideRouter, withComponentInputBinding, withRouterConfig } from '@angular/router';
import { routes } from './app.routes';
import { clientInterceptor } from './core/api/client.interceptor';
import { authInterceptor } from './core/auth/auth.interceptor';
import { cacheInterceptor } from './core/cache/cache.interceptor';
import { errorInterceptor } from './core/problem/error.interceptor';
import { idempotencyInterceptor } from './core/write/idempotency.interceptor';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(routes, withComponentInputBinding(), withRouterConfig({ onSameUrlNavigation: 'reload' })),
    provideHttpClient(withInterceptors([clientInterceptor, authInterceptor, idempotencyInterceptor, cacheInterceptor, errorInterceptor])),
  ],
};
