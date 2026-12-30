import { Routes } from '@angular/router';
import { AccountPage } from './account-page/account-page';
import { AccountsPage } from './accounts-page/accounts-page';

export const accountsRoutes: Routes = [
  { path: '', component: AccountsPage },
  { path: ':id', component: AccountPage, title: 'accounts.detail.title' },
];
