import { Component, inject } from '@angular/core';
import { TranslocoPipe } from '@jsverse/transloco';
import { HlmToggleGroupImports } from '@spartan-ng/helm/toggle-group';
import { isLanguage, languages } from '../../../core/i18n/language';
import { LanguageService } from '../../../core/i18n/language.service';

@Component({
  selector: 'app-language-switcher',
  imports: [HlmToggleGroupImports, TranslocoPipe],
  template: `
    <hlm-toggle-group
      type="single"
      variant="outline"
      [nullable]="false"
      [value]="current"
      [attr.aria-label]="'language.label' | transloco"
      (valueChange)="change($event)">
      @for (language of languages; track language.code) {
        <button
          hlmToggleGroupItem
          [value]="language.code"
          [attr.lang]="language.code"
          [attr.aria-label]="language.label">
          <span class="uppercase sm:hidden">{{ language.code }}</span>
          <span class="max-sm:hidden">{{ language.label }}</span>
        </button>
      }
    </hlm-toggle-group>
  `,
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
