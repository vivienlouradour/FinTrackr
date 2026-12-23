import { Component, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { HlmSidebarService, HlmSidebarWrapper } from '@spartan-ng/helm/sidebar';
import { BottomNavigation } from './bottom-navigation/bottom-navigation';
import { PageHeader } from './page-header/page-header';
import { Sidebar } from './sidebar/sidebar';

/** Menu and header shared by every page, around the page content. */
@Component({
  selector: 'app-layout',
  imports: [
    BottomNavigation,
    HlmSidebarWrapper,
    PageHeader,
    RouterOutlet,
    Sidebar,
  ],
  templateUrl: './layout.html',
})
export class Layout {
  protected readonly isPhone = inject(HlmSidebarService).isMobile;
}
