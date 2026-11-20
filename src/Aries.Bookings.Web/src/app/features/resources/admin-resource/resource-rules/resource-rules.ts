import { NgTemplateOutlet } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, effect, inject, input, signal, untracked } from '@angular/core';
import { BrokenBooking, ConstraintSet, ConstraintsService } from '../../../../core/api/constraints.service';
import { Resource, ResourceType, RuleText } from '../../../../core/api/resources.service';
import { ApiProblem } from '../../../../core/problem/problem';
import { formatTime, formatWeekdayDate } from '../../../../core/time/london-time';
import { WriteAction, writeAction } from '../../../../core/write/write-action';
import { TimeField } from '../../../../kit';
import {
  HintContext, HintField, RULE_OF, RulesField, RulesModel, WEEKDAYS, WHO_CHOICES, WhoMayBookChoice, changesOf, hintOf, modelOf, setOf, unreadable,
} from './rules-model';

type Scope = 'resource' | 'type';

/** Where the save is: the form, asking the API what the change would break, listing it, or saving. */
type Step = 'form' | 'checking' | 'preview' | 'saving';

const NO_NUMBER = 'Enter a number, 0 or more';
const NO_TIME = 'Enter a time as HH:mm, e.g. 08:00';

/** The rules of one resource, or of every resource of its type (docs/design/screens/admin-resource: constraints and
 * constraint-preview; CON-1..11). The form shows the values in force (the scope's own set over the type defaults); Save
 * the rules first asks the API what the change would break (CON-11), then saves what the admin chose. Whether a rule
 * holds is the API's to say; the form only converts hours and days to the wire's minutes and weekdays. */
