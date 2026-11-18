import { Pipe, PipeTransform } from '@angular/core';
import { Instant, formatTime } from './london-time';

/** `{{ booking.start | londonTime }}` → `14:00` (UX-1). */
@Pipe({ name: 'londonTime' })
export class LondonTimePipe implements PipeTransform {
  transform(instant: Instant): string {
    return formatTime(instant);
  }
}
