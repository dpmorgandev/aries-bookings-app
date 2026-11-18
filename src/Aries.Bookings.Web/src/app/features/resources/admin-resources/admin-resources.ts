import { LowerCasePipe, NgTemplateOutlet } from '@angular/common';
import {
  ChangeDetectionStrategy, Component, ElementRef, Injector, afterNextRender, inject, signal, viewChild,
} from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ROOM_FEATURES, Resource, ResourceInput, ResourceType, ResourcesService, RoomFeature } from '../../../core/api/resources.service';
import { ApiProblem } from '../../../core/problem/problem';
import { FieldIssue, fieldIssues, goTo, shapeIssues } from '../../../core/problem/problem-issues';
import { writeAction } from '../../../core/write/write-action';

const SHAPE_MESSAGES = {
  name: 'Enter a name',
  type: 'Choose a type',
  seats: 'Enter the number of seats',
  location: 'Enter a location',
};
const RESOURCE_RULE_FIELDS = { 'RES-1': 'name' };

/** The admin resources screen (docs/design/screens/admin-resources): resource table and add resource (RES-1, UX-2).
 * Its catering-items region belongs to RES-4, a later node. */
@Component({
  selector: 'app-admin-resources',
  imports: [ReactiveFormsModule, RouterLink, NgTemplateOutlet, LowerCasePipe],
  templateUrl: './admin-resources.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AdminResources {
  private readonly resources = inject(ResourcesService);
  private readonly injector = inject(Injector);
  private readonly summary = viewChild<ElementRef<HTMLElement>>('summary');
  private loadNumber = 0;

  protected readonly goTo = goTo;
  protected readonly roomFeatures = ROOM_FEATURES;
  protected readonly skeletonRows = [1, 2, 3, 4, 5, 6];

  // The table. `rows` is null until the first read answers; a refresh keeps the old rows on screen.
  protected readonly rows = signal<Resource[] | null>(null);
  protected readonly isLoading = signal(true);
  protected readonly loadProblem = signal<ApiProblem | null>(null);

  // Add resource.
  protected readonly form = new FormGroup({
    name: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    type: new FormControl<'' | 'Room' | 'Car'>('', { nonNullable: true, validators: [Validators.required] }),
    seats: new FormControl<number | null>(null, [Validators.required, Validators.min(1)]),
    location: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    features: new FormGroup({
      Screen: new FormControl(false, { nonNullable: true }),
      VideoConference: new FormControl(false, { nonNullable: true }),
      Whiteboard: new FormControl(false, { nonNullable: true }),
    }),
    plate: new FormControl('', { nonNullable: true }),
  });
  protected readonly issues = signal<FieldIssue[]>([]);
  protected readonly problem = signal<ApiProblem | null>(null);
  protected readonly added = signal<Resource | null>(null);
  protected readonly add = writeAction((key) => this.resources.create(this.body(), key));

  constructor() {
    this.load();
  }

  protected load(): void {
    const thisLoad = ++this.loadNumber;
    this.isLoading.set(true);
    this.loadProblem.set(null);
    this.resources.list().subscribe({
      next: (page) => {
        if (thisLoad !== this.loadNumber) return;
        this.rows.set(page.items);
        this.isLoading.set(false);
      },
      error: (problem: ApiProblem) => {
        if (thisLoad !== this.loadNumber) return;
        this.loadProblem.set(problem);
        this.isLoading.set(false);
      },
    });
  }

  protected issueOf(field: string): FieldIssue | undefined {
    return this.issues().find((issue) => issue.field === field);
  }

  protected featureList(resource: Resource): string {
    const features = resource.features ?? [];
    return ROOM_FEATURES.filter((feature) => features.includes(feature.value)).map((feature) => feature.label).join(', ');
  }

  protected submit(): void {
    if (this.add.busy()) return;
    this.problem.set(null);
    this.added.set(null);
    const shape = shapeIssues({ ...this.form.controls }, SHAPE_MESSAGES);
    this.issues.set(shape);
    if (shape.length > 0) {
      this.focusSummary();
      return;
    }
    this.add.run().subscribe({
      next: (resource) => {
        this.added.set(resource);
        this.form.reset();
        this.load();
      },
      error: (problem: ApiProblem) => this.show(problem),
    });
  }

  private body(): ResourceInput {
    const { name, type, seats, location, features, plate } = this.form.getRawValue();
    const chosen: RoomFeature[] = ROOM_FEATURES.map((feature) => feature.value).filter((feature) => features[feature]);
    return {
      name: name.trim(),
      type: type as ResourceType, // the form only sends once its shape check has a type chosen
      location: location.trim(),
      description: '',
      seats,
      features: chosen,
      plate: plate.trim() === '' ? null : plate.trim(),
    };
  }

  private show(problem: ApiProblem): void {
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
