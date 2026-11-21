import { NgTemplateOutlet } from '@angular/common';
import { ChangeDetectionStrategy, Component, effect, inject, input, signal, untracked } from '@angular/core';
import { RouterLink } from '@angular/router';
import type { Resource } from '../../../../core/api/resources.service';
import { UtilisationRow, UtilisationService } from '../../../../core/api/utilisation.service';
import { percent } from '../../../../core/format/percent';
import { ApiProblem } from '../../../../core/problem/problem';
import { LondonDatePipe } from '../../../../core/time/london-date.pipe';
import { lastFourWeeks } from '../../../../core/time/last-four-weeks';

/** The utilisation-summary and history-link regions of admin-resource (docs/design/screens/admin-resource; UTIL-1,
 * AUDIT-2): this resource's use over the last 4 full weeks as the API sends it, and the link to its own activity. */
@Component({
  selector: 'app-resource-use',
  imports: [NgTemplateOutlet, RouterLink, LondonDatePipe],
  templateUrl: './resource-use.html',
  host: { class: 's-stack-loose' },
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ResourceUse {
  private readonly utilisation = inject(UtilisationService);
  private loadNumber = 0;

  readonly resourceId = input.required<string>();
  readonly resource = input<Resource | null>(null);

  protected readonly percent = percent;
  protected readonly period = lastFourWeeks(new Date());
  protected readonly skeletonLines = [1, 2, 3, 4];
  protected readonly row = signal<UtilisationRow | null>(null);
  protected readonly isLoading = signal(true);
  protected readonly problem = signal<ApiProblem | null>(null);

  constructor() {
    effect(() => {
      const id = this.resourceId();
      untracked(() => this.load(id));
    });
  }

  protected reload(): void {
    this.load(this.resourceId());
  }

  private load(resourceId: string): void {
    const thisLoad = ++this.loadNumber;
    this.isLoading.set(true);
    this.problem.set(null);
    this.row.set(null);
    this.utilisation.list({ ...this.period, resourceId }).subscribe({
      next: (rows) => {
        if (thisLoad !== this.loadNumber) return;
        this.row.set(rows.find((found) => found.resourceId === resourceId) ?? null);
        this.isLoading.set(false);
      },
      error: (problem: ApiProblem) => {
        if (thisLoad !== this.loadNumber) return;
        this.problem.set(problem);
        this.isLoading.set(false);
      },
    });
  }
}
