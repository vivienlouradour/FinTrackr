export const languages = [
  { code: 'fr', label: 'Français', locale: 'fr' },
  { code: 'en', label: 'English', locale: 'en-GB' },
] as const;

export type Language = (typeof languages)[number]['code'];

const storageKey = 'language';
const defaultLanguage: Language = 'fr';

export function isLanguage(value: unknown): value is Language {
  return languages.some(language => language.code === value);
}

/** The saved choice, else the first supported browser language, else French. */
export function detectLanguage(): Language {
  const saved = readSavedLanguage();
  if (isLanguage(saved)) {
    return saved;
  }

  return (
    navigator.languages
      .map(tag => tag.split('-')[0].toLowerCase())
      .find(isLanguage) ?? defaultLanguage
  );
}

export function saveLanguage(language: Language): void {
  localStorage.setItem(storageKey, language);
}

export function localeOf(language: Language): string {
  return languages.find(({ code }) => code === language)!.locale;
}

function readSavedLanguage(): string | null {
  try {
    return localStorage.getItem(storageKey);
  } catch {
    // Storage can be blocked by the browser: the app must still start.
    return null;
  }
}
