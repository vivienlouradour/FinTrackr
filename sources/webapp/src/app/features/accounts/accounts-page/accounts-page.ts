import { Component, ElementRef, inject, viewChild } from '@angular/core';
import { TranslocoPipe, TranslocoService } from '@jsverse/transloco';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { lucidePlus } from '@ng-icons/lucide';
import { HlmDialogService } from '@spartan-ng/helm/dialog';
import { HlmSkeleton } from '@spartan-ng/helm/skeleton';
import { getAccountSummariesResource } from '../../../api/generate/accounts';
import {
  AccountDto,
  AccountSummaryDto,
} from '../../../api/generate/api.schemas';
import { PageAction } from '../../../shared/components/page-action/page-action';
import { AccountsError } from '../components/accounts-error/accounts-error';
import { AccountCard } from './account-card/account-card';
import {
  AccountFormContext,
  AccountFormDialog,
} from './account-form-dialog/account-form-dialog';
import {
  DeleteAccountContext,
  DeleteAccountDialog,
} from './delete-account-dialog/delete-account-dialog';

@Component({
  selector: 'app-accounts-page',
  imports: [
    AccountCard,
    AccountsError,
    HlmSkeleton,
    NgIcon,
    PageAction,
    TranslocoPipe,
  ],
  providers: [provideIcons({ lucidePlus })],
  templateUrl: './accounts-page.html',
})
export class AccountsPage {
  private readonly dialogs = inject(HlmDialogService);
  private readonly transloco = inject(TranslocoService);
  private readonly list = viewChild<ElementRef<HTMLElement>>('list');

  protected readonly accounts = getAccountSummariesResource();

  /** Creates an account, or edits the given one. */
  protected openForm(account?: AccountDto): void {
    this.dialogs.open<void, AccountFormContext>(AccountFormDialog, {
      closeLabel: this.transloco.translate('common.close'),
      // A click beside the form must not lose what was typed
      closeOnOutsidePointerEvents: false,
      context: { account, saved: () => this.accounts.reload() },
    });
  }

  protected openDeletion(item: AccountSummaryDto): void {
    const dialog = this.dialogs.open<void, DeleteAccountContext>(
      DeleteAccountDialog,
      {
        role: 'alertdialog',
        closeLabel: this.transloco.translate('common.close'),
        closeOnOutsidePointerEvents: false,
        context: {
          item,
          deleted: () => {
            this.accounts.reload();
            // The button that opened the dialog disappears with its card
            dialog.closed$.subscribe(() => this.list()?.nativeElement.focus());
          },
        },
      }
    );
  }
}
