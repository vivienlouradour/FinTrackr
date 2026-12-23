import { DOCUMENT, registerLocaleData } from '@angular/common';
import localeEnGb from '@angular/common/locales/en-GB';
import localeFr from '@angular/common/locales/fr';
import {
  EnvironmentProviders,
  inject,
  isDevMode,
  LOCALE_ID,
  makeEnvironmentProviders,
  provideAppInitializer,
  Service,
} from '@angular/core';
import {
  provideTransloco,
  TranslocoLoader,
  TranslocoService,
} from '@jsverse/transloco';
import { firstValueFrom } from 'rxjs';
import type fr from '../../../i18n/fr.json';
import { detectLanguage, Language, languages, localeOf } from './language';

/** Bundled rather than fetched, so that a new release never uses old texts. */
const translations: Record<Language, () => Promise<{ default: typeof fr }>> = {
  fr: () => import('../../../i18n/fr.json'),
  en: () => import('../../../i18n/en.json'),
};

@Service()
class BundledTranslationLoader implements TranslocoLoader {
  async getTranslation(language: string) {
    return (await translations[language as Language]()).default;
  }
}

/**
 * Sets the texts and the date and number formats for one language. Both are
 * fixed at startup: changing the language reloads the page.
 */
export function provideI18n(
  language: Language = detectLanguage()
): EnvironmentProviders {
  registerLocaleData(localeFr);
  registerLocaleData(localeEnGb);

  return makeEnvironmentProviders([
    { provide: LOCALE_ID, useValue: localeOf(language) },
    provideTransloco({
      config: {
        availableLangs: languages.map(({ code }) => code),
        defaultLang: language,
        prodMode: !isDevMode(),
      },
      loader: BundledTranslationLoader,
    }),
    provideAppInitializer(async () => {
      inject(DOCUMENT).documentElement.lang = language;
      await firstValueFrom(inject(TranslocoService).load(language));
    }),
  ]);
}
