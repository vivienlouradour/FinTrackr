import { Component, inject } from '@angular/core';
import { PageTitleStrategy } from '../core/page-title/page-title.strategy';
import { LanguageSwitcher } from '../shared/components/language-switcher/language-switcher';
import { ThemeSwitcher } from '../shared/components/theme-switcher/theme-switcher';

@Component({
  selector: 'app-page-header',
  imports: [LanguageSwitcher, ThemeSwitcher],
  template: `
    <header
      class="bg-background/70 flex h-16 items-center gap-3 border-b px-4 backdrop-blur-md md:px-6">
      <h1 class="flex-1 truncate text-lg font-bold">{{ title() }}</h1>
      <app-language-switcher />
      <app-theme-switcher />
    </header>
  `,
})
export class PageHeader {
  protected readonly title = inject(PageTitleStrategy).current;
}
