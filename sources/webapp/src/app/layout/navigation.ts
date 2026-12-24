import {
  lucideLandmark,
  lucideLayoutDashboard,
  lucideSettings2,
} from '@ng-icons/lucide';

export interface NavigationItem {
  path: string;
  /** Translation key. */
  label: string;
  icon: keyof typeof navigationIcons;
}

export const navigationIcons = {
  lucideLandmark,
  lucideLayoutDashboard,
  lucideSettings2,
};

export const mainItems: NavigationItem[] = [
  { path: '/', label: 'dashboard.title', icon: 'lucideLayoutDashboard' },
  { path: '/accounts', label: 'accounts.title', icon: 'lucideLandmark' },
];

export const settingsItem: NavigationItem = {
  path: '/settings',
  label: 'settings.title',
  icon: 'lucideSettings2',
};
