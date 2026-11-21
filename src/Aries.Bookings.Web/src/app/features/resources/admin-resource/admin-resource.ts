import { NgTemplateOutlet } from '@angular/common';
import {
  ChangeDetectionStrategy, Component, ElementRef, Injector, afterNextRender, effect, inject, input, signal, untracked, viewChild,
} from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import {
  AffectedBooking, BlockInput, BlockResult, FutureBookings, ROOM_FEATURES, Resource, ResourceUpdate, ResourcesService, RoomFeature,
} from '../../../core/api/resources.service';
import type { Booking } from '../../../core/api/bookings.service';
import { FieldEntry, resolveInstant } from '../../../core/forms/field-entry';
import { LondonDatePipe } from '../../../core/time/london-date.pipe';
import { LondonTimePipe } from '../../../core/time/london-time.pipe';
import { formatDateTime, toLondonParts } from '../../../core/time/london-time';
import { ApiProblem } from '../../../core/problem/problem';
import { FieldIssue, fieldIssues, goTo, isBookingClash, shapeIssues } from '../../../core/problem/problem-issues';
import { WriteAction, writeAction } from '../../../core/write/write-action';
import { DateField, TimeField } from '../../../kit';
import { ResourceRules } from './resource-rules/resource-rules';
import { ResourceUse } from './resource-use/resource-use';

// The name and seats lines are the signed words of docs/design/screens/admin-resource/violation.html:51-52 (F3/10).
const SHAPE_MESSAGES = {
  name: 'The name is empty. Enter a name for this resource.',
  location: 'Enter a location',
  seats: 'Seats is empty. Enter a whole number of seats, 1 or more.',
};
const RESOURCE_RULE_FIELDS = { 'RES-1': 'name' };

/** Where the retire region is: not asked, listing the future bookings, asking for a reason, or done. */
type RetireStep = 'none' | 'preview' | 'confirm' | 'done';

/** Where the block region is: the form, the clashing bookings listed for the admin to confirm, or done (RES-5). */
type BlockStep = 'form' | 'preview' | 'done';

const NO_REASON = 'Enter a reason';

/** One resource for an admin (docs/design/screens/admin-resource): edit, rules, retire and block (RES-1, RES-2, RES-5,
 * CON-1..11), its use over the last 4 weeks and the link to its history (UTIL-1, AUDIT-2). */
