import {
  computed,
  DestroyRef,
  DOCUMENT,
  effect,
  inject,
  Service,
  signal,
} from '@angular/core';

export type Theme = 'light' | 'dark';

export function isTheme(value: unknown): value is Theme {
  return value === 'light' || value === 'dark';
}

/** Also read by the script in `index.html`, which avoids a flash on load. */
const storageKey = 'theme';

/** Follows the system theme until the user chooses one. */
@Service()
export class ThemeService {
  private readonly document = inject(DOCUMENT);
  private readonly systemTheme = signal<Theme>('light');
  private readonly chosenTheme = signal(readSavedTheme());

  readonly current = computed(() => this.chosenTheme() ?? this.systemTheme());

  constructor() {
    this.followSystemTheme();
    effect(() =>
      this.document.documentElement.classList.toggle(
        'dark',
        this.current() === 'dark'
      )
    );
  }

  toggle(): void {
    this.choose(this.current() === 'dark' ? 'light' : 'dark');
  }

  choose(theme: Theme): void {
    this.chosenTheme.set(theme);
    saveTheme(theme);
  }

  private followSystemTheme(): void {
    const query = this.document.defaultView?.matchMedia?.(
      '(prefers-color-scheme: dark)'
    );
    if (!query) {
      return;
    }

    const update = () => this.systemTheme.set(query.matches ? 'dark' : 'light');
    update();
    query.addEventListener('change', update);
    inject(DestroyRef).onDestroy(() =>
      query.removeEventListener('change', update)
    );
  }
}

function readSavedTheme(): Theme | null {
  try {
    const saved = localStorage.getItem(storageKey);
    return isTheme(saved) ? saved : null;
  } catch {
    // Storage can be blocked by the browser: the app must still start.
    return null;
  }
}

function saveTheme(theme: Theme): void {
  try {
    localStorage.setItem(storageKey, theme);
  } catch {
    // The choice then lasts until the page is reloaded.
  }
}
