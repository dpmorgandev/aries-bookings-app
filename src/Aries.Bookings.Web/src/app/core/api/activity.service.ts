import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { Page } from './page';

// api-contract C8.8 (AUDIT-2, API-4). Members get their own entries only (the API decides). Activity is never cached
// (UX-3).

export type Channel = 'Ui' | 'Api' | 'Assistant' | 'System';

/** data-model C8's entity types. */
export type EntityType = 'User' | 'Resource' | 'Constraint' | 'Booking' | 'Block' | 'CateringOrder' | 'CateringItem';

/** `{field, before, after}` of one change. */
export interface ActivityChange {
  field: string;
  before: string | null;
  after: string | null;
}

/** api-contract C8.8 `ActivityEntry`; `id` is the audit row's bigint (the red Api.Tests read it as a number). */
export interface ActivityEntry {
  id: number;
  at: string;
  actor: { id: string; name: string } | null;
  onBehalfOf: { id: string; name: string } | null;
  action: string;
  entityType: EntityType;
  entityId: string;
  entityLabel: string | null;
  changes: ActivityChange[];
  reason: string | null;
  channel: Channel;
  assistantPrompt: string | null;
}

/** `GET /api/activity-entries` query; `from` and `to` are London office dates `YYYY-MM-DD`, both inclusive (C1.4). */
export interface ActivityQuery {
  userId?: string;
  entityType?: EntityType;
  entityId?: string;
  action?: string;
  channel?: Channel;
  from?: string;
  to?: string;
  page?: number;
  pageSize?: number;
}

@Injectable({ providedIn: 'root' })
export class ActivityService {
  private readonly http = inject(HttpClient);

  /** `GET /api/activity-entries?…`, newest first, fresh every call. */
  list(query: ActivityQuery): Observable<Page<ActivityEntry>> {
    let params = new HttpParams();
    for (const [name, value] of Object.entries(query)) {
      if (value !== undefined) params = params.set(name, String(value));
    }
    return this.http.get<Page<ActivityEntry>>('/api/activity-entries', { params });
  }
}
