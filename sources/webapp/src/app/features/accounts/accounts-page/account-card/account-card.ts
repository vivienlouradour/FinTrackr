import { Component, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { TranslocoPipe } from '@jsverse/transloco';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucidePencil, lucideTrash2 } from '@ng-icons/lucide';
import { HlmBadge } from '@spartan-ng/helm/badge';
import { HlmButton } from '@spartan-ng/helm/button';
import { HlmCardImports } from '@spartan-ng/helm/card';
import { AccountSummaryDto } from '../../../../api/generate/api.schemas';
import { AccountSummary } from '../../components/account-summary/account-summary';

/** Opens the account from anywhere on the card, except from its two buttons. */
@Component({
  selector: 'app-account-card',
  imports: [
    AccountSummary,
    HlmBadge,
    HlmButton,
    HlmCardImports,
    NgIcon,
    RouterLink,
    TranslocoPipe,
  ],
  providers: [provideIcons({ lucidePencil, lucideTrash2 })],
  templateUrl: './account-card.html',
})
export class AccountCard {
  readonly item = input.required<AccountSummaryDto>();
  readonly edit = output<void>();
  readonly delete = output<void>();
}
