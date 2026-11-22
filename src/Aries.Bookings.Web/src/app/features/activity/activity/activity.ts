import { NgTemplateOutlet } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, effect, inject, input, signal, untracked } from '@angular/core';
import { ActivityEntry, ActivityQuery, ActivityService, Channel, EntityType } from '../../../core/api/activity.service';
import { Page } from '../../../core/api/page';
import { Resource, ResourcesService } from '../../../core/api/resources.service';
import { UsersService } from '../../../core/api/users.service';
import { SessionStore, User } from '../../../core/auth/session.store';
import { Pager, pagerOf } from '../../../core/format/pagination';
import { ApiProblem } from '../../../core/problem/problem';
import { formatDate, formatDateTime } from '../../../core/time/london-time';
import { DateField } from '../../../kit';
import {
  ACTION_CHOICES, CHANNEL_CHOICES, CHANNEL_ICONS, CHANNEL_WORDS, ENTITY_CHOICES, fieldWords, sentenceOf, valueWords,
} from './activity-words';

interface Filters {
  userId: string;
  entity: string;
  action: string;
  channel: string;
  from: string | null;
  to: string | null;
}

const NO_FILTERS: Filters = { userId: '', entity: '', action: '', channel: '', from: null, to: null };
const OFFICE_DATE = /^\d{4}-\d{2}-\d{2}$/;

/** The filters a link opens the page with, each as its query parameter reads (empty when absent). */
interface Link {
  userId: string;
  entityType: string;
  entityId: string;
  action: string;
  channel: string;
  from: string;
  to: string;
}

type Choices = readonly { label: string; wire: string }[];

/** The wire value a choice stands for; a value no choice names (the assistant may filter by any action) stands for itself. */
const wireOf = (choices: Choices, label: string) => choices.find((choice) => choice.label === label)?.wire ?? label;
const labelOf = (choices: Choices, wire: string) => choices.find((choice) => choice.wire === wire)?.label ?? wire;

/** The choices a filter offers, with the one picked added when none of them is it, so a link's filter is never lost. */
const offered = (choices: Choices, picked: string): Choices =>
  picked === '' || choices.some((choice) => choice.label === picked) ? choices : [...choices, { label: picked, wire: picked }];

/** The activity screen (docs/design/screens/activity; AUDIT-2, API-4): every user's entries for an Admin, a Member's own
 * for a Member, filtered and paged as the API sends them, newest first. */
