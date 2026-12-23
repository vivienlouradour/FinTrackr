import { Component, inject } from '@angular/core';
import { TranslocoPipe } from '@jsverse/transloco';
import { HlmToggleGroupImports } from '@spartan-ng/helm/toggle-group';
import { isLanguage, languages } from '../../../../../core/i18n/language';
import { LanguageService } from '../../../../../core/i18n/language.service';

@Component({
  selector: 'app-language-switcher',
  imports: [HlmToggleGroupImports, TranslocoPipe],
  templateUrl: './language-switcher.html',
})
export class LanguageSwitcher {
  private readonly languageService = inject(LanguageService);

  protected readonly languages = languages;
  protected readonly current = this.languageService.current;

  protected change(value: unknown): void {
    if (isLanguage(value) && value !== this.current) {
      this.languageService.change(value);
    }
  }
}
