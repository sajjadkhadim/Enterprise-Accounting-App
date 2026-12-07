
import { CommonModule } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AccountingDataService } from '../services/accounting-data.service';
import { AuthService } from '../../../core/auth/auth.service';
import { WorkspaceContextService } from '../../../core/services/workspace-context.service';

interface AccountBalance {
  code: string;
  name: string;
  balance: number;
  normalBalance: number;
}

interface MonthlyPerformance {
  month: string;
  revenue: number;
  expenses: number;
  profit: number;
}

interface FinancialWorkspaceScope {
  tenantId: string;
  companyId: string;
  accountingBookId: string;
}

@Component({
  selector: 'app-financial-ratios',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './financial-ratios.component.html'
})
export class FinancialRatiosComponent {
  private readonly accounting = inject(AccountingDataService);
  private readonly authService = inject(AuthService);
  private readonly workspaceContext = inject(WorkspaceContextService);

  readonly today = this.toDateString(new Date());

  readonly startDate = signal(
    `${new Date().getFullYear()}-01-01`
  );

  readonly endDate = signal(this.today);

  private getWorkspaceScope(): FinancialWorkspaceScope | null {
    const tenantId = this.authService.user()?.tenantId;
    const company = this.workspaceContext.selectedCompany();
    const book = this.workspaceContext.selectedAccountingBook();

    if (
      tenantId === null ||
      tenantId === undefined ||
      !company ||
      !book ||
      String(book.companyId) !== String(company.id)
    ) {
      return null;
    }

    return {
      tenantId: String(tenantId),
      companyId: String(company.id),
      accountingBookId: String(book.id)
    };
  }

  readonly hasWorkspace = computed(() =>
    this.getWorkspaceScope() !== null
  );

  private belongsToWorkspace(
    record: {
      tenantId?: string;
      companyId?: string;
      accountingBookId?: string;
    },
    scope: FinancialWorkspaceScope
  ): boolean {
    return (
      String(record.tenantId ?? '') === scope.tenantId &&
      String(record.companyId ?? '') === scope.companyId &&
      String(record.accountingBookId ?? '') === scope.accountingBookId
    );
  }

  readonly workspaceEntries = computed(() => {
    const scope = this.getWorkspaceScope();

    if (!scope) {
      return [];
    }

    return this.accounting.workspacePostedEntries().filter(entry =>
      this.belongsToWorkspace(entry, scope)
    );
  });

  readonly previousStartDate = computed(() => {
    const start = new Date(`${this.startDate()}T00:00:00`);
    const end = new Date(`${this.endDate()}T00:00:00`);

    const duration = Math.max(
      1,
      Math.round((end.getTime() - start.getTime()) / 86400000) + 1
    );

    const previousEnd = new Date(start);
    previousEnd.setDate(previousEnd.getDate() - 1);

    const previousStart = new Date(previousEnd);
    previousStart.setDate(previousStart.getDate() - duration + 1);

    return this.toDateString(previousStart);
  });

  readonly previousEndDate = computed(() => {
    const start = new Date(`${this.startDate()}T00:00:00`);
    start.setDate(start.getDate() - 1);

    return this.toDateString(start);
  });

  readonly periodIsValid = computed(() =>
    !!this.startDate() &&
    !!this.endDate() &&
    /^\d{4}-\d{2}-\d{2}$/.test(this.startDate()) &&
    /^\d{4}-\d{2}-\d{2}$/.test(this.endDate()) &&
    this.startDate() <= this.endDate() &&
    !Number.isNaN(new Date(`${this.startDate()}T00:00:00`).getTime()) &&
    !Number.isNaN(new Date(`${this.endDate()}T00:00:00`).getTime())
  );

  readonly accountBalances = computed<AccountBalance[]>(() => {
    if (!this.hasWorkspace()) {
      return [];
    }

    const endDate = this.endDate();
    const entries = this.workspaceEntries();

    return this.accounting.accounts().map(account => {
      const opening = this.accounting.getOpeningBalance(account.code);

      const movement = entries
        .filter(entry => entry.date <= endDate)
        .reduce((total, entry) => {
          return total + entry.lines
            .filter(line => line.accountCode === account.code)
            .reduce(
              (sum, line) => sum + line.debit - line.credit,
              0
            );
        }, 0);

      const balance = this.roundMoney(opening + movement);

      return {
        code: account.code,
        name: account.name,
        balance,
        normalBalance: this.normalBalance(account.code, balance)
      };
    });
  });

