import { ApplicationInitStatus } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideI18n } from '../../../../../core/i18n/i18n.providers';
import { ThemeService } from '../../../../../core/theme/theme.service';
import { ThemeSelector } from './theme-selector';

describe('ThemeSelector', () => {
  async function setup() {
    localStorage.setItem('theme', 'light');
    TestBed.configureTestingModule({ providers: [provideI18n('fr')] });
    await TestBed.inject(ApplicationInitStatus).donePromise;

    const theme = TestBed.inject(ThemeService);
    const fixture = TestBed.createComponent(ThemeSelector);
    await fixture.whenStable();

    const element = fixture.nativeElement as HTMLElement;
    const [light, dark] = element.querySelectorAll('button');
    const pressed = () =>
      [light, dark].map(button => button.getAttribute('aria-pressed'));
    return { theme, fixture, light, dark, pressed };
  }

  beforeEach(() => localStorage.clear());

  afterEach(() => {
    localStorage.clear();
    document.documentElement.classList.remove('dark');
  });

  it('should show the current theme as selected', async () => {
    const { light, dark, pressed } = await setup();

    expect(light.textContent.trim()).toBe('Clair');
    expect(dark.textContent.trim()).toBe('Sombre');
    expect(pressed()).toEqual(['true', 'false']);
  });

  it('should change the theme', async () => {
    const { theme, fixture, dark, pressed } = await setup();

    dark.click();
    await fixture.whenStable();

    expect(theme.current()).toBe('dark');
    expect(pressed()).toEqual(['false', 'true']);
  });

  it('should keep the theme when the selected one is clicked', async () => {
    const { theme, fixture, light, pressed } = await setup();

    light.click();
    await fixture.whenStable();

    expect(theme.current()).toBe('light');
    expect(pressed()).toEqual(['true', 'false']);
  });

  it('should follow a change made with the header button', async () => {
    const { theme, fixture, pressed } = await setup();

    theme.toggle();
    await fixture.whenStable();

    expect(pressed()).toEqual(['false', 'true']);
  });
});
