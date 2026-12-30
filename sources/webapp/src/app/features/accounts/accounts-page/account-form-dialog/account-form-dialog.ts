import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import {
  form,
  FormField,
  FormRoot,
  maxLength,
  TreeValidationResult,
  validate,
} from '@angular/forms/signals';
import { TranslocoPipe, TranslocoService } from '@jsverse/transloco';
import { BrnDialogRef, injectBrnDialogContext } from '@spartan-ng/brain/dialog';
import { HlmButton } from '@spartan-ng/helm/button';
import { HlmDialogImports } from '@spartan-ng/helm/dialog';
import { HlmFieldImports } from '@spartan-ng/helm/field';
import { HlmInput } from '@spartan-ng/helm/input';
import { HlmSelectImports } from '@spartan-ng/helm/select';
import { HlmSpinner } from '@spartan-ng/helm/spinner';
import { HlmTextarea } from '@spartan-ng/helm/textarea';
import { firstValueFrom } from 'rxjs';
import { AccountsService } from '../../../../api/generate/accounts';
import {
  AccountDto,
  AccountType,
  Currency,
} from '../../../../api/generate/api.schemas';

export interface AccountFormContext {
  /** The account to edit, or none to create one. */
  account?: AccountDto;
  /** Called once the API has saved the account, even if the dialog was closed. */
  saved: () => void;
}

/** Form that creates or edits an account. */
@Component({
  selector: 'app-account-form-dialog',
  imports: [
    FormField,
    FormRoot,
    HlmButton,
    HlmDialogImports,
    HlmFieldImports,
    HlmInput,
    HlmSelectImports,
    HlmSpinner,
    HlmTextarea,
    TranslocoPipe,
  ],
  templateUrl: './account-form-dialog.html',
})
export class AccountFormDialog {
  private readonly accounts = inject(AccountsService);
  private readonly dialog = inject(BrnDialogRef);
  private readonly transloco = inject(TranslocoService);
  private readonly context = injectBrnDialogContext<AccountFormContext>();

  protected readonly account = this.context.account;
  protected readonly types = Object.values(AccountType);
  protected readonly currencies = Object.values(Currency);

  private readonly model = signal({
    name: this.account?.name ?? '',
    type: this.account?.type ?? AccountType.Crypto,
    currency: this.account?.currency ?? Currency.EUR,
    description: this.account?.description ?? '',
  });

  protected readonly form = form(
    this.model,
    path => {
      validate(path.name, ({ value }) =>
        value().trim() ? undefined : { kind: 'required' }
      );
      maxLength(path.name, 100);
      maxLength(path.description, 1000);
    },
    {
      submission: {
        action: () => this.save(),
        onInvalid: field =>
          field().errorSummary()[0]?.fieldTree().focusBoundControl(),
      },
    }
  );

  protected readonly typeLabel = (type: AccountType) =>
    this.transloco.translate(`accounts.type.${type}`);

  protected readonly currencyLabel = (currency: Currency) =>
    this.transloco.translate(`accounts.currency.${currency}`);

  private async save(): Promise<TreeValidationResult> {
    const { name, description, ...values } = this.model();
    const request = {
      ...values,
      name: name.trim(),
      description: description.trim() || null,
    };

    try {
      await firstValueFrom(
        this.account
          ? this.accounts.updateAccount(this.account.id, request)
          : this.accounts.createAccount(request)
      );
    } catch (error) {
      return error instanceof HttpErrorResponse && error.status === 409
        ? { kind: 'nameTaken', fieldTree: this.form.name }
        : { kind: 'saveFailed' };
    }

    this.context.saved();
    this.dialog.close();
    return undefined;
  }
}
