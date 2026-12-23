import { Type } from '@angular/core';
import { lucidePalette, lucideWallet } from '@ng-icons/lucide';

export interface SettingsSection {
  path: string;
  /** Translation key. */
  title: string;
  icon: keyof typeof settingsIcons;
  /** Loads the component that shows its settings inside `app-settings-section-card`. */
  loadComponent: () => Promise<Type<unknown>>;
}

export const settingsIcons = { lucidePalette, lucideWallet };

/** The first section is the one shown by default. */
export const settingsSections: SettingsSection[] = [
  {
    path: 'accounts',
    title: 'settings.accounts.title',
    icon: 'lucideWallet',
    loadComponent: () =>
      import('./accounts-settings/accounts-settings').then(
        m => m.AccountsSettings
      ),
  },
  {
    path: 'appearance',
    title: 'settings.appearance.title',
    icon: 'lucidePalette',
    loadComponent: () =>
      import('./appearance-settings/appearance-settings').then(
        m => m.AppearanceSettings
      ),
  },
];
