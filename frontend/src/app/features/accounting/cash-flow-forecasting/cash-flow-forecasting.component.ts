
import { CommonModule } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AccountingDataService } from '../services/accounting-data.service';
import { InvoiceService } from '../services/invoice.service';
import { ReceiptService } from '../services/receipt.service';
import { PurchaseBillService } from '../services/purchase-bill.service';
import { SupplierPaymentService } from '../services/supplier-payment.service';
import { AuthService } from '../../../core/auth/auth.service';
import { WorkspaceContextService } from '../../../core/services/workspace-context.service';

type ForecastDirection = 'Inflow' | 'Outflow';
type ForecastFrequency = 'Daily' | 'Weekly' | 'Monthly';

interface ForecastWorkspaceScope {
  tenantId: string;
  companyId: string;
  accountingBookId: string;
}

interface ManualCashFlow {
  id: string;
  description: string;
  direction: ForecastDirection;
  date: string;
  amount: number;
  category: string;
  createdAt: string;
  tenantId?: string;
  companyId?: string;
  accountingBookId?: string;
}

interface ForecastTransaction {
  id: string;
  date: string;
  description: string;
  category: string;
  direction: ForecastDirection;
  amount: number;
  source: 'Invoice' | 'Bill' | 'Receipt' | 'Payment' | 'Manual';
}

interface ForecastRow {
  label: string;
  startDate: string;
  endDate: string;
  inflows: number;
  outflows: number;
  netMovement: number;
  closingBalance: number;
}

@Component({
  selector: 'app-cash-flow-forecasting',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './cash-flow-forecasting.component.html'
})
export class CashFlowForecastingComponent {
  private readonly accounting = inject(AccountingDataService);
  private readonly invoiceService = inject(InvoiceService);
  private readonly receiptService = inject(ReceiptService);
  private readonly billService = inject(PurchaseBillService);
  private readonly supplierPaymentService = inject(SupplierPaymentService);
  private readonly authService = inject(AuthService);
  private readonly workspaceContext = inject(WorkspaceContextService);

  private readonly storageKey = 'accounting_cash_flow_forecasts';

  readonly today = this.toDateString(new Date());

  readonly horizon = signal(90);
  readonly frequency = signal<ForecastFrequency>('Weekly');

  // Contains manual entries from all workspaces.
  readonly manualEntries = signal<ManualCashFlow[]>(
    this.loadManualEntries()
  );

  readonly descriptionInput = signal('');
  readonly directionInput = signal<ForecastDirection>('Inflow');
  readonly dateInput = signal(this.today);
  readonly amountInput = signal<number | null>(null);
  readonly categoryInput = signal('Other');

