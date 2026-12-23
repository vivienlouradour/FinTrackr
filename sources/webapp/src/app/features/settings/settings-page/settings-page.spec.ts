import { ApplicationInitStatus } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { provideI18n } from '../../../core/i18n/i18n.providers';
import { settingsRoutes } from '../settings.routes';

describe('SettingsPage', () => {
  it('should list the sections and show the selected one', async () => {
    TestBed.configureTestingModule({
      providers: [provideI18n('fr'), provideRouter(settingsRoutes)],
    });
    await TestBed.inject(ApplicationInitStatus).donePromise;

    const harness = await RouterTestingHarness.create('/accounts');
    await harness.fixture.whenStable();
    const element = harness.routeNativeElement!;

    const links = [...element.querySelectorAll('nav a')];
    expect(links.map(link => link.textContent.trim())).toEqual(['Comptes']);
    expect(links[0].getAttribute('aria-current')).toBe('page');
    expect(element.querySelector('h2')?.textContent.trim()).toBe('Comptes');
  });
});
