import { Type } from '@angular/core';
import { lucideWallet } from '@ng-icons/lucide';
import { AccountsSettings } from './accounts-settings/accounts-settings';

export interface SettingsSection {
  path: string;
  /** Translation key. */
  title: string;
  icon: keyof typeof settingsIcons;
  /** Shows its settings inside `app-settings-section-card`. */
  component: Type<unknown>;
}

export const settingsIcons = { lucideWallet };

/** The first section is the one shown by default. */
export const settingsSections: SettingsSection[] = [
  {
    path: 'accounts',
    title: 'settings.accounts.title',
    icon: 'lucideWallet',
    component: AccountsSettings,
  },
];
