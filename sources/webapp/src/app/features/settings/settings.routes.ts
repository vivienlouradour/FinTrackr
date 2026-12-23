import { Routes } from '@angular/router';
import { SettingsPage } from './settings-page/settings-page';
import { settingsSections } from './sections/settings-sections';

export const settingsRoutes: Routes = [
  {
    path: '',
    component: SettingsPage,
    children: [
      { path: '', pathMatch: 'full', redirectTo: settingsSections[0].path },
      ...settingsSections.map(section => ({
        path: section.path,
        loadComponent: section.loadComponent,
        data: { section },
      })),
    ],
  },
];
