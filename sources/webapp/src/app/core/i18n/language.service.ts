import { DOCUMENT } from '@angular/common';
import { inject, Service } from '@angular/core';
import { TranslocoService } from '@jsverse/transloco';
import { Language, saveLanguage } from './language';

@Service()
export class LanguageService {
  private readonly document = inject(DOCUMENT);
  private readonly transloco = inject(TranslocoService);

  get current(): string {
    return this.transloco.getActiveLang();
  }

  /** Reloads the page, because `LOCALE_ID` cannot change while it runs. */
  change(language: Language): void {
    saveLanguage(language);
    this.document.location.reload();
  }
}
