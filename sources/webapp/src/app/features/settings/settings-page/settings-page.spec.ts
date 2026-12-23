import { ApplicationInitStatus } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { provideI18n } from '../../../core/i18n/i18n.providers';
import { settingsRoutes } from '../settings.routes';

describe('SettingsPage', () => {
  async function open(url: string) {
    TestBed.configureTestingModule({
      providers: [provideI18n('fr'), provideRouter(settingsRoutes)],
    });
    await TestBed.inject(ApplicationInitStatus).donePromise;

    const harness = await RouterTestingHarness.create(url);
    await harness.fixture.whenStable();
    return harness.routeNativeElement!;
  }

  it('should list the sections and show the selected one', async () => {
    const element = await open('/accounts');

    const links = [...element.querySelectorAll('nav a')];
    expect(links.map(link => link.textContent.trim())).toEqual([
      'Comptes',
      'Apparence',
    ]);
    expect(links[0].getAttribute('aria-current')).toBe('page');
    expect(element.querySelector('h2')?.textContent.trim()).toBe('Comptes');
  });

  it('should show the theme and the language in the appearance', async () => {
    const element = await open('/appearance');

    expect(element.querySelector('h2')?.textContent.trim()).toBe('Apparence');
    const groups = [...element.querySelectorAll('hlm-toggle-group')];
    expect(groups.map(group => group.getAttribute('aria-label'))).toEqual([
      'Thème',
      'Langue',
    ]);
  });
});