@Component({
  selector: 'app-admin-resource',
  imports: [ReactiveFormsModule, RouterLink, NgTemplateOutlet, LondonDatePipe, LondonTimePipe, DateField, TimeField, ResourceRules, ResourceUse],
  templateUrl: './admin-resource.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AdminResource {
  private readonly resources = inject(ResourcesService);
  private readonly injector = inject(Injector);
  private readonly summary = viewChild<ElementRef<HTMLElement>>('summary');
  private readonly reasonField = viewChild<ElementRef<HTMLElement>>('reasonField');
  private loadNumber = 0;

  /** The `:id` route parameter (withComponentInputBinding). */
  readonly id = input<string>('');

  protected readonly goTo = goTo;
  protected readonly roomFeatures = ROOM_FEATURES;
  protected readonly formatDateTime = formatDateTime;

  protected readonly resource = signal<Resource | null>(null);
  protected readonly isLoading = signal(true);
  protected readonly loadProblem = signal<ApiProblem | null>(null);

  // Details.
  protected readonly form = new FormGroup({
    name: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    location: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    description: new FormControl('', { nonNullable: true }),
    seats: new FormControl<number | null>(null, [Validators.required, Validators.min(1)]),
    features: new FormGroup({
      Screen: new FormControl(false, { nonNullable: true }),
      VideoConference: new FormControl(false, { nonNullable: true }),
      Whiteboard: new FormControl(false, { nonNullable: true }),
    }),
    plate: new FormControl('', { nonNullable: true }),
  });
  protected readonly issues = signal<FieldIssue[]>([]);
  protected readonly problem = signal<ApiProblem | null>(null);
  protected readonly saved = signal(false);
  protected readonly save = writeAction(() => this.resources.update(this.id(), this.body()));

  // Retire.
  protected readonly retireStep = signal<RetireStep>('none');
  protected readonly future = signal<FutureBookings | null>(null);
  protected readonly futureProblem = signal<ApiProblem | null>(null);
  protected readonly retiredAffected = signal<AffectedBooking[]>([]);
  protected readonly reason = new FormControl('', { nonNullable: true, validators: [Validators.required] });
  protected readonly reasonIssue = signal<FieldIssue | null>(null);
  protected readonly retireProblem = signal<ApiProblem | null>(null);
  protected readonly retirement = writeAction(() => this.resources.retire(this.id(), this.reason.value.trim()));

  // Block (RES-5): the same request twice at most, first asking nothing to be cancelled, then confirming it.
  protected readonly today = toLondonParts(new Date()).date;
  protected readonly blockFromDate = new FieldEntry();
  protected readonly blockFromTime = new FieldEntry();
  protected readonly blockToDate = new FieldEntry();
  protected readonly blockToTime = new FieldEntry();
  protected readonly blockReason = signal('');
  protected readonly blockReasonError = signal<string | null>(null);
  protected readonly blockStep = signal<BlockStep>('form');
  protected readonly blockClashes = signal<Booking[]>([]);
  protected readonly blockClashDetail = signal('');
  protected readonly blockProblem = signal<ApiProblem | null>(null);
  protected readonly blockDone = signal<BlockResult | null>(null);
  protected readonly blocking = signal(false);
  private readonly blockActions = new Map<string, WriteAction<BlockResult>>();

  constructor() {
    effect(() => {
      const id = this.id();
      untracked(() => this.load(id));
    });
  }

  protected reload(): void {
    this.load(this.id());
  }

  protected issueOf(field: string): FieldIssue | undefined {
    return this.issues().find((issue) => issue.field === field);
  }

  protected submitSave(): void {
    if (this.save.busy()) return;
    this.problem.set(null);
    this.saved.set(false);
    const shape = shapeIssues({ ...this.form.controls }, SHAPE_MESSAGES);
    this.issues.set(shape);
    if (shape.length > 0) {
      this.focusSummary();
      return;
    }
    this.save.run().subscribe({
      next: (updated) => {
        this.show(updated);
        this.saved.set(true);
      },
      error: (problem: ApiProblem) => this.showSaveProblem(problem),
    });
  }

  /** Retire → the future bookings are listed first (RES-2). */
  protected startRetiring(): void {
    this.retireStep.set('preview');
    this.retireProblem.set(null);
    this.loadFuture();
  }

  protected loadFuture(): void {
    this.future.set(null);
    this.futureProblem.set(null);
    this.resources.futureBookings(this.id()).subscribe({
      next: (future) => this.future.set(future),
      error: (problem: ApiProblem) => this.futureProblem.set(problem),
    });
  }

  protected askForReason(): void {
    this.retireStep.set('confirm');
    this.reason.reset();
    this.reasonIssue.set(null);
    afterNextRender(() => this.reasonField()?.nativeElement.focus(), { injector: this.injector });
  }

  protected keepResource(): void {
    this.retireStep.set('none');
  }

  protected confirmRetirement(): void {
    if (this.retirement.busy()) return;
    this.retireProblem.set(null);
    if (this.reason.invalid) {
      this.reasonIssue.set({ field: 'reason', message: 'Enter a reason' });
      return;
    }
    this.reasonIssue.set(null);
    this.retirement.run().subscribe({
      next: (retired) => {
        this.resource.set(retired.resource);
        this.retiredAffected.set(retired.affectedBookings);
        this.retireStep.set('done');
      },
      error: (problem: ApiProblem) => this.retireProblem.set(problem),
    });
  }

  protected typeBlockReason(event: Event): void {
    this.blockReason.set((event.target as HTMLTextAreaElement).value);
  }

  /** Block: the first press lists the bookings it clashes with and cancels nothing (RES-5). */
  protected submitBlock(event: Event): void {
    event.preventDefault();
    if (this.blockStep() === 'preview') return;
    const body = this.blockBody(false);
    if (body === null) return;
    this.blockDone.set(null);
    this.blockStep.set('form');
    this.sendBlock(body);
  }

  /** The admin has seen the clashing bookings: the same block again, cancelling them with its reason. */
  protected confirmBlock(): void {
    const body = this.blockBody(true);
    if (body !== null) this.sendBlock(body);
  }

  protected changeBlock(): void {
    this.blockStep.set('form');
    this.blockProblem.set(null);
  }

  /** The POST body (api-contract C8.3) from the form, or null (the reasons are then shown beside the fields). */
  private blockBody(cancelClashes: boolean): BlockInput | null {
    const start = resolveInstant(this.blockFromDate, this.blockFromTime);
    const end = resolveInstant(this.blockToDate, this.blockToTime);
    const reason = this.blockReason().trim();
    this.blockReasonError.set(reason === '' ? NO_REASON : null);
    if (start === null || end === null || reason === '') return null;
    return { start, end, reason, cancelClashes };
  }

  /** One write action, and so one Idempotency-Key, for each distinct body (API-5). Nothing shows as blocked until the
   * server's 201 (UX-2). */
  private sendBlock(body: BlockInput): void {
    const signature = JSON.stringify(body);
    let action = this.blockActions.get(signature);
    if (!action) {
      action = writeAction((key) => this.resources.block(this.id(), body, key));
      this.blockActions.set(signature, action);
    }
    if (this.blocking()) return;
    this.blocking.set(true);
    this.blockProblem.set(null);
    action.run().subscribe({
      next: (result) => {
        this.blocking.set(false);
        this.blockDone.set(result);
        this.blockStep.set('done');
        this.resetBlockForm();
      },
      error: (problem: ApiProblem) => {
        this.blocking.set(false);
        this.blockRefused(problem);
      },
    });
  }

  private blockRefused(problem: ApiProblem): void {
    if (isBookingClash(problem) && problem.clashingBookings.length > 0) {
      this.blockClashes.set(problem.clashingBookings);
      this.blockClashDetail.set(problem.detail ?? '');
      this.blockStep.set('preview');
      return;
    }
    this.blockProblem.set(problem);
  }

  private resetBlockForm(): void {
    for (const entry of [this.blockFromDate, this.blockFromTime, this.blockToDate, this.blockToTime]) {
      entry.value.set(null);
      entry.error.set(null);
    }
    this.blockReason.set('');
  }

  private load(id: string): void {
    const thisLoad = ++this.loadNumber;
    this.isLoading.set(true);
    this.loadProblem.set(null);
    this.resources.get(id).subscribe({
      next: (resource) => {
        if (thisLoad !== this.loadNumber) return;
        this.show(resource);
        this.isLoading.set(false);
      },
      error: (problem: ApiProblem) => {
        if (thisLoad !== this.loadNumber) return;
        this.loadProblem.set(problem);
        this.isLoading.set(false);
      },
    });
  }

  /** What the server says the resource is: the header and the form both follow it. */
  private show(resource: Resource): void {
    const features = resource.features ?? [];
    this.resource.set(resource);
    this.form.reset({
      name: resource.name,
      location: resource.location,
      description: resource.description,
      seats: resource.seats,
      features: { Screen: features.includes('Screen'), VideoConference: features.includes('VideoConference'), Whiteboard: features.includes('Whiteboard') },
      plate: resource.plate ?? '',
    });
  }

  /** The PUT body (api-contract C8.3): no `type`, which is set on create; the loaded type picks features or a plate. */
  private body(): ResourceUpdate {
    const { name, location, description, seats, features, plate } = this.form.getRawValue();
    const chosen: RoomFeature[] = ROOM_FEATURES.map((feature) => feature.value).filter((feature) => features[feature]);
    const type = this.resource()?.type;
    return {
      name: name.trim(),
      location: location.trim(),
      description: description.trim(),
      seats,
      features: type === 'Room' ? chosen : [],
      plate: type === 'Car' && plate.trim() !== '' ? plate.trim() : null,
    };
  }

  private showSaveProblem(problem: ApiProblem): void {
    const issues = fieldIssues(problem, RESOURCE_RULE_FIELDS);
    this.issues.set(issues);
    if (issues.length > 0) {
      this.focusSummary();
      return;
    }
    this.problem.set(problem);
  }

  private focusSummary(): void {
    afterNextRender(() => this.summary()?.nativeElement.focus(), { injector: this.injector });
  }
}
