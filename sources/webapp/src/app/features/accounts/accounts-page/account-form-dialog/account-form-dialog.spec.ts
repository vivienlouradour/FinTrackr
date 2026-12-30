import {
  HttpTestingController,
  provideHttpClientTesting,
} from '@angular/common/http/testing';
import { ApplicationInitStatus, ApplicationRef } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { HlmDialogService } from '@spartan-ng/helm/dialog';
import { AccountDto } from '../../../../api/generate/api.schemas';
import { provideI18n } from '../../../../core/i18n/i18n.providers';
import { AccountFormDialog } from './account-form-dialog';

const ledger: AccountDto = {
  id: '1',
  name: 'Ledger',
  type: 'Crypto',
  currency: 'EUR',
  description: 'Cold wallet',
};

describe('AccountFormDialog', () => {
  async function setup(account?: AccountDto) {
    TestBed.configureTestingModule({
      providers: [provideI18n('fr'), provideHttpClientTesting()],
    });
    await TestBed.inject(ApplicationInitStatus).donePromise;

    const http = TestBed.inject(HttpTestingController);
    const stable = () => TestBed.inject(ApplicationRef).whenStable();
    const saved = vi.fn();
    TestBed.inject(HlmDialogService).open(AccountFormDialog, {
      context: { account, saved },
    });
    await stable();

    const dialog = () => document.querySelector('[role=dialog]');
    const field = (id: string) =>
      dialog()!.querySelector<HTMLInputElement>(`#account-${id}`)!;
    const type = (id: string, value: string) => {
      field(id).value = value;
      field(id).dispatchEvent(new Event('input'));
    };
    const submit = async () => {
      dialog()!.querySelector<HTMLButtonElement>('[type=submit]')!.click();
      await stable();
    };
    const errors = () =>
      [...dialog()!.querySelectorAll('[role=alert]:not([hidden])')].map(error =>
        error.textContent.trim()
      );
    return { http, stable, saved, dialog, field, type, submit, errors };
  }

  /** Lets the submission handle the response, which it awaits. */
  const settle = () => new Promise(resolve => setTimeout(resolve));

  it('should create an account', async () => {
    const { http, stable, saved, dialog, type, submit } = await setup();
    expect(dialog()!.querySelector('h2')?.textContent.trim()).toBe(
      'Nouveau compte'
    );

    type('name', ' Ledger ');
    await submit();

    const request = http.expectOne({ method: 'POST', url: '/api/accounts' });
    expect(request.request.body).toEqual({
      name: 'Ledger',
      type: 'Crypto',
      currency: 'EUR',
      description: null,
    });
    request.flush(ledger);
    await settle();
    await stable();

    expect(saved).toHaveBeenCalledOnce();
    await vi.waitFor(() => expect(dialog()).toBeNull());
  });

  it('should edit an account from its current values', async () => {
    const { http, field, type, submit } = await setup(ledger);
    expect(field('name').value).toBe('Ledger');
    expect(field('description').value).toBe('Cold wallet');

    type('description', 'Safe');
    await submit();

    const request = http.expectOne({ method: 'PUT', url: '/api/accounts/1' });
    expect(request.request.body).toEqual({
      name: 'Ledger',
      type: 'Crypto',
      currency: 'EUR',
      description: 'Safe',
    });
  });

  it('should require a name', async () => {
    const { http, type, submit, errors } = await setup();
    expect(errors()).toEqual([]);

    type('name', '   ');
    await submit();

    http.expectNone('/api/accounts');
    expect(errors()).toEqual(['Saisissez un nom.']);
  });

  it.each([
    [409, 'Un autre compte porte déjà ce nom.'],
    [500, 'Le compte n’a pas pu être enregistré. Réessayez.'],
  ])('should stay open with a message on error %i', async (status, message) => {
    const { http, stable, saved, field, type, submit, errors } = await setup();
    type('name', 'Ledger');
    await submit();

    http
      .expectOne('/api/accounts')
      .flush(null, { status, statusText: 'Error' });
    await settle();
    await stable();

    expect(errors()).toEqual([message]);
    expect(field('name').value).toBe('Ledger');
    expect(saved).not.toHaveBeenCalled();
  });
});
