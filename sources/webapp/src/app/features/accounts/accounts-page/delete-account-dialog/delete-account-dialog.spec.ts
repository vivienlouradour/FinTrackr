import {
  HttpTestingController,
  provideHttpClientTesting,
} from '@angular/common/http/testing';
import { ApplicationInitStatus, ApplicationRef } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { HlmDialogService } from '@spartan-ng/helm/dialog';
import { provideI18n } from '../../../../core/i18n/i18n.providers';
import { DeleteAccountDialog } from './delete-account-dialog';

describe('DeleteAccountDialog', () => {
  async function setup(transactionCount: number) {
    TestBed.configureTestingModule({
      providers: [provideI18n('fr'), provideHttpClientTesting()],
    });
    await TestBed.inject(ApplicationInitStatus).donePromise;

    const http = TestBed.inject(HttpTestingController);
    const stable = () => TestBed.inject(ApplicationRef).whenStable();
    const deleted = vi.fn();
    TestBed.inject(HlmDialogService).open(DeleteAccountDialog, {
      role: 'alertdialog',
      context: {
        item: {
          account: {
            id: '1',
            name: 'My  Ledger',
            type: 'Crypto',
            currency: 'EUR',
            description: null,
          },
          summary: { transactionCount, assetCount: 1 },
        },
        deleted,
      },
    });
    await stable();

    const dialog = () => document.querySelector('[role=alertdialog]');
    const input = () => dialog()!.querySelector('input');
    const submit = () =>
      dialog()!.querySelector<HTMLButtonElement>('[type=submit]')!;
    const type = async (value: string) => {
      input()!.value = value;
      input()!.dispatchEvent(new Event('input'));
      await stable();
    };
    return { http, stable, deleted, dialog, input, submit, type };
  }

  it('should require the name when transactions are deleted too', async () => {
    const { http, deleted, dialog, submit, type } = await setup(12);
    expect(dialog()!.textContent).toContain(
      'Les 12 transactions de ce compte seront aussi supprimées.'
    );
    expect(submit().disabled).toBe(true);

    await type('my ledger');
    expect(submit().disabled).toBe(true);

    // The browser shows the two spaces of the name as one
    await type('My Ledger');
    expect(submit().disabled).toBe(false);

    submit().click();
    http.expectOne({ method: 'DELETE', url: '/api/accounts/1' }).flush(null);

    await vi.waitFor(() => expect(dialog()).toBeNull());
    expect(deleted).toHaveBeenCalledOnce();
  });

  it('should not require the name of an empty account', async () => {
    const { input, submit } = await setup(0);

    expect(input()).toBeNull();
    expect(submit().disabled).toBe(false);
  });

  it('should stay open with a message on error', async () => {
    const { http, deleted, dialog, submit } = await setup(0);

    submit().click();
    http
      .expectOne('/api/accounts/1')
      .flush(null, { status: 500, statusText: 'Error' });

    await vi.waitFor(() =>
      expect(dialog()!.querySelector('[role=alert]')?.textContent).toContain(
        'Le compte n’a pas pu être supprimé.'
      )
    );
    expect(submit().disabled).toBe(false);
    expect(deleted).not.toHaveBeenCalled();
  });
});
