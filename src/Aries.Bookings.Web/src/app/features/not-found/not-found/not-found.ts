import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';

/** The not-found screen (docs/design/screens/not-found): an unknown page (empty) and the wrong role (forbidden), each
 * naming the path (USER-2). */
@Component({
  selector: 'app-not-found',
  imports: [RouterLink],
  templateUrl: './not-found.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class NotFound {
  private readonly route = inject(ActivatedRoute);

  /** Route data of `forbidden`: the role guard sent the visitor here. */
  readonly forbidden = input(false);
  /** Query parameter of `forbidden`: the admin path the visitor asked for. */
  readonly path = input('');

  /** The path the message names: the one the role guard turned away, else the unknown page's own. */
  protected readonly asked = computed(() =>
    this.forbidden() ? this.path() : `/${this.route.snapshot.url.map((segment) => segment.path).join('/')}`);
}