  private getWorkspaceScope(): ForecastWorkspaceScope | null {
    const tenantId = this.authService.user()?.tenantId;
    const company = this.workspaceContext.selectedCompany();
    const book = this.workspaceContext.selectedAccountingBook();

    if (
      !tenantId ||
      !company?.id ||
      !book?.id ||
      book.companyId !== company.id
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
    record: object,
    scope: ForecastWorkspaceScope
  ): boolean {
    const scopedRecord = record as {
      tenantId?: string;
      companyId?: string;
      accountingBookId?: string;
    };

    return (
      scopedRecord.tenantId === scope.tenantId &&
      scopedRecord.companyId === scope.companyId &&
      scopedRecord.accountingBookId === scope.accountingBookId
    );
  }

  private requireWorkspace(): ForecastWorkspaceScope | null {
    const scope = this.getWorkspaceScope();

    if (!scope) {
      alert('Select a valid company and accounting book first.');
      return null;
    }

    return scope;
  }

  readonly workspaceManualEntries = computed(() => {
    const scope = this.getWorkspaceScope();

    if (!scope) {
      return [];
    }

    return this.manualEntries().filter(entry =>
      this.belongsToWorkspace(entry, scope)
    );
  });

  readonly openingCash = computed(() =>
    this.getOpeningAccountBalance('1001')
  );

  readonly openingBank = computed(() =>
    this.getOpeningAccountBalance('1010')
  );

  readonly openingBalance = computed(() =>
    this.roundMoney(this.openingCash() + this.openingBank())
  );

  readonly endDate = computed(() => {
    const date = new Date(`${this.today}T00:00:00`);
    date.setDate(date.getDate() + this.horizon());
    return this.toDateString(date);
  });

  readonly transactions = computed<ForecastTransaction[]>(() => {
    const scope = this.getWorkspaceScope();

    if (!scope) {
      return [];
    }

    const result: ForecastTransaction[] = [];

    // Outstanding customer invoices.
    for (const invoice of this.invoiceService.issuedInvoices()) {
      if (!this.belongsToWorkspace(invoice, scope)) {
        continue;
      }

      const amount = this.receiptService.getBalanceDue(invoice);

      if (amount <= 0) {
        continue;
      }

      result.push({
        id: `invoice-${invoice.id}`,
        date: this.forecastDate(invoice.dueDate),
        description: `Expected receipt - ${invoice.invoiceNumber}`,
        category: 'Customer receipts',
        direction: 'Inflow',
        amount,
        source: 'Invoice'
      });
    }

    // Outstanding supplier bills.
    for (const bill of this.billService.postedBills()) {
      if (!this.belongsToWorkspace(bill, scope)) {
        continue;
      }

      const amount = this.supplierPaymentService.getBalanceDue(bill);

      if (amount <= 0) {
        continue;
      }

      result.push({
        id: `bill-${bill.id}`,
        date: this.forecastDate(bill.dueDate),
        description: `Expected payment - ${bill.billNumber}`,
        category: 'Supplier payments',
        direction: 'Outflow',
        amount,
        source: 'Bill'
      });
    }

    // Customer receipts already recorded with future dates.
    for (const receipt of this.receiptService.receipts()) {
      if (
        !this.belongsToWorkspace(receipt, scope) ||
        receipt.receiptDate < this.today
      ) {
        continue;
      }

      result.push({
        id: `receipt-${receipt.id}`,
        date: receipt.receiptDate,
        description: `Recorded receipt - ${receipt.receiptNumber}`,
        category: 'Customer receipts',
        direction: 'Inflow',
        amount: receipt.amount,
        source: 'Receipt'
      });
    }

    // Supplier payments already recorded with future dates.
    for (const payment of this.supplierPaymentService.payments()) {
      if (
        !this.belongsToWorkspace(payment, scope) ||
        payment.paymentDate < this.today
      ) {
        continue;
      }

      result.push({
        id: `payment-${payment.id}`,
        date: payment.paymentDate,
        description: `Recorded payment - ${payment.paymentNumber}`,
        category: 'Supplier payments',
        direction: 'Outflow',
        amount: payment.amount,
        source: 'Payment'
      });
    }

    // Manually entered expected cash movements.
    for (const entry of this.workspaceManualEntries()) {
      if (entry.date < this.today) {
        continue;
      }

      result.push({
        id: `manual-${entry.id}`,
        date: entry.date,
        description: entry.description,
        category: entry.category,
        direction: entry.direction,
        amount: entry.amount,
        source: 'Manual'
      });
    }

    return result
      .filter(item => item.date <= this.endDate())
      .sort((a, b) =>
        a.date.localeCompare(b.date) ||
        a.description.localeCompare(b.description)
      );
  });

  readonly forecastRows = computed<ForecastRow[]>(() => {
    if (!this.hasWorkspace()) {
      return [];
    }

    const periods = this.buildPeriods();
    let runningBalance = this.openingBalance();

    return periods.map(period => {
      const periodTransactions = this.transactions().filter(
        item =>
          item.date >= period.startDate &&
          item.date <= period.endDate
      );

      const inflows = this.roundMoney(
        periodTransactions
          .filter(item => item.direction === 'Inflow')
          .reduce((total, item) => total + item.amount, 0)
      );

      const outflows = this.roundMoney(
        periodTransactions
          .filter(item => item.direction === 'Outflow')
          .reduce((total, item) => total + item.amount, 0)
      );

      const netMovement = this.roundMoney(inflows - outflows);

      runningBalance = this.roundMoney(
        runningBalance + netMovement
      );

      return {
        ...period,
        inflows,
        outflows,
        netMovement,
        closingBalance: runningBalance
      };
    });
  });

  readonly totalInflows = computed(() =>
    this.roundMoney(
      this.transactions()
        .filter(item => item.direction === 'Inflow')
        .reduce((total, item) => total + item.amount, 0)
    )
  );

  readonly totalOutflows = computed(() =>
    this.roundMoney(
      this.transactions()
        .filter(item => item.direction === 'Outflow')
        .reduce((total, item) => total + item.amount, 0)
    )
  );

  readonly projectedClosingBalance = computed(() =>
    this.roundMoney(
      this.openingBalance() +
      this.totalInflows() -
      this.totalOutflows()
    )
  );

  readonly lowestProjectedBalance = computed(() => {
    const balances = this.forecastRows().map(
      row => row.closingBalance
    );

    return balances.length
      ? Math.min(this.openingBalance(), ...balances)
      : this.openingBalance();
  });

  readonly hasShortfall = computed(() =>
    this.lowestProjectedBalance() < 0
  );

  readonly manualEntryCount = computed(() =>
    this.workspaceManualEntries().length
  );

  setHorizon(value: number): void {
    const horizon = Number(value);

    if (!Number.isFinite(horizon) || horizon < 1) {
      return;
    }

    this.horizon.set(Math.floor(horizon));
  }

  setFrequency(value: string): void {
    if (
      value === 'Daily' ||
      value === 'Weekly' ||
      value === 'Monthly'
    ) {
      this.frequency.set(value);
    }
  }

  setDescription(value: string): void {
    this.descriptionInput.set(value);
  }

  setDirection(value: string): void {
    if (value === 'Inflow' || value === 'Outflow') {
      this.directionInput.set(value);
    }
  }

  setDate(value: string): void {
    this.dateInput.set(value);
  }

  setAmount(value: number | null): void {
    this.amountInput.set(value);
  }

  setCategory(value: string): void {
    this.categoryInput.set(value);
  }

  addManualEntry(): void {
    const scope = this.requireWorkspace();

    if (!scope) {
      return;
    }

    const description = this.descriptionInput().trim();
    const date = this.dateInput();
    const amount = Number(this.amountInput());

    if (
      !description ||
      !date ||
      !Number.isFinite(amount) ||
      amount <= 0
    ) {
      alert('Enter a description, valid date and amount greater than zero.');
      return;
    }

    if (!/^\d{4}-\d{2}-\d{2}$/.test(date)) {
      alert('Enter a valid forecast date.');
      return;
    }

    const parsedDate = new Date(`${date}T00:00:00`);

    if (
      Number.isNaN(parsedDate.getTime()) ||
      this.toDateString(parsedDate) !== date
    ) {
      alert('Enter a valid forecast date.');
      return;
    }

    if (date < this.today) {
      alert('Forecast entries cannot be dated before today.');
      return;
    }

    const entry: ManualCashFlow = {
      id: crypto.randomUUID(),
      description,
      direction: this.directionInput(),
      date,
      amount: this.roundMoney(amount),
      category: this.categoryInput().trim() || 'Other',
      createdAt: new Date().toISOString(),
      ...scope
    };

    const previous = this.manualEntries();

    this.manualEntries.set([...previous, entry]);

    try {
      this.persistManualEntries();
    } catch (error) {
      this.manualEntries.set(previous);
      console.error('Unable to save manual forecast entry:', error);
      alert('Unable to save the forecast entry.');
      return;
    }

    this.descriptionInput.set('');
    this.amountInput.set(null);
    this.dateInput.set(this.today);
    this.directionInput.set('Inflow');
    this.categoryInput.set('Other');
  }

  deleteManualEntry(id: string): void {
    const scope = this.requireWorkspace();

    if (!scope) {
      return;
    }

    const entry = this.workspaceManualEntries().find(
      item => item.id === id
    );

    if (!entry) {
      alert('Forecast entry not found in the selected workspace.');
      return;
    }

    if (!confirm('Delete this forecast entry?')) {
      return;
    }

    const previous = this.manualEntries();

    this.manualEntries.set(
      previous.filter(item =>
        !(
          item.id === id &&
          this.belongsToWorkspace(item, scope)
        )
      )
    );

    try {
      this.persistManualEntries();
    } catch (error) {
      this.manualEntries.set(previous);
      console.error('Unable to delete manual forecast entry:', error);
      alert('Unable to delete the forecast entry.');
    }
  }

  exportCsv(): void {
    if (!this.hasWorkspace()) {
      alert('Select a valid company and accounting book first.');
      return;
    }

    const rows = [
      [
        'Period',
        'Start Date',
        'End Date',
        'Inflows',
        'Outflows',
        'Net Movement',
        'Projected Closing Balance'
      ],
      ...this.forecastRows().map(row => [
        row.label,
        row.startDate,
        row.endDate,
        row.inflows.toFixed(2),
        row.outflows.toFixed(2),
        row.netMovement.toFixed(2),
        row.closingBalance.toFixed(2)
      ])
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
    anchor.download = `cash-flow-forecast-${this.today}.csv`;
    anchor.click();

    URL.revokeObjectURL(url);
  }

  trackTransaction(
    _index: number,
    transaction: ForecastTransaction
  ): string {
    return transaction.id;
  }

  private getOpeningAccountBalance(accountCode: string): number {
    if (!this.getWorkspaceScope()) {
      return 0;
    }

    const opening = this.accounting.getOpeningBalance(accountCode);

    const movement = this.accounting.workspacePostedEntries()
      .filter(entry => entry.date < this.today)
      .reduce((total, entry) => {
        const accountLines = entry.lines.filter(
          line => line.accountCode === accountCode
        );

        return total + accountLines.reduce(
          (sum, line) => sum + line.debit - line.credit,
          0
        );
      }, 0);

    return this.roundMoney(opening + movement);
  }

  private buildPeriods(): Array<{
    label: string;
    startDate: string;
    endDate: string;
  }> {
    const periods: Array<{
      label: string;
      startDate: string;
      endDate: string;
    }> = [];

    const start = new Date(`${this.today}T00:00:00`);
    const finalDate = new Date(`${this.endDate()}T00:00:00`);

    if (this.frequency() === 'Daily') {
      const current = new Date(start);

      while (current <= finalDate) {
        const date = this.toDateString(current);

        periods.push({
          label: date,
          startDate: date,
          endDate: date
        });

        current.setDate(current.getDate() + 1);
      }

      return periods;
    }

    if (this.frequency() === 'Weekly') {
      const current = new Date(start);

      while (current <= finalDate) {
        const periodStart = new Date(current);
        const periodEnd = new Date(current);

        periodEnd.setDate(periodEnd.getDate() + 6);

        if (periodEnd > finalDate) {
          periodEnd.setTime(finalDate.getTime());
        }

        periods.push({
          label: `${this.toDateString(periodStart)} to ${this.toDateString(periodEnd)}`,
          startDate: this.toDateString(periodStart),
          endDate: this.toDateString(periodEnd)
        });

        current.setDate(current.getDate() + 7);
      }

      return periods;
    }

    const current = new Date(start.getFullYear(), start.getMonth(), 1);

    while (current <= finalDate) {
      const periodStart = new Date(current);
      const periodEnd = new Date(
        current.getFullYear(),
        current.getMonth() + 1,
        0
      );

      if (periodStart < start) {
        periodStart.setTime(start.getTime());
      }

      if (periodEnd > finalDate) {
        periodEnd.setTime(finalDate.getTime());
      }

      periods.push({
        label: current.toLocaleDateString('en', {
          month: 'long',
          year: 'numeric'
        }),
        startDate: this.toDateString(periodStart),
        endDate: this.toDateString(periodEnd)
      });

      current.setMonth(current.getMonth() + 1);
    }

    return periods;
  }

  private forecastDate(date: string): string {
    if (!date || date < this.today) {
      return this.today;
    }

    return date;
  }

  private toDateString(date: Date): string {
    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');

    return `${year}-${month}-${day}`;
  }

  private roundMoney(value: number): number {
    return Math.round((value + Number.EPSILON) * 100) / 100;
  }

  private loadManualEntries(): ManualCashFlow[] {
    try {
      const stored = localStorage.getItem(this.storageKey);

      return stored
        ? JSON.parse(stored) as ManualCashFlow[]
        : [];
    } catch (error) {
      console.error('Unable to load manual forecast entries:', error);
      return [];
    }
  }

  private persistManualEntries(): void {
    localStorage.setItem(
      this.storageKey,
      JSON.stringify(this.manualEntries())
    );
  }
}
