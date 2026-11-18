import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Role, User } from '../auth/session.store';
import { Page } from './page';

// api-contract C8.2 (USER-1, USER-3). Users are never cached (UX-3). Shell: green fills it in.

/** `POST /api/users` and `PUT /api/users/{id}` body. */
export interface UserInput {
  name: string;
  email: string;
  role: Role;
  isDriver: boolean;
}

@Injectable({ providedIn: 'root' })
export class UsersService {
  /** `GET /api/users`, fresh every call. */
  list(): Observable<Page<User>> {
    throw new Error('Not implemented: UsersService.list');
  }

  /** `POST /api/users` with `key` on the request's IDEMPOTENCY_KEY context (API-5). */
  create(body: UserInput, key: string): Observable<User> {
    throw new Error(`Not implemented: UsersService.create(${body.email}, ${key})`);
  }

  /** `PUT /api/users/{id}`. */
  update(id: string, body: UserInput): Observable<User> {
    throw new Error(`Not implemented: UsersService.update(${id}, ${body.email})`);
  }

  /** `POST /api/users/{id}/deactivation` `{ reason }`. */
  deactivate(id: string, reason: string): Observable<User> {
    throw new Error(`Not implemented: UsersService.deactivate(${id}, ${reason})`);
  }
}
