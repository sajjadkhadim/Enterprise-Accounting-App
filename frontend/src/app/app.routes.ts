
import { Routes } from '@angular/router';

import { MainLayoutComponent } from './core/layout/main-layout.component';
import { DashboardComponent } from './features/dashboard/dashboard.component';
import { LoginComponent } from './features/auth/login.component';
import { CompaniesComponent } from './features/companies/companies.component';
import { AccountingBooksComponent } from './features/accounting-books/accounting-books.component';
import { ChartOfAccountsComponent } from './features/chart-of-accounts/chart-of-accounts.component';
import { PlaceholderPageComponent } from './shared/components/placeholder-page.component';
import { authGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  {
    path: 'login',
    component: LoginComponent
  },
  {
    path: '',
    component: MainLayoutComponent,
    canActivate: [authGuard],
    children: [
      {
        path: '',
        redirectTo: 'dashboard',
        pathMatch: 'full'
      },
      {
        path: 'dashboard',
        component: DashboardComponent
      },
      {
        path: 'companies',
        component: CompaniesComponent
      },
      {
        path: 'accounting-books',
        component: AccountingBooksComponent
      },
      {
        path: 'chart-of-accounts',
        component: ChartOfAccountsComponent,
        data: { title: 'Chart of Accounts' }
      },
      {
        path: 'general-ledger',
        loadComponent: () => import('./features/accounting/general-ledger/general-ledger.component').then(m => m.GeneralLedgerComponent),
        data: { title: 'General Ledger' }
      },
      {
        path: 'journal-entry',
        loadComponent: () => import('./features/accounting/journal-entry/journal-entry.component').then(m => m.JournalEntryComponent),
        data: { title: 'Journal Entry' }
      },
      {
        path: 'accounts-payable',
        component: PlaceholderPageComponent,
        data: { title: 'Accounts Payable' }
      },
      {
        path: 'accounts-receivable',
        component: PlaceholderPageComponent,
        data: { title: 'Accounts Receivable' }
      },
      {
        path: 'cash-management',
        component: PlaceholderPageComponent,
        data: { title: 'Cash Management' }
      },
      {
        path: 'fixed-assets',
        component: PlaceholderPageComponent,
        data: { title: 'Fixed Assets' }
      },
      {
        path: 'settings',
        component: PlaceholderPageComponent,
        data: { title: 'Settings' }
      }
    ]
  },
  {
    path: '**',
    redirectTo: 'dashboard'
  }
];
