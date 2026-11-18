import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Page } from './page';

// api-contract C8.3, C9 (RES-1, RES-2). The list is reference data, cached for the session (UX-3).
// Shell: green fills it in.

export type ResourceType = 'Room' | 'Car' | 'Catering';
export type RoomFeature = 'Screen' | 'VideoConference' | 'Whiteboard';

/** api-contract C9 `Resource`: `features` rooms only, `plate` cars only, else null. */
export interface Resource {
  id: string;
  name: string;
  type: ResourceType;
  location: string;
  description: string;
  seats: number | null;
  features: RoomFeature[] | null;
  plate: string | null;
  retired: boolean;
}

/** `POST /api/resources` and `PUT /api/resources/{id}` body. */
export interface ResourceInput {
  name: string;
  type: ResourceType;
  location: string;
  description: string;
  seats: number | null;
  features: RoomFeature[];
  plate: string | null;
}

/** `POST /api/resources/{id}/retirement` → 200. */
export interface ResourceRetirement {
  resource: Resource;
  affectedBookings: unknown[];
}

@Injectable({ providedIn: 'root' })
export class ResourcesService {
  /** `GET /api/resources` (retired included for admins) through the session cache, key `resources`. */
  list(): Observable<Page<Resource>> {
    throw new Error('Not implemented: ResourcesService.list');
  }

  /** `GET /api/resources/{id}`. */
  get(id: string): Observable<Resource> {
    throw new Error(`Not implemented: ResourcesService.get(${id})`);
  }

  /** `POST /api/resources` with `key` on the request's IDEMPOTENCY_KEY context (API-5). */
  create(body: ResourceInput, key: string): Observable<Resource> {
    throw new Error(`Not implemented: ResourcesService.create(${body.name}, ${key})`);
  }

  /** `PUT /api/resources/{id}`. */
  update(id: string, body: ResourceInput): Observable<Resource> {
    throw new Error(`Not implemented: ResourcesService.update(${id}, ${body.name})`);
  }

  /** `POST /api/resources/{id}/retirement` `{ reason }`. */
  retire(id: string, reason: string): Observable<ResourceRetirement> {
    throw new Error(`Not implemented: ResourcesService.retire(${id}, ${reason})`);
  }
}
