import { Routes } from '@angular/router';

/** Each `title` is a translation key: see `PageTitleStrategy`. */
export const routes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    title: 'dashboard.title',
    loadComponent: () =>
      import('./dashboard/dashboard-page').then(m => m.DashboardPage),
  },
  {
    path: 'settings',
    title: 'settings.title',
    loadChildren: () =>
      import('./settings/settings.routes').then(m => m.settingsRoutes),
  },
  { path: '**', redirectTo: '' },
];
