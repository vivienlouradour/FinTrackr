import { TestBed } from '@angular/core/testing';
import { ThemeService } from './theme.service';

describe('ThemeService', () => {
  function setup(systemIsDark: boolean) {
    const query = Object.assign(new EventTarget(), { matches: systemIsDark });
    vi.stubGlobal('matchMedia', () => query);
    const service = TestBed.inject(ThemeService);
    TestBed.tick();

    const changeSystem = (isDark: boolean) => {
      query.matches = isDark;
      query.dispatchEvent(new Event('change'));
      TestBed.tick();
    };
    return { service, changeSystem };
  }

  const isDark = () => document.documentElement.classList.contains('dark');

  beforeEach(() => localStorage.clear());

  afterEach(() => {
    vi.restoreAllMocks();
    vi.unstubAllGlobals();
    localStorage.clear();
    document.documentElement.classList.remove('dark');
  });

  it('should follow the system theme', () => {
    const { changeSystem } = setup(true);
    expect(isDark()).toBe(true);

    changeSystem(false);
    expect(isDark()).toBe(false);
  });

  it('should keep the chosen theme when the system one changes', () => {
    const { service, changeSystem } = setup(false);

    service.toggle();
    changeSystem(true);
    changeSystem(false);

    expect(isDark()).toBe(true);
    expect(localStorage.getItem('theme')).toBe('dark');
  });

  it('should use the saved theme before the system one', () => {
    localStorage.setItem('theme', 'light');
    setup(true);

    expect(isDark()).toBe(false);
  });

  it('should still change the theme when storage is blocked', () => {
    const block = () => {
      throw new DOMException('Blocked', 'SecurityError');
    };
    vi.spyOn(Storage.prototype, 'getItem').mockImplementation(block);
    vi.spyOn(Storage.prototype, 'setItem').mockImplementation(block);
    const { service } = setup(true);

    service.toggle();
    TestBed.tick();

    expect(isDark()).toBe(false);
  });
});
