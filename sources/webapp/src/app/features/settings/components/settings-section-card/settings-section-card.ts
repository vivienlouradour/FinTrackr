import { Component, inject } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { TranslocoPipe } from '@jsverse/transloco';
import { NgIcon, provideIcons } from '@ng-icons/core';
import { HlmCardImports } from '@spartan-ng/helm/card';
import {
  settingsIcons,
  type SettingsSection,
} from '../../sections/settings-sections';

/** Card of the selected section: its icon and title, then its settings. */
@Component({
  selector: 'app-settings-section-card',
  imports: [HlmCardImports, NgIcon, TranslocoPipe],
  providers: [provideIcons(settingsIcons)],
  templateUrl: './settings-section-card.html',
})
export class SettingsSectionCard {
  protected readonly section: SettingsSection =
    inject(ActivatedRoute).snapshot.data['section'];
}
