
import { Routes } from '@angular/router';

import { MainLayoutComponent } from './core/layout/main-layout.component';
import { DashboardComponent } from './features/dashboard/dashboard.component';
import { LoginComponent } from './features/auth/login.component';
import { CompaniesComponent } from './features/companies/companies.component';
import { AccountingBooksComponent } from './features/accounting-books/accounting-books.component';
import { ChartOfAccountsComponent } from './features/chart-of-accounts/chart-of-accounts.component';
import { PlaceholderPageComponent } from './shared/components/placeholder-page.component';
import { authGuard } from './core/guards/auth.guard';
import { TrialBalanceComponent } from './features/accounting/trial-balance/trial-balance.component';
import { OpeningBalancesComponent } from './features/accounting/opening-balances/opening-balances.component';
import { BalanceSheetComponent } from './features/accounting/balance-sheet/balance-sheet.component';
import { JournalHistoryComponent } from './features/accounting/journal-history/journal-history.component';
import { CustomersComponent } from './features/accounting/customers/customers.component';
import { SalesInvoiceComponent } from './features/accounting/sales-invoice/sales-invoice.component';
import { SupplierStatementComponent } from './features/accounting/supplier-statement/supplier-statement.component';
import { SupplierRefundComponent } from './features/accounting/supplier-refunds/supplier-refund.component';
import { CustomerRefundComponent } from './features/accounting/customer-refunds/customer-refund.component';
import { CashFlowForecastingComponent } from './features/accounting/cash-flow-forecasting/cash-flow-forecasting.component';
import { FinancialRatiosComponent } from './features/accounting/financial-ratios/financial-ratios.component';
import { FinancialStatementNotesComponent } from './features/accounting/financial-statement-notes/financial-statement-notes.component';
import { FiscalPeriodsComponent } from './features/accounting/fiscal-periods/fiscal-periods.component';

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
        path: 'fiscal-periods',
        component: FiscalPeriodsComponent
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
        path: 'journal-history',
        component: JournalHistoryComponent
      },
      {
        path: 'trial-balance',
        component: TrialBalanceComponent
      },
      {
        path: 'opening-balances',
        component: OpeningBalancesComponent
      },
      {
        path: 'balance-sheet',
        component: BalanceSheetComponent
      },
      {
        path: 'accounts-payable',
        component: PlaceholderPageComponent,
        data: { title: 'Accounts Payable' }
      },
      {
        path: 'suppliers',
        loadComponent: () => import('./features/accounting/suppliers/suppliers.component').then(m => m.SuppliersComponent)
      },
      {
        path: 'purchase-bills',
        loadComponent: () => import('./features/accounting/purchase-bills/purchase-bills.component').then(m => m.PurchaseBillsComponent)
      },
      {
        path: 'supplier-payments',
        loadComponent: () => import('./features/accounting/supplier-payments/supplier-payments.component').then(m => m.SupplierPaymentsComponent)
      },
      {
        path: 'supplier-debit-notes',
        loadComponent: () =>
          import('./features/accounting/supplier-debit-note/supplier-debit-note.component')
            .then(m => m.SupplierDebitNoteComponent),
        data: { title: 'Supplier Debit Notes' }
      },
      {
        path: 'supplier-refunds',
        component: SupplierRefundComponent,
        data: { title: 'Supplier Refunds' }
      },

      {
        path: 'supplier-statement',
        loadComponent: () =>
          import('./features/accounting/supplier-statement/supplier-statement.component')
            .then(m => m.SupplierStatementComponent)
      },
      {
        path: 'payables-aging',
        loadComponent: () =>
          import('./features/accounting/payables-aging/payables-aging.component')
            .then(m => m.PayablesAgingComponent)
      },
      {
        path: 'accounts-receivable',
        component: PlaceholderPageComponent,
        data: { title: 'Accounts Receivable' }
      },
      {
        path: 'customers',
        component: CustomersComponent
      },
      {
        path: 'sales-invoice',
        component: SalesInvoiceComponent
      },
      {
        path: 'customer-receipts',
        loadComponent: () => import('./features/accounting/customer-receipts/customer-receipts.component').then(m => m.CustomerReceiptsComponent)
      },
      {
        path: 'customer-statement',
        loadComponent: () => import('./features/accounting/customer-statement/customer-statement.component').then(m => m.CustomerStatementComponent)
      },
      {
        path: 'customer-refunds',
        component: CustomerRefundComponent,
        data: { title: 'Customer Refunds' }
      },
      {
        path: 'receivables-aging',
        loadComponent: () =>
          import('./features/accounting/receivables-aging/receivables-aging.component')
            .then(m => m.ReceivablesAgingComponent)
      },
      {
        path: 'credit-note',
        loadComponent: () =>
          import('./features/accounting/customer-credit-note/customer-credit-note.component')
            .then(m => m.CustomerCreditNoteComponent)
      },
      {
        path: 'bank-reconciliation',
        loadComponent: () =>
          import('./features/accounting/bank-reconciliation/bank-reconciliation.component')
            .then(m => m.BankReconciliationComponent)
      },
      {
        path: 'expenses',
        loadComponent: () =>
          import('./features/accounting/expense-management/expense-management.component')
            .then(m => m.ExpenseManagementComponent),
        data: { title: 'Expense Management' }
      },
      {
        path: 'fixed-assets',
        loadComponent: () =>
          import('./features/accounting/fixed-asset-management/fixed-asset-management.component')
            .then(m => m.FixedAssetManagementComponent),
        data: { title: 'Fixed Asset Management' }
      },
      {
        path: 'budgets',
        loadComponent: () =>
          import('./features/accounting/budget-management/budget-management.component')
            .then(m => m.BudgetManagementComponent),
        data: { title: 'Budget Management' }
      },
      {
        path: 'cash-flow-forecast',
        component: CashFlowForecastingComponent
      },
      {
        path: 'financial-ratios',
        component: FinancialRatiosComponent
      },
      {
        path: 'financial-statement-notes',
        component: FinancialStatementNotesComponent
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
