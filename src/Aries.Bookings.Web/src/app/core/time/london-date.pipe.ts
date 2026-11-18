import { Pipe, PipeTransform } from '@angular/core';
import { Instant, formatDate } from './london-time';

/** `{{ booking.start | londonDate }}` → `24/11/2026` (UX-1). */
@Pipe({ name: 'londonDate' })
export class LondonDatePipe implements PipeTransform {
  transform(instant: Instant): string {
    return formatDate(instant);
  }
}