  readonly periodEntries = computed(() =>
    this.workspaceEntries().filter(entry =>
      entry.date >= this.startDate() &&
      entry.date <= this.endDate()
    )
  );

  readonly revenue = computed(() =>
    this.getPeriodMovement('4001', 'credit')
  );

  readonly officeExpenses = computed(() =>
    this.getPeriodMovement('5001', 'debit')
  );

  readonly depreciationExpense = computed(() =>
    this.getPeriodMovement('5101', 'debit')
  );

  readonly totalExpenses = computed(() =>
    this.roundMoney(
      this.officeExpenses() + this.depreciationExpense()
    )
  );

  readonly netProfit = computed(() =>
    this.roundMoney(this.revenue() - this.totalExpenses())
  );

  readonly netProfitMargin = computed(() =>
    this.revenue() > 0
      ? (this.netProfit() / this.revenue()) * 100
      : null
  );

  readonly currentAssets = computed(() =>
    this.sumBalances(['1001', '1010', '1020', '1030', '1101'])
  );

  readonly currentLiabilities = computed(() =>
    this.sumBalances(['2001', '2101'])
  );

  readonly workingCapital = computed(() =>
    this.roundMoney(
      this.currentAssets() - this.currentLiabilities()
    )
  );

  readonly currentRatio = computed(() =>
    this.currentLiabilities() > 0
      ? this.currentAssets() / this.currentLiabilities()
      : null
  );

  readonly totalFixedAssets = computed(() =>
    this.sumBalances(['1501', '1591'])
  );

  readonly totalAssets = computed(() =>
    this.roundMoney(
      this.currentAssets() + this.totalFixedAssets()
    )
  );

  readonly totalLiabilities = computed(() =>
    this.currentLiabilities()
  );

  readonly ownerEquity = computed(() =>
    this.sumBalances(['3001'])
  );

  readonly accumulatedProfit = computed(() =>
    this.getAllTimeNetProfit()
  );

  readonly totalEquity = computed(() =>
    this.roundMoney(
      this.ownerEquity() + this.accumulatedProfit()
    )
  );

  readonly debtRatio = computed(() =>
    this.totalAssets() > 0
      ? (this.totalLiabilities() / this.totalAssets()) * 100
      : null
  );

  readonly debtToEquity = computed(() =>
    this.totalEquity() > 0
      ? this.totalLiabilities() / this.totalEquity()
      : null
  );

  readonly returnOnAssets = computed(() =>
    this.totalAssets() > 0
      ? (this.netProfit() / this.totalAssets()) * 100
      : null
  );

  readonly receivablesBalance = computed(() =>
    this.sumBalances(['1101'])
  );

  readonly payablesBalance = computed(() =>
    this.sumBalances(['2001'])
  );

  readonly receivableDays = computed(() => {
    const dailyRevenue = this.revenue() / this.periodLength();

    return dailyRevenue > 0
      ? this.receivablesBalance() / dailyRevenue
      : null;
  });

  readonly monthlyPerformance = computed<MonthlyPerformance[]>(() => {
    if (!this.hasWorkspace() || !this.periodIsValid()) {
      return [];
    }

    const result: MonthlyPerformance[] = [];
    const start = new Date(`${this.startDate()}T00:00:00`);
    const end = new Date(`${this.endDate()}T00:00:00`);

    const current = new Date(
      start.getFullYear(),
      start.getMonth(),
      1
    );

    while (current <= end) {
      const year = current.getFullYear();
      const monthNumber = current.getMonth();

      const monthStart = this.toDateString(
        new Date(year, monthNumber, 1)
      );

      const monthEnd = this.toDateString(
        new Date(year, monthNumber + 1, 0)
      );

      const from = monthStart < this.startDate()
        ? this.startDate()
        : monthStart;

      const to = monthEnd > this.endDate()
        ? this.endDate()
        : monthEnd;

      const entries = this.workspaceEntries().filter(
        entry => entry.date >= from && entry.date <= to
      );

      const revenue = this.roundMoney(
        this.sumEntryMovement(entries, '4001', 'credit')
      );

      const expenses = this.roundMoney(
        this.sumEntryMovement(entries, '5001', 'debit') +
        this.sumEntryMovement(entries, '5101', 'debit')
      );

      result.push({
        month: current.toLocaleDateString('en', {
          month: 'short',
          year: 'numeric'
        }),
        revenue,
        expenses,
        profit: this.roundMoney(revenue - expenses)
      });

      current.setMonth(current.getMonth() + 1);
    }

    return result;
  });

