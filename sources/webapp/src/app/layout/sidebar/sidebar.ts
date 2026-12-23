import { NgTemplateOutlet } from '@angular/common';
import { Component, computed, inject } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { TranslocoPipe } from '@jsverse/transloco';
import { NgIcon, provideIcons } from '@ng-icons/core';
import {
  lucideChartCandlestick,
  lucideChevronLeft,
  lucideChevronRight,
} from '@ng-icons/lucide';
import { HlmSidebarImports, HlmSidebarService } from '@spartan-ng/helm/sidebar';
import { mainItems, navigationIcons, settingsItem } from '../navigation';

/** Desktop menu, collapsed to icons by default. */
@Component({
  selector: 'app-sidebar',
  imports: [
    HlmSidebarImports,
    NgIcon,
    NgTemplateOutlet,
    RouterLink,
    RouterLinkActive,
    TranslocoPipe,
  ],
  providers: [
    provideIcons({
      ...navigationIcons,
      lucideChartCandlestick,
      lucideChevronLeft,
      lucideChevronRight,
    }),
  ],
  templateUrl: './sidebar.html',
})
export class Sidebar {
  protected readonly sidebar = inject(HlmSidebarService);
  protected readonly mainItems = mainItems;
  protected readonly settingsItem = settingsItem;
  protected readonly isOpen = this.sidebar.open;
  protected readonly toggleLabel = computed(() =>
    this.isOpen() ? 'layout.collapse' : 'layout.expand'
  );
}
