import { NgTemplateOutlet } from '@angular/common';
import { Component, inject } from '@angular/core';
import { PageTitleStrategy } from '../../core/page-title/page-title.strategy';
import { PageActionOutlet } from '../../shared/components/page-action/page-action-outlet';
import { ThemeSwitcher } from '../../shared/components/theme-switcher/theme-switcher';

/** Title of the page, its main action if it has one, and the theme button. */
@Component({
  selector: 'app-page-header',
  imports: [NgTemplateOutlet, ThemeSwitcher],
  templateUrl: './page-header.html',
})
export class PageHeader {
  protected readonly title = inject(PageTitleStrategy).current;
  protected readonly action = inject(PageActionOutlet).current;
}