@Component({
  selector: 'app-resource-rules',
  imports: [NgTemplateOutlet, TimeField],
  templateUrl: './resource-rules.html',
  host: { class: 's-stack-loose' },
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ResourceRules {
  private readonly constraints = inject(ConstraintsService);

  readonly resourceId = input.required<string>();
  /** The resource once the page has read it; the form waits for its type. */
  readonly resource = input<Resource | null>(null);
  /** True while another save on the page is in flight (UX-2). */
  readonly held = input(false);

  protected readonly weekdays = WEEKDAYS;
  protected readonly whoChoices = WHO_CHOICES;
  protected readonly noNumber = NO_NUMBER;
  protected readonly formatWeekdayDate = formatWeekdayDate;
  protected readonly formatTime = formatTime;

  private readonly own = signal<ConstraintSet | null>(null);
  private readonly ownProblem = signal<ApiProblem | null>(null);
  private readonly defaults = signal<Partial<Record<ResourceType, ConstraintSet>>>({});
  private readonly defaultsProblems = signal<Partial<Record<ResourceType, ApiProblem>>>({});
  protected readonly words = signal<RuleText[] | null>(null);
  protected readonly wordsProblem = signal<ApiProblem | null>(null);

  protected readonly scope = signal<Scope>('resource');
  /** What the form showed when it was last filled, and what it shows now. */
  private readonly shown = signal<RulesModel | null>(null);
  protected readonly model = signal<RulesModel | null>(null);
  protected readonly opensError = signal<string | null>(null);
  protected readonly closesError = signal<string | null>(null);
  protected readonly numberErrors = signal<readonly RulesField[]>([]);

  protected readonly step = signal<Step>('form');
  protected readonly broken = signal<BrokenBooking[]>([]);
  protected readonly changes = signal<string[]>([]);
  protected readonly problem = signal<ApiProblem | null>(null);
  private proposal: WriteAction<ConstraintSet> | null = null;

  private readonly type = computed(() => this.resource()?.type ?? null);
  /** Why the form can't be filled: this resource's own set, or its own type's defaults, did not load. */
  protected readonly readProblem = computed(() => {
    const type = this.type();
    return this.ownProblem() ?? (type ? this.defaultsProblems()[type] ?? null : null);
  });
  private readonly typeSet = computed(() => {
    const type = this.type();
    return type ? this.defaults()[type] ?? null : null;
  });
  /** The scope's own set: this resource's, or the type's defaults. */
  private readonly scopeSet = computed(() => (this.scope() === 'resource' ? this.own() : this.typeSet()));
  protected readonly typeName = computed(() => this.type() ?? 'Room');
  protected readonly typeWord = computed(() => this.typeName().toLowerCase());
  protected readonly isBusy = computed(() => this.step() !== 'form' || this.held());

  constructor() {
    effect(() => {
      const id = this.resourceId();
      untracked(() => this.read(id));
    });
    effect(() => {
      const ready = this.resource() !== null && this.own() !== null && this.typeSet() !== null;
      if (ready && untracked(this.shown) === null) untracked(() => this.fill());
    });
  }

  protected ruleChip(field: HintField): string {
    return RULE_OF[field];
  }

  protected hintWords(field: HintField): string {
    const [scopeSet, model, shown, resource] = [this.scopeSet(), this.model(), this.shown(), this.resource()];
    if (!scopeSet || !model || !shown || !resource) return '';
    const context: HintContext = {
      scope: this.scope(), own: scopeSet, defaults: this.typeSet(), now: model, shown, resourceName: resource.name, typeName: this.typeName(),
    };
    return hintOf(field, context);
  }

  protected rulesText(rules: readonly RuleText[]): string {
    return rules.map((rule) => rule.text).join(' · ');
  }

  protected pickScope(event: Event): void {
    this.scope.set((event.target as HTMLSelectElement).value as Scope);
    this.close();
    this.fill();
  }

  protected typeNumber(field: RulesField, event: Event): void {
    this.edit({ [field]: (event.target as HTMLInputElement).value });
  }

  protected toggleDay(index: number, event: Event): void {
    const ticked = (event.target as HTMLInputElement).checked;
    this.model.update((now) => (now ? { ...now, days: now.days.map((day, at) => (at === index ? ticked : day)) } : now));
  }

  protected setTime(field: 'opens' | 'closes', value: string | null): void {
    this.edit({ [field]: value ?? '' });
  }

  protected pickWho(event: Event): void {
    this.edit({ who: (event.target as HTMLSelectElement).value as WhoMayBookChoice });
  }

  protected tickApproval(event: Event): void {
    this.edit({ requiresApproval: (event.target as HTMLInputElement).checked });
  }

  /** Save the rules: ask what the change would break first (CON-11); with nothing broken it saves at once. */
  protected check(event: Event): void {
    event.preventDefault();
    const [scopeSet, now, shown, type] = [this.scopeSet(), this.model(), this.shown(), this.type()];
    if (this.step() !== 'form' || this.held() || !scopeSet || !now || !shown || !type || !this.isReadable(now)) return;
    const set = setOf(scopeSet, now, shown);
    this.proposal = writeAction(() => this.sendSave(type, set));
    this.changes.set(changesOf(now, shown));
    this.problem.set(null);
    this.step.set('checking');
    this.sendPreview(type, set).subscribe({
      next: (preview) => {
        this.broken.set(preview.brokenBookings);
        if (preview.brokenBookings.length === 0) this.save();
        else this.step.set('preview');
      },
      error: (problem: ApiProblem) => this.refused(problem),
    });
  }

  /** The admin has seen what stands: save the previewed set. */
  protected save(): void {
    const proposal = this.proposal;
    if (proposal === null || proposal.busy()) return;
    this.step.set('saving');
    proposal.run().subscribe({
      next: (saved) => this.saved(saved),
      error: (problem: ApiProblem) => this.refused(problem),
    });
  }

  /** Cancel the change: the preview closes, nothing is saved, the form shows what it was. */
  protected cancel(): void {
    this.close();
    this.fill();
  }

  private edit(changes: Partial<RulesModel>): void {
    this.model.update((now) => (now ? { ...now, ...changes } : now));
  }

  /** Words beside a time or number the form can't send; the API's own refusals come back as the problem. */
  private isReadable(now: RulesModel): boolean {
    const hasDays = now.days.some((day) => day);
    this.numberErrors.set(unreadable(now));
    if (hasDays && now.opens === '' && this.opensError() === null) this.opensError.set(NO_TIME);
    if (hasDays && now.closes === '' && this.closesError() === null) this.closesError.set(NO_TIME);
    return this.numberErrors().length === 0 && this.opensError() === null && this.closesError() === null;
  }

  private sendPreview(type: ResourceType, set: ConstraintSet) {
    return this.scope() === 'resource' ? this.constraints.preview(this.resourceId(), set) : this.constraints.previewForType(type, set);
  }

  private sendSave(type: ResourceType, set: ConstraintSet) {
    return this.scope() === 'resource' ? this.constraints.saveForResource(this.resourceId(), set) : this.constraints.saveForType(type, set);
  }

  private saved(set: ConstraintSet): void {
    if (this.scope() === 'resource') this.own.set(set);
    else if (this.type()) this.defaults.update((all) => ({ ...all, [this.typeName()]: set }));
    this.close();
    this.fill();
    this.loadWords();
  }

  private refused(problem: ApiProblem): void {
    this.problem.set(problem);
    this.step.set('form');
  }

  private close(): void {
    this.step.set('form');
    this.problem.set(null);
    this.broken.set([]);
    this.proposal = null;
    this.numberErrors.set([]);
    this.opensError.set(null);
    this.closesError.set(null);
  }

  /** Fills the form with the values in force for the scope. */
  private fill(): void {
    const scopeSet = this.scopeSet();
    if (scopeSet === null) return;
    const model = modelOf(scopeSet, this.scope() === 'resource' ? this.typeSet() : null);
    this.shown.set(model);
    this.model.set(model);
  }

  private read(id: string): void {
    this.shown.set(null);
    this.ownProblem.set(null);
    this.defaultsProblems.set({});
    this.constraints.forResource(id).subscribe({ next: (set) => this.own.set(set), error: (problem: ApiProblem) => this.ownProblem.set(problem) });
    for (const type of ['Room', 'Car'] as const) {
      this.constraints.forType(type).subscribe({
        next: (set) => this.defaults.update((all) => ({ ...all, [type]: set })),
        error: (problem: ApiProblem) => this.defaultsProblems.update((all) => ({ ...all, [type]: problem })),
      });
    }
    this.loadWords();
  }

  /** CON-10: what members see, in the API's words, through the session cache (UX-3). */
  private loadWords(): void {
    this.wordsProblem.set(null);
    this.constraints.rules(this.resourceId()).subscribe({
      next: (rules) => this.words.set(rules),
      error: (problem: ApiProblem) => this.wordsProblem.set(problem),
    });
  }
}
