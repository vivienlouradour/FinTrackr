import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { TranslocoPipe } from '@jsverse/transloco';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { HlmCard } from '@spartan-ng/helm/card';
import { HlmSidebarImports } from '@spartan-ng/helm/sidebar';
import { settingsIcons, settingsSections } from './settings-sections';

@Component({
  selector: 'app-settings-page',
  imports: [
    HlmCard,
    HlmSidebarImports,
    NgIcon,
    RouterLink,
    RouterLinkActive,
    RouterOutlet,
    TranslocoPipe,
  ],
  providers: [provideIcons(settingsIcons)],
  template: `
    <div class="grid items-start gap-4 md:grid-cols-[14rem_minmax(0,1fr)]">
      <nav
        hlmCard
        class="p-2"
        [attr.aria-label]="'settings.sections' | transloco">
        <ul hlmSidebarMenu>
          @for (section of sections; track section.path) {
            <li hlmSidebarMenuItem>
              <a
                hlmSidebarMenuButton
                routerLinkActive
                #active="routerLinkActive"
                ariaCurrentWhenActive="page"
                [routerLink]="section.path"
                [isActive]="active.isActive">
                <ng-icon [name]="section.icon" />
                <span>{{ section.title | transloco }}</span>
              </a>
            </li>
          }
        </ul>
      </nav>
      <div>
        <router-outlet />
      </div>
    </div>
  `,
})
export class SettingsPage {
  protected readonly sections = settingsSections;
}