  readonly maxMonthlyValue = computed(() =>
    Math.max(
      1,
      ...this.monthlyPerformance().flatMap(item => [
        item.revenue,
        item.expenses
      ])
    )
  );

  readonly previousPeriodRevenue = computed(() =>
    this.getMovementBetween(
      '4001',
      'credit',
      this.previousStartDate(),
      this.previousEndDate()
    )
  );

  readonly previousPeriodExpenses = computed(() =>
    this.roundMoney(
      this.getMovementBetween(
        '5001',
        'debit',
        this.previousStartDate(),
        this.previousEndDate()
      ) +
      this.getMovementBetween(
        '5101',
        'debit',
        this.previousStartDate(),
        this.previousEndDate()
      )
    )
  );

  readonly previousPeriodProfit = computed(() =>
    this.roundMoney(
      this.previousPeriodRevenue() -
      this.previousPeriodExpenses()
    )
  );

  readonly revenueChange = computed(() =>
    this.percentageChange(
      this.revenue(),
      this.previousPeriodRevenue()
    )
  );

  readonly expenseChange = computed(() =>
    this.percentageChange(
      this.totalExpenses(),
      this.previousPeriodExpenses()
    )
  );

  readonly profitChange = computed(() =>
    this.percentageChange(
      this.netProfit(),
      this.previousPeriodProfit()
    )
  );

  setStartDate(value: string): void {
    this.startDate.set(value);
  }

  setEndDate(value: string): void {
    this.endDate.set(value);
  }

  setPreset(preset: string): void {
    const today = new Date();
    let start: Date;

    switch (preset) {
      case 'month':
        start = new Date(
          today.getFullYear(),
          today.getMonth(),
          1
        );
        break;

      case 'quarter': {
        const quarterStartMonth =
          Math.floor(today.getMonth() / 3) * 3;

        start = new Date(
          today.getFullYear(),
          quarterStartMonth,
          1
        );
        break;
      }

      case 'year':
        start = new Date(today.getFullYear(), 0, 1);
        break;

      case 'lastYear':
        start = new Date(today.getFullYear() - 1, 0, 1);
        today.setFullYear(today.getFullYear() - 1);
        today.setMonth(11, 31);
        break;

      default:
        return;
    }

    this.startDate.set(this.toDateString(start));
    this.endDate.set(this.toDateString(today));
  }

