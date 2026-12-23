import { Component, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { HlmSidebarService, HlmSidebarWrapper } from '@spartan-ng/helm/sidebar';
import { BottomNavigation } from './bottom-navigation';
import { PageHeader } from './page-header';
import { Sidebar } from './sidebar';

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
  template: `
    <div hlmSidebarWrapper>
      @if (!isPhone()) {
        <app-sidebar />
      }
      <div class="flex min-w-0 flex-1 flex-col">
        <app-page-header class="sticky top-0 z-10" />
        <main class="mx-auto w-full max-w-7xl flex-1 p-4 md:p-6">
          <router-outlet />
        </main>
        <app-bottom-navigation class="sticky bottom-0 z-10 md:hidden" />
      </div>
    </div>
  `,
})
export class Layout {
  protected readonly isPhone = inject(HlmSidebarService).isMobile;
}
