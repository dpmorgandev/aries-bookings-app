import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { toLondonParts } from '../../../core/time/london-time';
import { AlternativeCard, BookingCard, DateField, ProposalCard, TimeField } from '../../../kit';
import { sinkData } from './kit-sink.data';

/** `/kit` (design-system C1, C8; web-architecture C5): every built `ab-*` kit component in each state it can be put
 * in by its inputs, on seed rows, for the parity specs and for a look. Public and unlisted in the nav. The date and
 * time fields here are live: what they send and their own errors show beside them. */
@Component({
  selector: 'app-kit-sink',
  imports: [AlternativeCard, BookingCard, DateField, ProposalCard, TimeField],
  templateUrl: './kit-sink.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class KitSink {
  private readonly router = inject(Router);

  protected readonly data = sinkData;
  protected readonly calendarNote = `Book up to ${sinkData.horizon} days ahead. Days before today are closed.`;

  /** Clash-409's asked-for slot (Tue 24/11/2026 14:00, the slot Kew is offered at), in London. */
  private readonly asked = toLondonParts(sinkData.alternatives['kew'].start);

  protected readonly date = signal<string | null>(this.asked.date);
  protected readonly dateError = signal<string | null>(null);
  protected readonly time = signal<string | null>(this.asked.time);
  protected readonly timeError = signal<string | null>(null);

  protected open(href: string): void {
    void this.router.navigateByUrl(href);
  }
}
