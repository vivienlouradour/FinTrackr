import { Component } from '@angular/core';
import { TranslocoPipe } from '@jsverse/transloco';
import { HlmFieldImports } from '@spartan-ng/helm/field';
import { SettingsSectionCard } from '../../components/settings-section-card/settings-section-card';
import { LanguageSwitcher } from './language-switcher/language-switcher';
import { ThemeSelector } from './theme-selector/theme-selector';

@Component({
  selector: 'app-appearance-settings',
  imports: [
    HlmFieldImports,
    LanguageSwitcher,
    SettingsSectionCard,
    ThemeSelector,
    TranslocoPipe,
  ],
  templateUrl: './appearance-settings.html',
})
export class AppearanceSettings {}
