import { Component, inject } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { TranslocoPipe } from '@jsverse/transloco';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { HlmCardImports } from '@spartan-ng/helm/card';
import { settingsIcons, type SettingsSection } from './settings-sections';

/** Card of the selected section: its icon and title, then its settings. */
@Component({
  selector: 'app-settings-section-card',
  imports: [HlmCardImports, NgIcon, TranslocoPipe],
  providers: [provideIcons(settingsIcons)],
  template: `
    <section hlmCard aria-labelledby="settings-section-title">
      <div hlmCardHeader>
        <h2
          hlmCardTitle
          id="settings-section-title"
          class="flex items-center gap-2">
          <ng-icon class="text-lg" [name]="section.icon" />
          {{ section.title | transloco }}
        </h2>
      </div>
      <div hlmCardContent class="empty:hidden"><ng-content /></div>
    </section>
  `,
})
export class SettingsSectionCard {
  protected readonly section: SettingsSection =
    inject(ActivatedRoute).snapshot.data['section'];
}