@Component({
  selector: 'app-activity',
  imports: [NgTemplateOutlet, DateField],
  templateUrl: './activity.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Activity {
  private readonly activity = inject(ActivityService);
  private readonly users = inject(UsersService);
  private readonly resources = inject(ResourcesService);
  protected readonly me = inject(SessionStore).user;
  private loadNumber = 0;

  // The filters a link opens this page with: a booking or resource page sets `entityId` (api-contract C8.8), the assistant
  // sets every filter its `search_activity` used, as office dates (AUDIT-3). The page reads and applies each one.
  readonly userId = input<string>();
  readonly entityType = input<string>();
  readonly entityId = input<string>();
  readonly action = input<string>();
  readonly channel = input<string>();
  readonly from = input<string>();
  readonly to = input<string>();

  protected readonly sentenceOf = sentenceOf;
  protected readonly fieldWords = fieldWords;
  protected readonly valueWords = valueWords;
  protected readonly whenOf = formatDateTime;
  protected readonly channelWords = CHANNEL_WORDS;
  protected readonly channelIcons = CHANNEL_ICONS;
  protected readonly isMember = computed(() => this.me()?.role !== 'Admin');
  protected readonly entityChoices = computed(() => offered(ENTITY_CHOICES.filter((choice) => !this.isMember() || choice.member), this.fields().entity));
  protected readonly actionChoices = computed(() => offered(ACTION_CHOICES.filter((choice) => !this.isMember() || choice.member), this.fields().action));
  protected readonly channelOffered = computed(() => offered(CHANNEL_CHOICES, this.fields().channel));

  protected readonly result = signal<Page<ActivityEntry> | null>(null);
  protected readonly isLoading = signal(true);
  protected readonly loadProblem = signal<ApiProblem | null>(null);
  protected readonly pager = computed<Pager | null>(() => {
    const page = this.result();
    return page ? pagerOf(page, 'entries') : null;
  });

  protected readonly fields = signal<Filters>(NO_FILTERS);
  protected readonly applied = signal<Filters>(NO_FILTERS);
  protected readonly fromError = signal<string | null>(null);
  protected readonly toError = signal<string | null>(null);
  protected readonly pageNumber = signal(1);
  /** The one record a link asked for; it stays while other filters change. */
  private readonly recordId = signal('');
  protected readonly isFiltered = computed(() => this.recordId() !== '' || JSON.stringify(this.applied()) !== JSON.stringify(NO_FILTERS));
  protected readonly userOptions = signal<User[]>([]);
  protected readonly userProblem = signal<ApiProblem | null>(null);
  /** The resources list from the session cache (UX-3), read when a link names one record, to name that record's chip. */
  private readonly resourceList = signal<readonly Resource[]>([]);
  protected readonly resourceProblem = signal<ApiProblem | null>(null);

  private readonly link = computed<Link>(() => ({
    userId: this.userId() ?? '', entityType: this.entityType() ?? '', entityId: this.entityId() ?? '',
    action: this.action() ?? '', channel: this.channel() ?? '', from: this.from() ?? '', to: this.to() ?? '',
  }));

  constructor() {
    effect(() => {
      const link = this.link();
      untracked(() => this.openWith(link));
    });
    if (!this.isMember()) this.loadUsers();
  }

  /** Applies the filters the page was opened with (none, on a plain visit) and reads the entries. A Member's read carries
   * no user: the API keeps them to their own entries. */
  private openWith(link: Link): void {
    const linked: Filters = {
      userId: this.isMember() ? '' : link.userId,
      entity: labelOf(ENTITY_CHOICES, link.entityType),
      action: labelOf(ACTION_CHOICES, link.action),
      channel: labelOf(CHANNEL_CHOICES, link.channel),
      from: OFFICE_DATE.test(link.from) ? link.from : null,
      to: OFFICE_DATE.test(link.to) ? link.to : null,
    };
    this.fields.set(linked);
    this.applied.set(linked);
    this.recordId.set(link.entityId);
    this.pageNumber.set(1);
    this.load();
    if (link.entityId !== '') this.loadResources();
  }

  protected load(): void {
    const thisLoad = ++this.loadNumber;
    this.isLoading.set(true);
    this.loadProblem.set(null);
    this.activity.list(this.query()).subscribe({
      next: (page) => {
        if (thisLoad !== this.loadNumber) return;
        this.result.set(page);
        this.isLoading.set(false);
      },
      error: (problem: ApiProblem) => {
        if (thisLoad !== this.loadNumber) return;
        this.loadProblem.set(problem);
        this.isLoading.set(false);
      },
    });
  }

  /** A Member's read carries no user: the API scopes it to their own entries (api-contract C8.8). */
  private query(): ActivityQuery {
    const { userId, entity, action, channel, from, to } = this.applied();
    const entityType = wireOf(ENTITY_CHOICES, entity) as EntityType | '';
    const wireAction = wireOf(ACTION_CHOICES, action);
    const wireChannel = wireOf(CHANNEL_CHOICES, channel) as Channel | '';
    return {
      ...(userId ? { userId } : {}),
      ...(entityType ? { entityType } : {}),
      ...(this.recordId() ? { entityId: this.recordId() } : {}),
      ...(wireAction ? { action: wireAction } : {}),
      ...(wireChannel ? { channel: wireChannel } : {}),
      ...(from ? { from } : {}),
      ...(to ? { to } : {}),
      page: this.pageNumber(),
    };
  }

  private loadResources(): void {
    this.resources.list().subscribe({
      next: (page) => this.resourceList.set(page.items),
      error: (problem: ApiProblem) => this.resourceProblem.set(problem),
    });
  }

  private loadUsers(): void {
    this.users.list().subscribe({
      next: (page) => this.userOptions.set(page.items),
      error: (problem: ApiProblem) => this.userProblem.set(problem),
    });
  }

  protected choose(field: 'userId' | 'entity' | 'action' | 'channel', event: Event): void {
    const value = (event.target as HTMLSelectElement).value;
    this.fields.update((fields) => ({ ...fields, [field]: value }));
  }

  protected setDay(field: 'from' | 'to', day: string | null): void {
    this.fields.update((fields) => ({ ...fields, [field]: day }));
  }

  /** A date field holding text that is not a date has already said so (`DateField`); nothing is asked until it is fixed. */
  protected filter(event: Event): void {
    event.preventDefault();
    if (this.fromError() !== null || this.toError() !== null) return;
    this.applied.set(this.fields());
    this.pageNumber.set(1);
    this.load();
  }

  protected showAll(): void {
    this.fields.set(NO_FILTERS);
    this.applied.set(NO_FILTERS);
    this.fromError.set(null);
    this.toError.set(null);
    this.pageNumber.set(1);
    this.load();
  }

  protected showPage(event: Event, page: number): void {
    event.preventDefault();
    this.pageNumber.set(page);
    this.load();
  }

  protected whoseWords(): string {
    return this.isMember() ? `${this.me()?.name ?? 'Your'}’s activity` : 'Everyone’s activity';
  }

  protected filterWords(): { key: string; value: string }[] {
    const { userId, entity, action, channel, from, to } = this.applied();
    const chips = [
      { key: 'User', value: this.userOptions().find((user) => user.id === userId)?.name ?? '' },
      { key: 'Entity', value: entity },
      { key: 'Action', value: action },
      { key: 'Channel', value: channel },
      { key: 'From', value: from ? formatDate(from) : '' },
      { key: 'To', value: to ? formatDate(to) : '' },
      this.recordChip(),
    ];
    return chips.filter((chip) => chip.value !== '');
  }

  /** The record a link named: a resource by its name, from the cached list; any other record by the first listed
   * entry's label, or "one record" when nothing is listed. */
  private recordChip(): { key: string; value: string } {
    const id = this.recordId();
    if (id === '') return { key: 'Record', value: '' };
    const resource = this.resourceList().find((candidate) => candidate.id === id);
    if (resource) return { key: 'Resource:', value: resource.name };
    return { key: 'Record', value: this.result()?.items[0]?.entityLabel ?? 'one record' };
  }
}
