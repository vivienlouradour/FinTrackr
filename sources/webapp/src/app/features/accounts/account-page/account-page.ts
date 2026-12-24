import { Component, computed, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { TranslocoPipe } from '@jsverse/transloco';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucideArrowLeft } from '@ng-icons/lucide';
import { HlmBadge } from '@spartan-ng/helm/badge';
import { HlmButton } from '@spartan-ng/helm/button';
import { HlmCardImports } from '@spartan-ng/helm/card';
import { HlmEmptyImports } from '@spartan-ng/helm/empty';
import { HlmSkeleton } from '@spartan-ng/helm/skeleton';
import { getAccountSummariesResource } from '../../../api/generate/accounts';
import { AccountSummary } from '../components/account-summary/account-summary';
import { AccountsError } from '../components/accounts-error/accounts-error';

/** First version of the page of an account: only its own information. */
@Component({
  selector: 'app-account-page',
  imports: [
    AccountsError,
    AccountSummary,
    HlmBadge,
    HlmButton,
    HlmCardImports,
    HlmEmptyImports,
    HlmSkeleton,
    NgIcon,
    RouterLink,
    TranslocoPipe,
  ],
  providers: [provideIcons({ lucideArrowLeft })],
  templateUrl: './account-page.html',
})
export class AccountPage {
  /** Route parameter. */
  readonly id = input.required<string>();

  // The API has no endpoint for a single account
  protected readonly accounts = getAccountSummariesResource();

  protected readonly item = computed(() =>
    this.accounts.hasValue()
      ? this.accounts.value().find(({ account }) => account.id === this.id())
      : undefined
  );
}
