import { NgTemplateOutlet } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';
import { CateringItem, Resource, RuleText } from '../../../../core/api/resources.service';
import { ApiProblem } from '../../../../core/problem/problem';
import { describedBy, errorId } from '../field-ids';

/** A refusal of the catering item, shown inside the add-on with its rule chip. */
export interface CateringViolation {
  message: string;
  ruleId?: string;
}

/** The catering add-on of the book form (RES-4, CON-2, CON-5): the menu, the headcount and the notes. The screen owns
 * the values and sends the booking; this shows them and says what was typed. */
@Component({
  selector: 'app-book-catering',
  imports: [NgTemplateOutlet],
  templateUrl: './book-catering.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class BookCatering {
  readonly resource = input.required<Resource>();
  readonly isRoom = input.required<boolean>();
  /** The API's rule words, of which the catering shows CON-2's and CON-5's. */
  readonly rules = input.required<RuleText[] | null>();
  readonly menu = input.required<CateringItem[]>();
  readonly menuProblem = input<ApiProblem | null>(null);
  readonly item = input('');
  readonly headcount = input('');
  readonly notes = input('');
  readonly itemViolations = input<readonly CateringViolation[]>([]);
  readonly headcountMessages = input<readonly string[]>([]);

  readonly itemPicked = output<string>();
  readonly headcountTyped = output<string>();
  readonly notesTyped = output<string>();

  protected readonly errorId = errorId;
  protected readonly describedBy = describedBy;

  /** The rules the add-on answers to (CON-2's notice, CON-5's seats), in the API's words and order. */
  protected readonly cateringRules = computed(() =>
    (this.rules() ?? []).filter((rule) => rule.ruleId === 'CON-2' || rule.ruleId === 'CON-5').map((rule) => rule.text).join(' · '));

  protected pickItem(event: Event): void {
    this.itemPicked.emit((event.target as HTMLSelectElement).value);
  }

  protected typeHeadcount(event: Event): void {
    this.headcountTyped.emit((event.target as HTMLInputElement).value);
  }

  protected typeNotes(event: Event): void {
    this.notesTyped.emit((event.target as HTMLTextAreaElement).value);
  }
}
