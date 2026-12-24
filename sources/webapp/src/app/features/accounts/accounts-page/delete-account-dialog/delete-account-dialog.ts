import { DecimalPipe, I18nPluralPipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { TranslocoPipe } from '@jsverse/transloco';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucideTriangleAlert } from '@ng-icons/lucide';
import { BrnDialogRef, injectBrnDialogContext } from '@spartan-ng/brain/dialog';
import { HlmButton } from '@spartan-ng/helm/button';
import { HlmDialogImports } from '@spartan-ng/helm/dialog';
import { HlmFieldImports } from '@spartan-ng/helm/field';
import { HlmInput } from '@spartan-ng/helm/input';
import { HlmSpinner } from '@spartan-ng/helm/spinner';
import { firstValueFrom } from 'rxjs';
import { AccountsService } from '../../../../api/generate/accounts';
import { AccountSummaryDto } from '../../../../api/generate/api.schemas';

export interface DeleteAccountContext {
  item: AccountSummaryDto;
  /** Called once the API has deleted the account, even if the dialog was closed. */
  deleted: () => void;
}

/** Spaces are compared as the browser shows them. */
const normalize = (name: string) => name.trim().replace(/\s+/g, ' ');

/**
 * Confirms the deletion of an account. When transactions would be deleted with
 * it, the name of the account must be typed first.
 */
@Component({
  selector: 'app-delete-account-dialog',
  imports: [
    DecimalPipe,
    HlmButton,
    HlmDialogImports,
    HlmFieldImports,
    HlmInput,
    HlmSpinner,
    I18nPluralPipe,
    NgIcon,
    TranslocoPipe,
  ],
  providers: [provideIcons({ lucideTriangleAlert })],
  templateUrl: './delete-account-dialog.html',
})
export class DeleteAccountDialog {
  private readonly accounts = inject(AccountsService);
  private readonly dialog = inject(BrnDialogRef);
  private readonly context = injectBrnDialogContext<DeleteAccountContext>();

  protected readonly account = this.context.item.account;
  protected readonly transactionCount =
    this.context.item.summary.transactionCount;
  protected readonly transactionTexts = {
    one: 'accounts.deletion.transactions.one',
    other: 'accounts.deletion.transactions.other',
  };

  protected readonly typedName = signal('');
  protected readonly isDeleting = signal(false);
  protected readonly hasFailed = signal(false);
  protected readonly isConfirmed = computed(
    () =>
      this.transactionCount === 0 ||
      normalize(this.typedName()) === normalize(this.account.name)
  );

  protected async confirm(event: Event): Promise<void> {
    event.preventDefault();
    if (!this.isConfirmed() || this.isDeleting()) return;

    this.isDeleting.set(true);
    this.hasFailed.set(false);

    try {
      await firstValueFrom(this.accounts.deleteAccount(this.account.id));
    } catch {
      this.hasFailed.set(true);
      return;
    } finally {
      this.isDeleting.set(false);
    }

    this.context.deleted();
    this.dialog.close();
  }
}
