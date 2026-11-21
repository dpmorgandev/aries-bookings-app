import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import type { ResourceType } from './resources.service';

// api-contract C8.7 (UTIL-1, UTIL-3, UTIL-4), Admin only. Utilisation is never cached (UX-3). Red shell (F6): every
// method throws until the web-builder writes it.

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

@Injectable({ providedIn: 'root' })
export class UtilisationService {
  /** `GET /api/utilisation?from=&to=&type=&resourceId=`, fresh every call. */
  list(query: UtilisationQuery): Observable<UtilisationRow[]> {
    void query;
    throw new Error('UtilisationService.list is not built yet (F6 red)');
  }

  /** `GET /api/utilisation/insights?from=&to=&type=`, fresh every call. */
  insights(query: UtilisationQuery): Observable<UtilisationInsights> {
    void query;
    throw new Error('UtilisationService.insights is not built yet (F6 red)');
  }
}
