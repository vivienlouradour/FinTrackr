import {
  HttpTestingController,
  provideHttpClientTesting,
} from '@angular/common/http/testing';
import { ApplicationInitStatus } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AccountSummaryDto } from '../../../api/generate/api.schemas';
import { provideI18n } from '../../../core/i18n/i18n.providers';
import { AccountsPage } from './accounts-page';

function account(
  name: string,
  transactionCount: number,
  assetCount: number
): AccountSummaryDto {
  return {
    account: {
      id: name,
      name,
      type: 'Crypto',
      currency: 'EUR',
      description: null,
    },
    summary: { transactionCount, assetCount },
  };
}

describe('AccountsPage', () => {
  async function setup() {
    TestBed.configureTestingModule({
      providers: [
        provideI18n('fr'),
        provideHttpClientTesting(),
        provideRouter([]),
      ],
    });
    await TestBed.inject(ApplicationInitStatus).donePromise;

    const http = TestBed.inject(HttpTestingController);
    const fixture = TestBed.createComponent(AccountsPage);
    const element = fixture.nativeElement as HTMLElement;
    fixture.detectChanges();

    const nextRequest = () => {
      TestBed.tick();
      return http.expectOne('/api/accounts/summaries');
    };
    const respond = async (accounts: AccountSummaryDto[]) => {
      nextRequest().flush(accounts);
      await fixture.whenStable();
    };
    const cards = () => [...element.querySelectorAll('app-account-card')];
    return { http, fixture, element, nextRequest, respond, cards };
  }

  it('should show the accounts with their summary', async () => {
    const { element, respond, cards } = await setup();
    expect(element.querySelector('[role=status]')).not.toBeNull();

    await respond([
      account('Empty', 0, 0),
      account('Ledger', 1, 1),
      account('Binance', 1234, 3),
    ]);

    expect(element.querySelector('[role=status]')).toBeNull();
    expect(cards().map(card => card.querySelector('a')?.textContent)).toEqual([
      expect.stringContaining('Empty'),
      expect.stringContaining('Ledger'),
      expect.stringContaining('Binance'),
    ]);
    const summaries = cards().map(card =>
      card
        .querySelector('app-account-summary')
        ?.textContent.trim()
        .replace(/\s/g, ' ')
    );
    expect(summaries).toEqual([
      'Aucune transaction',
      '1 transaction sur 1 position',
      '1 234 transactions sur 3 positions',
    ]);
    expect(cards()[1].querySelector('a')?.getAttribute('href')).toBe('/Ledger');
  });

  it('should only show the add button without any account', async () => {
    const { element, respond, cards } = await setup();
    await respond([]);

    expect(cards()).toEqual([]);
    expect(element.querySelector('li button')?.textContent.trim()).toBe(
      'Ajouter un compte'
    );
  });

  it('should show an error and try again', async () => {
    const { fixture, element, nextRequest, respond, cards } = await setup();
    nextRequest().flush(null, { status: 500, statusText: 'Error' });
    await fixture.whenStable();

    const error = element.querySelector('[role=alert]')!;
    expect(error.textContent).toContain('Impossible de charger les comptes');

    error.querySelector('button')!.click();
    await respond([account('Ledger', 1, 1)]);

    expect(element.querySelector('[role=alert]')).toBeNull();
    expect(cards().length).toBe(1);
  });

  it('should reload the accounts after a deletion', async () => {
    const { http, fixture, element, respond, cards } = await setup();
    await respond([account('Ledger', 0, 0)]);

    element
      .querySelector<HTMLButtonElement>(
        'button[aria-label="Supprimer le compte Ledger"]'
      )!
      .click();
    await fixture.whenStable();
    document
      .querySelector<HTMLButtonElement>('[role=alertdialog] [type=submit]')!
      .click();
    http
      .expectOne({ method: 'DELETE', url: '/api/accounts/Ledger' })
      .flush(null);
    await Promise.resolve();
    await respond([]);

    expect(cards()).toEqual([]);
  });
});
