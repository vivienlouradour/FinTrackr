import { Component, output } from '@angular/core';
import { TranslocoPipe } from '@jsverse/transloco';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucideTriangleAlert } from '@ng-icons/lucide';
import { HlmButton } from '@spartan-ng/helm/button';
import { HlmEmptyImports } from '@spartan-ng/helm/empty';

/** Shown instead of the content of a page when the accounts cannot be loaded. */
@Component({
  selector: 'app-accounts-error',
  imports: [HlmButton, HlmEmptyImports, NgIcon, TranslocoPipe],
  providers: [provideIcons({ lucideTriangleAlert })],
  templateUrl: './accounts-error.html',
})
export class AccountsError {
  readonly retry = output<void>();
}
