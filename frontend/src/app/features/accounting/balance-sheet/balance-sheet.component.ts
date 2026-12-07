
import { CommonModule } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { AccountingDataService } from '../services/accounting-data.service';
import {
  LucideAlertTriangle,
  LucideChartNoAxesCombined,
  LucideCircleAlert,
  LucideCircleCheck,
  LucideCreditCard,
  LucideDownload,
  LucideLandmark,
  LucidePieChart,
  LucideReceipt,
  LucideRotateCcw,
  LucideScale,
  LucideTrendingDown,
  LucideTrendingUp,
  LucideWallet
} from '@lucide/angular';
import { lucidePieChart } from '@ng-icons/lucide';

interface BalanceSheetRow {
  code: string;
  name: string;
  balance: number;
}

interface BalanceSheetSection {
  title: string;
  rows: BalanceSheetRow[];
  total: number;
}

type AccountCategory = 'Asset' | 'Liability' | 'Equity' | 'Revenue' | 'Expense';

@Component({
  selector: 'app-balance-sheet',
  standalone: true,
  imports: [CommonModule,
    LucideDownload,
    LucideRotateCcw,
    LucideCircleCheck,
    LucideAlertTriangle,
    LucideCircleAlert,
    LucideWallet,
    LucideTrendingUp,
    LucideTrendingDown,
    LucideScale,
    LucidePieChart,
    LucideLandmark,
    LucideCreditCard,
    LucideChartNoAxesCombined,
    LucideReceipt,
  ],
  templateUrl: './balance-sheet.component.html'
})
export class BalanceSheetComponent {
  private accountingService = inject(AccountingDataService);

  asOfDate = signal(new Date().toISOString().slice(0, 10));

  /**
   * Temporary account classification for the accounts currently
   * configured in AccountingDataService.
   *
   * Later, this classification can be stored directly on each
   * account in the Chart of Accounts.
   */
  private readonly accountCategories: Record<string, AccountCategory> = {
    '1001': 'Asset',
    '1101': 'Asset',
    '2001': 'Liability',
    '3001': 'Equity',
    '4001': 'Revenue',
    '5001': 'Expense'
  };

  private accountBalances = computed(() => {
    const balances = new Map<string, number>();

    // Start with each account's opening balance.
    for (const account of this.accountingService.accounts()) {
      balances.set(
        account.code,
        this.accountingService.getOpeningBalance(account.code)
      );
    }

    // Apply posted journal entries up to the selected date.
    for (const entry of this.accountingService.postedEntries()) {
      if (entry.date > this.asOfDate()) {
        continue;
      }

      for (const line of entry.lines) {
        const currentBalance = balances.get(line.accountCode) ?? 0;

        balances.set(
          line.accountCode,
          currentBalance + Number(line.debit || 0) - Number(line.credit || 0)
        );
      }
    }

    return balances;
  });

  private buildRows(category: AccountCategory): BalanceSheetRow[] {
    return this.accountingService.accounts()
      .filter(account => this.accountCategories[account.code] === category)
      .map(account => {
        const netBalance = this.accountBalances().get(account.code) ?? 0;

        // Assets and expenses normally carry debit balances.
        // Liabilities, equity, and revenue normally carry credit balances.
        const balance =
          category === 'Asset' || category === 'Expense'
            ? netBalance
            : -netBalance;

        return {
          code: account.code,
          name: account.name,
          balance: this.roundAmount(balance)
        };
      })
      .filter(row => Math.abs(row.balance) >= 0.01);
  }

  assets = computed<BalanceSheetSection>(() => {
    const rows = this.buildRows('Asset');

    return {
      title: 'Assets',
      rows,
      total: this.sumRows(rows)
    };
  });

  liabilities = computed<BalanceSheetSection>(() => {
    const rows = this.buildRows('Liability');

    return {
      title: 'Liabilities',
      rows,
      total: this.sumRows(rows)
    };
  });

  equity = computed<BalanceSheetSection>(() => {
    const rows = this.buildRows('Equity');

    return {
      title: 'Equity',
      rows,
      total: this.sumRows(rows)
    };
  });

  revenueTotal = computed(() => {
    return this.sumRows(this.buildRows('Revenue'));
  });

  expenseTotal = computed(() => {
    return this.sumRows(this.buildRows('Expense'));
  });

  currentEarnings = computed(() =>
    this.roundAmount(this.revenueTotal() - this.expenseTotal())
  );

  totalAssets = computed(() => this.assets().total);

  totalLiabilities = computed(() => this.liabilities().total);

  totalEquity = computed(() =>
    this.roundAmount(this.equity().total + this.currentEarnings())
  );

  totalLiabilitiesAndEquity = computed(() =>
    this.roundAmount(this.totalLiabilities() + this.totalEquity())
  );

  difference = computed(() =>
    this.roundAmount(this.totalAssets() - this.totalLiabilitiesAndEquity())
  );

  isBalanced = computed(() => Math.abs(this.difference()) < 0.01);

  balanceStatus = computed(() =>
    this.isBalanced() ? 'Balanced' : 'Out of Balance'
  );

  updateAsOfDate(value: string): void {
    this.asOfDate.set(value);
  }

  resetDate(): void {
    this.asOfDate.set(new Date().toISOString().slice(0, 10));
  }

  exportCsv(): void {
    const rows: string[][] = [
      ['Balance Sheet'],
      [`As of ${this.asOfDate()}`],
      [],
      ['Assets'],
      ['Account Code', 'Account Name', 'Balance']
    ];

    for (const row of this.assets().rows) {
      rows.push([row.code, row.name, row.balance.toFixed(2)]);
    }

    rows.push(['', 'Total Assets', this.totalAssets().toFixed(2)]);
    rows.push([]);
    rows.push(['Liabilities']);

    for (const row of this.liabilities().rows) {
      rows.push([row.code, row.name, row.balance.toFixed(2)]);
    }

    rows.push([
      '',
      'Total Liabilities',
      this.totalLiabilities().toFixed(2)
    ]);

    rows.push([]);
    rows.push(['Equity']);

    for (const row of this.equity().rows) {
      rows.push([row.code, row.name, row.balance.toFixed(2)]);
    }

    rows.push([
      '',
      'Current Earnings',
      this.currentEarnings().toFixed(2)
    ]);

    rows.push([
      '',
      'Total Equity',
      this.totalEquity().toFixed(2)
    ]);

    rows.push([]);
    rows.push([
      '',
      'Total Liabilities and Equity',
      this.totalLiabilitiesAndEquity().toFixed(2)
    ]);

    rows.push([
      '',
      'Difference',
      this.difference().toFixed(2)
    ]);

    const csv = rows
      .map(row => row.map(value => this.escapeCsv(value)).join(','))
      .join('\n');

    const blob = new Blob([csv], {
      type: 'text/csv;charset=utf-8;'
    });

    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');

    link.href = url;
    link.download = `balance-sheet-${this.asOfDate()}.csv`;
    link.click();

    URL.revokeObjectURL(url);
  }

  private sumRows(rows: BalanceSheetRow[]): number {
    return this.roundAmount(
      rows.reduce((total, row) => total + row.balance, 0)
    );
  }

  private roundAmount(value: number): number {
    return Math.round((value + Number.EPSILON) * 100) / 100;
  }

  private escapeCsv(value: string): string {
    return `"${String(value).replace(/"/g, '""')}"`;
  }
}
