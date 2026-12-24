import { ApplicationInitStatus } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { App } from './app';
import { appConfig } from './app.config';
import { provideI18n } from './core/i18n/i18n.providers';

describe('App', () => {
  const clearSidebarCookie = () =>
    (document.cookie = 'sidebar_state=; path=/; max-age=0');

  async function open(url: string) {
    TestBed.configureTestingModule({
      providers: [appConfig.providers, provideI18n('fr')],
    });
    await TestBed.inject(ApplicationInitStatus).donePromise;

    const fixture = TestBed.createComponent(App);
    const router = TestBed.inject(Router);
    await router.navigateByUrl(url);
    await fixture.whenStable();

    const element = fixture.nativeElement as HTMLElement;
    const sidebar = element.querySelector('hlm-sidebar')!;
    return {
      router,
      sidebar,
      title: element.querySelector('h1')?.textContent,
      activePages: [...sidebar.querySelectorAll('a[aria-current=page]')].map(
        link => link.textContent.trim()
      ),
      toggleSidebar: async () => {
        sidebar.querySelector('button')!.click();
        await fixture.whenStable();
      },
    };
  }

  beforeEach(clearSidebarCookie);
  afterEach(clearSidebarCookie);

  it('should open the dashboard by default', async () => {
    const { title, activePages } = await open('/');

    expect(title).toBe('Tableau de bord');
    expect(activePages).toEqual(['Tableau de bord']);
    expect(document.title).toBe('Tableau de bord · FinTrackr');
  });

  it('should open the first section of the settings', async () => {
    const { router, title, activePages } = await open('/settings');

    expect(router.url).toBe('/settings/appearance');
    expect(title).toBe('Paramètres');
    expect(activePages).toEqual(['Paramètres']);
  });

  it.each(['/unknown', '/settings/unknown'])(
    'should redirect %s to the dashboard',
    async url => {
      const { router } = await open(url);

      expect(router.url).toBe('/');
    }
  );

  it('should start with a collapsed sidebar and remember its state', async () => {
    const { sidebar, toggleSidebar } = await open('/');
    expect(sidebar.getAttribute('data-state')).toBe('collapsed');

    await toggleSidebar();
    expect(sidebar.getAttribute('data-state')).toBe('expanded');

    TestBed.resetTestingModule();
    const reopened = await open('/');
    expect(reopened.sidebar.getAttribute('data-state')).toBe('expanded');

    await reopened.toggleSidebar();
    expect(reopened.sidebar.getAttribute('data-state')).toBe('collapsed');
  });
});
