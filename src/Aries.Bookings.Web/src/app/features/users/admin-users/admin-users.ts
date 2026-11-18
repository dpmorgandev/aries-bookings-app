import { NgTemplateOutlet } from '@angular/common';
import {
  ChangeDetectionStrategy, Component, ElementRef, Injector, afterNextRender, inject, signal, viewChild,
} from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { UsersService } from '../../../core/api/users.service';
import { Role, User } from '../../../core/auth/session.store';
import { ApiProblem } from '../../../core/problem/problem';
import { FieldIssue, fieldIssues, goTo, shapeIssues } from '../../../core/problem/problem-issues';
import { writeAction } from '../../../core/write/write-action';

const ADD_SHAPE_MESSAGES = { name: 'Enter a name', email: 'Enter an email address' };
const USER_RULE_FIELDS = { 'USER-1': 'email' };

/** The admin users screen (docs/design/screens/admin-users): user table, add user, deactivate (USER-1, USER-3, UX-2). */
@Component({
  selector: 'app-admin-users',
  imports: [ReactiveFormsModule, NgTemplateOutlet],
  templateUrl: './admin-users.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AdminUsers {
  private readonly users = inject(UsersService);
  private readonly injector = inject(Injector);
  private readonly addSummary = viewChild<ElementRef<HTMLElement>>('addSummary');
  private readonly reasonField = viewChild<ElementRef<HTMLElement>>('reasonField');
  private loadNumber = 0;

  protected readonly goTo = goTo;

  // The table. `rows` is null until the first read answers; a refresh keeps the old rows on screen.
  protected readonly rows = signal<User[] | null>(null);
  protected readonly totalCount = signal(0);
  protected readonly isLoading = signal(true);
  protected readonly loadProblem = signal<ApiProblem | null>(null);
  protected readonly tableProblem = signal<ApiProblem | null>(null);

  // Add user.
  protected readonly addForm = new FormGroup({
    name: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    email: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.email] }),
    role: new FormControl<Role>('Member', { nonNullable: true }),
    isDriver: new FormControl(false, { nonNullable: true }),
  });
  protected readonly addIssues = signal<FieldIssue[]>([]);
  protected readonly addProblem = signal<ApiProblem | null>(null);
  protected readonly added = signal<User | null>(null);
  protected readonly add = writeAction((key) => this.users.create(this.addBody(), key));

  // The driver flag of a row.
  protected readonly flagged = signal<User | null>(null);
  protected readonly driverFlag = writeAction(() => {
    const user = this.flagged();
    if (!user) throw new Error('The driver flag was set with no user chosen');
    return this.users.update(user.id, { name: user.name, email: user.email, role: user.role, isDriver: !user.isDriver });
  });

  // Deactivate.
  protected readonly target = signal<User | null>(null);
  protected readonly deactivated = signal<User | null>(null);
  protected readonly reason = new FormControl('', { nonNullable: true, validators: [Validators.required] });
  protected readonly reasonIssue = signal<FieldIssue | null>(null);
  protected readonly deactivateProblem = signal<ApiProblem | null>(null);
  protected readonly deactivation = writeAction(() => this.users.deactivate(this.target()?.id ?? '', this.reason.value.trim()));

  constructor() {
    this.load();
  }

  protected load(): void {
    const thisLoad = ++this.loadNumber;
    this.isLoading.set(true);
    this.loadProblem.set(null);
    this.users.list().subscribe({
      next: (page) => {
        if (thisLoad !== this.loadNumber) return;
        this.rows.set(page.items);
        this.totalCount.set(page.totalCount);
        this.isLoading.set(false);
      },
      error: (problem: ApiProblem) => {
        if (thisLoad !== this.loadNumber) return;
        this.loadProblem.set(problem);
        this.isLoading.set(false);
      },
    });
  }

  protected addIssueOf(field: string): FieldIssue | undefined {
    return this.addIssues().find((issue) => issue.field === field);
  }

  protected submitAdd(): void {
    if (this.add.busy()) return;
    this.addProblem.set(null);
    this.added.set(null);
    const shape = shapeIssues(this.addForm.controls, ADD_SHAPE_MESSAGES);
    this.addIssues.set(shape);
    if (shape.length > 0) {
      this.focusAddSummary();
      return;
    }
    this.add.run().subscribe({
      next: (user) => {
        this.added.set(user);
        this.addForm.reset();
        this.load();
      },
      error: (problem: ApiProblem) => this.showAddProblem(problem),
    });
  }

  protected toggleDriver(user: User): void {
    if (this.driverFlag.busy()) return;
    this.tableProblem.set(null);
    this.flagged.set(user);
    this.driverFlag.run().subscribe({
      next: () => this.load(),
      error: (problem: ApiProblem) => this.tableProblem.set(problem),
    });
  }

  protected askToDeactivate(user: User): void {
    if (this.deactivation.busy()) return;
    this.target.set(user);
    this.deactivated.set(null);
    this.deactivateProblem.set(null);
    this.reasonIssue.set(null);
    this.reason.reset();
    afterNextRender(() => this.reasonField()?.nativeElement.focus(), { injector: this.injector });
  }

  protected keepActive(): void {
    this.target.set(null);
  }

  protected confirmDeactivation(): void {
    const user = this.target();
    if (!user || this.deactivation.busy()) return;
    this.deactivateProblem.set(null);
    if (this.reason.invalid) {
      this.reasonIssue.set({ field: 'reason', message: 'Enter a reason' });
      return;
    }
    this.reasonIssue.set(null);
    this.deactivation.run().subscribe({
      next: (confirmed) => {
        this.deactivated.set(confirmed);
        this.target.set(null);
        this.load();
      },
      error: (problem: ApiProblem) => this.deactivateProblem.set(problem),
    });
  }

  private addBody() {
    const { name, email, role, isDriver } = this.addForm.getRawValue();
    return { name: name.trim(), email: email.trim(), role, isDriver };
  }

  private showAddProblem(problem: ApiProblem): void {
    const issues = fieldIssues(problem, USER_RULE_FIELDS);
    this.addIssues.set(issues);
    if (issues.length > 0) {
      this.focusAddSummary();
      return;
    }
    this.addProblem.set(problem);
  }

  private focusAddSummary(): void {
    afterNextRender(() => this.addSummary()?.nativeElement.focus(), { injector: this.injector });
  }
}
