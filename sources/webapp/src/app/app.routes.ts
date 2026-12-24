import { Routes } from '@angular/router';

/** Each `title` is a translation key: see `PageTitleStrategy`. */
export const routes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    title: 'dashboard.title',
    loadComponent: () =>
      import('./features/dashboard/dashboard-page/dashboard-page').then(
        m => m.DashboardPage
      ),
  },
  {
    path: 'accounts',
    title: 'accounts.title',
    loadChildren: () =>
      import('./features/accounts/accounts.routes').then(m => m.accountsRoutes),
  },
  {
    path: 'settings',
    title: 'settings.title',
    loadChildren: () =>
      import('./features/settings/settings.routes').then(m => m.settingsRoutes),
  },
  { path: '**', redirectTo: '' },
];
