import { NgTemplateOutlet } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { ActivityEntry, ActivityQuery, ActivityService } from '../../../core/api/activity.service';
import { Page } from '../../../core/api/page';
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
  protected readonly me = inject(SessionStore).user;
  /** A booking or resource page links here with `entityId` set (api-contract C8.8); it stays while other filters change. */
  private readonly entityId = inject(ActivatedRoute).snapshot.queryParamMap.get('entityId') ?? '';
  private loadNumber = 0;

  protected readonly sentenceOf = sentenceOf;
  protected readonly fieldWords = fieldWords;
  protected readonly valueWords = valueWords;
  protected readonly whenOf = formatDateTime;
  protected readonly channelWords = CHANNEL_WORDS;
  protected readonly channelIcons = CHANNEL_ICONS;
  protected readonly channelChoices = CHANNEL_CHOICES;
  protected readonly isMember = computed(() => this.me()?.role !== 'Admin');
  protected readonly entityChoices = computed(() => ENTITY_CHOICES.filter((choice) => !this.isMember() || choice.member));
  protected readonly actionChoices = computed(() => ACTION_CHOICES.filter((choice) => !this.isMember() || choice.member));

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
  protected readonly isFiltered = computed(() => this.entityId !== '' || JSON.stringify(this.applied()) !== JSON.stringify(NO_FILTERS));
  protected readonly userOptions = signal<User[]>([]);
  protected readonly userProblem = signal<ApiProblem | null>(null);

  constructor() {
    this.load();
    if (!this.isMember()) this.loadUsers();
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
    const entityType = ENTITY_CHOICES.find((choice) => choice.label === entity)?.wire;
    const wireAction = ACTION_CHOICES.find((choice) => choice.label === action)?.wire;
    const wireChannel = CHANNEL_CHOICES.find((choice) => choice.label === channel)?.wire;
    return {
      ...(userId ? { userId } : {}),
      ...(entityType ? { entityType } : {}),
      ...(this.entityId ? { entityId: this.entityId } : {}),
      ...(wireAction ? { action: wireAction } : {}),
      ...(wireChannel ? { channel: wireChannel } : {}),
      ...(from ? { from } : {}),
      ...(to ? { to } : {}),
      page: this.pageNumber(),
    };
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
      { key: 'Record', value: this.entityId ? (this.result()?.items[0]?.entityLabel ?? 'one record') : '' },
    ];
    return chips.filter((chip) => chip.value !== '');
  }
}
