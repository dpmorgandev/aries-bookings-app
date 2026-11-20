import { NgTemplateOutlet } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { Resource, RuleText } from '../../../../core/api/resources.service';
import { ApiProblem } from '../../../../core/problem/problem';

/** The rules panel beside the book form (CON-10): the API's words for the resource, each marked when a refusal names
 * its rule. The host is the form-with-aside's aside. */
@Component({
  selector: 'app-book-rules',
  imports: [NgTemplateOutlet],
  templateUrl: './book-rules.html',
  host: { class: 'k-form-with-aside__aside' },
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class BookRules {
  readonly resource = input.required<Resource>();
  /** The API's rule words, null while they are read. */
  readonly rules = input.required<RuleText[] | null>();
  /** A 422's refusal, when there is one: its rules are marked as failing. */
  readonly refused = input<ApiProblem | null>(null);

  protected readonly panelRules = computed(() => {
    const failing = new Set(this.refused()?.violations.map((violation) => violation.ruleId));
    return (this.rules() ?? []).map((rule) => ({ ...rule, fails: failing.has(rule.ruleId) }));
  });
  protected readonly panelCount = computed(() => {
    const [applying, failing] = [this.panelRules().length, this.panelRules().filter((rule) => rule.fails).length];
    const applies = applying === 1 ? '1 rule applies' : `${applying} rules apply`;
    return failing > 0 ? `${applies} · ${failing} fail` : applies;
  });
}
