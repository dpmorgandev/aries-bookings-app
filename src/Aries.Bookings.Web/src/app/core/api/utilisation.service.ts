import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import type { ResourceType } from './resources.service';

// api-contract C8.7 (UTIL-1, UTIL-3, UTIL-4), Admin only. Utilisation is never cached (UX-3).

/** One row of `GET /api/utilisation`: ratios are 0–1 to 3 dp; `seatUtilisation` is null with no bookings, and
 * `utilisation` is null when the resource had no open hours. */
export interface UtilisationRow {
  resourceId: string;
  resourceName: string;
  type: ResourceType;
  availableHours: number;
  bookedHours: number;
  utilisation: number | null;
  seatUtilisation: number | null;
  bookingCount: number;
}

/** UTIL-3's peak hour: `dayOfWeek` ISO (1 = Mon … 7 = Sun, as the red Api.Tests read it), `hour` the London hour. */
export interface PeakHour {
  dayOfWeek: number;
  hour: number;
  bookedHours: number;
}

/** `GET /api/utilisation/insights`: up to 5 utilisation rows per list. */
export interface UtilisationInsights {
  mostUsed: UtilisationRow[];
  leastUsed: UtilisationRow[];
  peakHours: PeakHour[];
  halfEmpty: UtilisationRow[];
}

/** The query of both routes; `from` and `to` are London office dates `YYYY-MM-DD`, both inclusive (C1.4). */
export interface UtilisationQuery {
  from: string;
  to: string;
  type?: ResourceType;
  resourceId?: string;
}

function paramsOf(query: UtilisationQuery): HttpParams {
  let params = new HttpParams();
  for (const [name, value] of Object.entries(query)) {
    if (value !== undefined) params = params.set(name, value);
  }
  return params;
}

@Injectable({ providedIn: 'root' })
export class UtilisationService {
  private readonly http = inject(HttpClient);

  /** `GET /api/utilisation?from=&to=&type=&resourceId=`, fresh every call. */
  list(query: UtilisationQuery): Observable<UtilisationRow[]> {
    return this.http.get<UtilisationRow[]>('/api/utilisation', { params: paramsOf(query) });
  }

  /** `GET /api/utilisation/insights?from=&to=&type=`, fresh every call. */
  insights(query: UtilisationQuery): Observable<UtilisationInsights> {
    return this.http.get<UtilisationInsights>('/api/utilisation/insights', { params: paramsOf(query) });
  }
}
