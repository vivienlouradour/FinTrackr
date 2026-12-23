import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { TranslocoPipe } from '@jsverse/transloco';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { HlmCard } from '@spartan-ng/helm/card';
import { HlmSidebarImports } from '@spartan-ng/helm/sidebar';
import { settingsIcons, settingsSections } from '../sections/settings-sections';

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
  templateUrl: './settings-page.html',
})
export class SettingsPage {
  protected readonly sections = settingsSections;
}
