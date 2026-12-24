import {
  Component,
  effect,
  inject,
  input,
  output,
  TemplateRef,
  viewChild,
} from '@angular/core';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucidePlus } from '@ng-icons/lucide';
import { HlmButton } from '@spartan-ng/helm/button';
import { PageActionOutlet } from './page-action-outlet';

/**
 * Main action of a page, such as adding an item. Written in the template of the
 * page, it is shown in the page header for as long as the page is open.
 */
@Component({
  selector: 'app-page-action',
  imports: [HlmButton, NgIcon],
  providers: [provideIcons({ lucidePlus })],
  templateUrl: './page-action.html',
})
export class PageAction {
  /** Translated text. On phone, only the icon is visible. */
  readonly label = input.required<string>();
  readonly action = output<void>();

  private readonly button = viewChild.required<TemplateRef<unknown>>('button');

  constructor() {
    const outlet = inject(PageActionOutlet);

    effect(onCleanup => {
      const button = this.button();
      outlet.show(button);
      onCleanup(() => outlet.hide(button));
    });
  }
}
