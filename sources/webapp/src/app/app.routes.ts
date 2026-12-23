import { Routes } from '@angular/router';

/** Each `title` is a translation key: see `PageTitleStrategy`. */
export const routes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    title: 'dashboard.title',
    loadComponent: () =>
      import('./feature/dashboard/dashboard-page').then(m => m.DashboardPage),
  },
  {
    path: 'settings',
    title: 'settings.title',
    loadChildren: () =>
      import('./feature/settings/settings.routes').then(m => m.settingsRoutes),
  },
  { path: '**', redirectTo: '' },
];
