import { NgTemplateOutlet } from '@angular/common';
import {
  ChangeDetectionStrategy, Component, ElementRef, Injector, afterNextRender, computed, inject, input, signal, viewChild,
} from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService, DemoAccount } from '../../../core/api/auth.service';
import { FieldIssue, fieldIssues, goTo, shapeIssues } from '../../../core/problem/problem-issues';
import { ApiProblem } from '../../../core/problem/problem';
import { writeAction } from '../../../core/write/write-action';

/** Where a signed-in visitor lands when nothing sent them elsewhere (flows FL-1 step 2). */
const HOME = '/find';

const SHAPE_MESSAGES = Object.fromEntries([['email', 'Enter your email address'], ['password', 'Enter your password']]);

/** The sign-in screen (docs/design/screens/sign-in): demo picker and email form (USER-2, USER-3, UX-2). */
@Component({
  selector: 'app-sign-in',
  imports: [ReactiveFormsModule, NgTemplateOutlet],
  templateUrl: './sign-in.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SignIn {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly injector = inject(Injector);
  private readonly summary = viewChild<ElementRef<HTMLElement>>('summary');

  /** The `returnUrl` query parameter the auth guard set. */
  readonly returnUrl = input<string | undefined>();

  /** `null` while the demo accounts load. */
  protected readonly accounts = signal<DemoAccount[] | null>(null);
  /** The demo picker is off: the API answered 404 (web-architecture C6). */
  protected readonly pickerOff = signal(false);
  protected readonly pickerProblem = signal<ApiProblem | null>(null);
  protected readonly pickedId = signal<string | null>(null);

  protected readonly form = new FormGroup({
    email: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    password: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
  });
  /** What the form shows after a refused sign-in or a failed shape check. */
  protected readonly problem = signal<ApiProblem | null>(null);
  protected readonly shape = signal<FieldIssue[]>([]);

  protected readonly demoSignIn = writeAction(() => this.auth.signInAs(this.pickedId() ?? ''));
  protected readonly emailSignIn = writeAction(() => this.auth.signIn(this.form.controls.email.value, this.form.controls.password.value));
  protected readonly isBusy = computed(() => this.demoSignIn.busy() || this.emailSignIn.busy());

  /** What the error summary lists: failed shape checks, or the API's own field refusals. */
  protected readonly issues = computed(() => {
    const problem = this.problem();
    return [...this.shape(), ...(problem ? fieldIssues(problem, {}) : [])];
  });

  protected readonly hasFailure = computed(() => this.issues().length > 0 || this.problem() !== null);
  protected readonly goTo = goTo;

  constructor() {
    this.auth.demoAccounts().subscribe({
      next: (accounts) => this.accounts.set(accounts),
      error: (problem: ApiProblem) => {
        if (problem.status === 404) this.pickerOff.set(true);
        else this.pickerProblem.set(problem);
      },
    });
  }

  protected issueOf(field: string): FieldIssue | undefined {
    return this.issues().find((issue) => issue.field === field);
  }

  protected signInAs(account: DemoAccount): void {
    if (this.isBusy()) return;
    this.pickedId.set(account.userId);
    this.pickerProblem.set(null);
    this.demoSignIn.run().subscribe({
      next: () => this.land(),
      error: (problem: ApiProblem) => this.pickerProblem.set(problem),
    });
  }

  protected submit(): void {
    if (this.isBusy()) return;
    this.problem.set(null);
    const shape = shapeIssues(this.form.controls, SHAPE_MESSAGES);
    this.shape.set(shape);
    if (shape.length > 0) {
      this.focusSummary();
      return;
    }
    this.emailSignIn.run().subscribe({
      next: () => this.land(),
      error: (problem: ApiProblem) => {
        this.problem.set(problem);
        this.focusSummary();
      },
    });
  }

  private land(): void {
    const target = this.returnUrl();
    const isInternal = target !== undefined && target.startsWith('/') && !target.startsWith('//');
    void this.router.navigateByUrl(isInternal ? target : HOME);
  }

  private focusSummary(): void {
    afterNextRender(() => this.summary()?.nativeElement.focus(), { injector: this.injector });
  }
}
