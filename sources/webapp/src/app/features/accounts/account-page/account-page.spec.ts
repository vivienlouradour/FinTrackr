import {
  HttpTestingController,
  provideHttpClientTesting,
} from '@angular/common/http/testing';
import { ApplicationInitStatus } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter, withComponentInputBinding } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { provideI18n } from '../../../core/i18n/i18n.providers';
import { accountsRoutes } from '../accounts.routes';

describe('AccountPage', () => {
  async function open(url: string) {
    TestBed.configureTestingModule({
      providers: [
        provideI18n('fr'),
        provideHttpClientTesting(),
        provideRouter(accountsRoutes, withComponentInputBinding()),
      ],
    });
    await TestBed.inject(ApplicationInitStatus).donePromise;

    const harness = await RouterTestingHarness.create();
    // The page is only stable once the request below has its response
    void harness.navigateByUrl(url);
    const request = await vi.waitFor(() => {
      TestBed.tick();
      return TestBed.inject(HttpTestingController).expectOne(
        '/api/accounts/summaries'
      );
    });
    return { harness, request };
  }

  const accounts = [
    {
      account: {
        id: '1',
        name: 'Ledger',
        type: 'Crypto',
        currency: 'EUR',
        description: 'Cold wallet',
      },
      summary: { transactionCount: 2, assetCount: 1 },
    },
  ];

  it('should show the account of the URL', async () => {
    const { harness, request } = await open('/1');
    request.flush(accounts);
    await harness.fixture.whenStable();

    const element = harness.routeNativeElement!;
    expect(element.querySelector('h2')?.textContent.trim()).toBe('Ledger');
    expect(element.textContent).toContain('2 transactions sur 1 position');
    expect(element.textContent).toContain('Cold wallet');
  });

  it('should tell that the account does not exist', async () => {
    const { harness, request } = await open('/2');
    request.flush(accounts);
    await harness.fixture.whenStable();

    expect(harness.routeNativeElement!.textContent).toContain(
      'Compte introuvable'
    );
  });

  it('should show an error', async () => {
    const { harness, request } = await open('/1');
    request.flush(null, { status: 500, statusText: 'Error' });
    await harness.fixture.whenStable();

    expect(
      harness.routeNativeElement!.querySelector('[role=alert]')?.textContent
    ).toContain('Impossible de charger les comptes');
  });
});