  exportCsv(): void {
    if (!this.hasWorkspace()) {
      alert('Please select a company and accounting book.');
      return;
    }

    if (!this.periodIsValid()) {
      alert('Please select a valid reporting period.');
      return;
    }

    const rows = [
      ['Financial KPI', 'Value'],
      ['Period Start', this.startDate()],
      ['Period End', this.endDate()],
      ['Revenue', this.revenue().toFixed(2)],
      ['Office Expenses', this.officeExpenses().toFixed(2)],
      ['Depreciation Expense', this.depreciationExpense().toFixed(2)],
      ['Total Expenses', this.totalExpenses().toFixed(2)],
      ['Net Profit', this.netProfit().toFixed(2)],
      ['Net Profit Margin (%)', this.netProfitMargin()?.toFixed(2) ?? 'N/A'],
      ['Current Assets', this.currentAssets().toFixed(2)],
      ['Current Liabilities', this.currentLiabilities().toFixed(2)],
      ['Working Capital', this.workingCapital().toFixed(2)],
      ['Current Ratio', this.currentRatio()?.toFixed(2) ?? 'N/A'],
      ['Total Assets', this.totalAssets().toFixed(2)],
      ['Total Liabilities', this.totalLiabilities().toFixed(2)],
      ['Total Equity', this.totalEquity().toFixed(2)],
      ['Debt Ratio (%)', this.debtRatio()?.toFixed(2) ?? 'N/A'],
      ['Debt to Equity', this.debtToEquity()?.toFixed(2) ?? 'N/A'],
      ['Return on Assets (%)', this.returnOnAssets()?.toFixed(2) ?? 'N/A'],
      ['Accounts Receivable', this.receivablesBalance().toFixed(2)],
      ['Accounts Payable', this.payablesBalance().toFixed(2)],
      ['Receivable Days (approx.)', this.receivableDays()?.toFixed(1) ?? 'N/A']
    ];

    const csv = rows
      .map(row =>
        row.map(value =>
          `"${String(value).replace(/"/g, '""')}"`
        ).join(',')
      )
      .join('\n');

    const blob = new Blob([csv], {
      type: 'text/csv;charset=utf-8;'
    });

    const url = URL.createObjectURL(blob);
    const anchor = document.createElement('a');

    anchor.href = url;
    anchor.download = `financial-kpi-${this.startDate()}-${this.endDate()}.csv`;
    anchor.click();

    URL.revokeObjectURL(url);
  }

  private getPeriodMovement(
    accountCode: string,
    side: 'debit' | 'credit'
  ): number {
    return this.roundMoney(
      this.sumEntryMovement(
        this.periodEntries(),
        accountCode,
        side
      )
    );
  }

  private getMovementBetween(
    accountCode: string,
    side: 'debit' | 'credit',
    start: string,
    end: string
  ): number {
    const entries = this.workspaceEntries().filter(
      entry => entry.date >= start && entry.date <= end
    );

    return this.roundMoney(
      this.sumEntryMovement(entries, accountCode, side)
    );
  }

  private sumEntryMovement(
    entries: ReturnType<AccountingDataService['postedEntries']>,
    accountCode: string,
    side: 'debit' | 'credit'
  ): number {
    return entries.reduce((total, entry) => {
      return total + entry.lines
        .filter(line => line.accountCode === accountCode)
        .reduce(
          (sum, line) =>
            sum + (side === 'debit'
              ? line.debit - line.credit
              : line.credit - line.debit),
          0
        );
    }, 0);
  }

  private sumBalances(codes: string[]): number {
    return this.roundMoney(
      this.accountBalances()
        .filter(account => codes.includes(account.code))
        .reduce(
          (total, account) => total + account.normalBalance,
          0
        )
    );
  }

  private normalBalance(code: string, balance: number): number {
    const debitNormal = [
      '1001', '1010', '1020', '1030', '1101',
      '1501', '5001', '5101'
    ];

    return debitNormal.includes(code)
      ? balance
      : -balance;
  }

  private getAllTimeNetProfit(): number {
    const entries = this.workspaceEntries();

    const revenue = this.sumEntryMovement(
      entries,
      '4001',
      'credit'
    );

    const expenses =
      this.sumEntryMovement(entries, '5001', 'debit') +
      this.sumEntryMovement(entries, '5101', 'debit');

    const openingRevenue = -this.accounting.getOpeningBalance('4001');

    const openingExpenses =
      this.accounting.getOpeningBalance('5001') +
      this.accounting.getOpeningBalance('5101');

    return this.roundMoney(
      openingRevenue + revenue - openingExpenses - expenses
    );
  }

  private periodLength(): number {
    const start = new Date(`${this.startDate()}T00:00:00`);
    const end = new Date(`${this.endDate()}T00:00:00`);

    return Math.max(
      1,
      Math.round((end.getTime() - start.getTime()) / 86400000) + 1
    );
  }

  private percentageChange(
    current: number,
    previous: number
  ): number | null {
    if (previous === 0) {
      return null;
    }

    return ((current - previous) / Math.abs(previous)) * 100;
  }

  private roundMoney(value: number): number {
    return Math.round((value + Number.EPSILON) * 100) / 100;
  }

  private toDateString(date: Date): string {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');

    return `${year}-${month}-${day}`;
  }
}
