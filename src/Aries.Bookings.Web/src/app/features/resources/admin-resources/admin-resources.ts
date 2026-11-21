import { LowerCasePipe, NgTemplateOutlet } from '@angular/common';
import {
  ChangeDetectionStrategy, Component, ElementRef, Injector, afterNextRender, inject, signal, viewChild,
} from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import {
  CateringItem, ROOM_FEATURES, Resource, ResourceInput, ResourceType, ResourcesService, RoomFeature,
} from '../../../core/api/resources.service';
import { ApiProblem } from '../../../core/problem/problem';
import { FieldIssue, fieldIssues, goTo, shapeIssues } from '../../../core/problem/problem-issues';
import { WriteAction, writeAction } from '../../../core/write/write-action';

const SHAPE_MESSAGES = {
  name: 'Enter a name',
  type: 'Choose a type',
  seats: 'Enter the number of seats',
  location: 'Enter a location',
};
const RESOURCE_RULE_FIELDS = { 'RES-1': 'name' };

const NO_ITEM_NAME = 'Enter a name for the menu item';

/** The admin resources screen (docs/design/screens/admin-resources): resource table, add resource (RES-1, UX-2) and
 * the catering menu (RES-4). */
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

  // The catering menu (RES-4). `items` is null until the read answers.
  protected readonly items = signal<CateringItem[] | null>(null);
  protected readonly itemsProblem = signal<ApiProblem | null>(null);
  protected readonly newItem = signal('');
  protected readonly newItemError = signal<string | null>(null);
  protected readonly itemWriteProblem = signal<ApiProblem | null>(null);
  protected readonly retiringItem = signal<string | null>(null);
  private readonly retirements = new Map<string, WriteAction<CateringItem>>();
  protected readonly addItem = writeAction(() => this.resources.addCateringItem({ name: this.newItem().trim(), description: this.newItem().trim() }));

  constructor() {
    this.load();
    this.loadItems();
  }

  protected loadItems(): void {
    this.itemsProblem.set(null);
    this.resources.cateringItems().subscribe({
      next: (items) => this.items.set(items),
      error: (problem: ApiProblem) => this.itemsProblem.set(problem),
    });
  }

  protected retiredCount(): number {
    return this.items()?.filter((item) => item.retired).length ?? 0;
  }

  protected typeNewItem(event: Event): void {
    this.newItem.set((event.target as HTMLInputElement).value);
  }

  /** RES-4: a new menu item by name; the list shows it from the API's fresh read, never before the 201 (UX-2). */
  protected submitItem(event: Event): void {
    event.preventDefault();
    if (this.addItem.busy()) return;
    this.itemWriteProblem.set(null);
    const empty = this.newItem().trim() === '';
    this.newItemError.set(empty ? NO_ITEM_NAME : null);
    if (empty) return;
    this.addItem.run().subscribe({
      next: () => {
        this.newItem.set('');
        this.loadItems();
      },
      error: (problem: ApiProblem) => this.itemWriteProblem.set(problem),
    });
  }

  /** One click retires an item: the body is `{}`, the signed region asks no reason (api-contract C8.3). */
  protected retireItem(item: CateringItem): void {
    if (this.retiringItem() !== null) return;
    let action = this.retirements.get(item.id);
    if (!action) {
      action = writeAction(() => this.resources.retireCateringItem(item.id));
      this.retirements.set(item.id, action);
    }
    this.itemWriteProblem.set(null);
    this.retiringItem.set(item.id);
    action.run().subscribe({
      next: () => {
        this.retiringItem.set(null);
        this.loadItems();
      },
      error: (problem: ApiProblem) => {
        this.retiringItem.set(null);
        this.itemWriteProblem.set(problem);
      },
    });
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
