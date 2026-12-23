import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { TranslocoPipe } from '@jsverse/transloco';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { mainItems, navigationIcons, settingsItem } from './navigation';

/** Phone menu. */
@Component({
  selector: 'app-bottom-navigation',
  imports: [NgIcon, RouterLink, RouterLinkActive, TranslocoPipe],
  providers: [provideIcons(navigationIcons)],
  template: `
    <nav
      class="bg-sidebar border-t pb-[env(safe-area-inset-bottom)]"
      [attr.aria-label]="'layout.navigation' | transloco">
      <ul class="flex">
        @for (item of items; track item.path) {
          <li class="flex-1">
            <a
              class="text-sidebar-foreground aria-[current=page]:text-sidebar-accent-foreground focus-visible:ring-ring flex h-16 flex-col items-center justify-center gap-1 text-xs font-medium outline-none focus-visible:ring-2 focus-visible:ring-inset"
              routerLinkActive
              ariaCurrentWhenActive="page"
              [routerLink]="item.path"
              [routerLinkActiveOptions]="{ exact: item.path === '/' }">
              <ng-icon class="text-xl" [name]="item.icon" />
              {{ item.label | transloco }}
            </a>
          </li>
        }
      </ul>
    </nav>
  `,
})
export class BottomNavigation {
  protected readonly items = [...mainItems, settingsItem];
}
