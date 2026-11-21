import { HttpClient, HttpContext } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { Role, User } from '../auth/session.store';
import { IDEMPOTENCY_KEY } from '../write/idempotency.interceptor';
import { Page } from './page';

// api-contract C8.2 (USER-1, USER-3). Users are never cached (UX-3).

/** `POST /api/users` and `PUT /api/users/{id}` body. */
export interface UserInput {
  name: string;
  email: string;
  role: Role;
  isDriver: boolean;
}

/** api-contract C4 (API-4): the largest page, so one read shows every user the office has. */
const LARGEST_PAGE = 100;

@Injectable({ providedIn: 'root' })
export class UsersService {
  private readonly http = inject(HttpClient);

  /** `GET /api/users`, fresh every call. */
  list(): Observable<Page<User>> {
    return this.http.get<Page<User>>('/api/users', { params: { pageSize: LARGEST_PAGE } });
  }

  /** `GET /api/users?active=true`: the active users alone, filtered by the API (BOOK-10's Book for). */
  listActive(): Observable<Page<User>> {
    return this.http.get<Page<User>>('/api/users', { params: { pageSize: LARGEST_PAGE, active: true } });
  }

  /** `POST /api/users` with `key` on the request's IDEMPOTENCY_KEY context (API-5). */
  create(body: UserInput, key: string): Observable<User> {
    return this.http.post<User>('/api/users', body, { context: new HttpContext().set(IDEMPOTENCY_KEY, key) });
  }

  /** `PUT /api/users/{id}`. */
  update(id: string, body: UserInput): Observable<User> {
    return this.http.put<User>(`/api/users/${id}`, body);
  }

  /** `POST /api/users/{id}/deactivation` `{ reason }`. */
  deactivate(id: string, reason: string): Observable<User> {
    return this.http.post<User>(`/api/users/${id}/deactivation`, { reason });
  }
}
