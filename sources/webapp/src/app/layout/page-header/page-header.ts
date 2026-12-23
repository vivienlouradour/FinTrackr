import { Component, inject } from '@angular/core';
import { PageTitleStrategy } from '../../core/page-title/page-title.strategy';
import { ThemeSwitcher } from '../../shared/components/theme-switcher/theme-switcher';

@Component({
  selector: 'app-page-header',
  imports: [ThemeSwitcher],
  templateUrl: './page-header.html',
})
export class PageHeader {
  protected readonly title = inject(PageTitleStrategy).current;
}
