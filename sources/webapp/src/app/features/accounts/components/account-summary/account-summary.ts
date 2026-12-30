import { DecimalPipe, I18nPluralPipe } from '@angular/common';
import { Component, input } from '@angular/core';
import { TranslocoPipe } from '@jsverse/transloco';
import { AccountSummaryDataDto } from '../../../../api/generate/api.schemas';

/** Sentence such as "12 transactions over 3 holdings". */
@Component({
  selector: 'app-account-summary',
  imports: [DecimalPipe, I18nPluralPipe, TranslocoPipe],
  templateUrl: './account-summary.html',
})
export class AccountSummary {
  readonly summary = input.required<AccountSummaryDataDto>();

  protected readonly transactionTexts = {
    one: 'accounts.summary.transactions.one',
    other: 'accounts.summary.transactions.other',
  };
  protected readonly holdingTexts = {
    one: 'accounts.summary.holdings.one',
    other: 'accounts.summary.holdings.other',
  };
}
