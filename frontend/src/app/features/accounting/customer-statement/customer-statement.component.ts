
import { CommonModule } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { CustomerService } from '../services/customer.service';
import { InvoiceService } from '../services/invoice.service';
import { ReceiptService } from '../services/receipt.service';

interface StatementTransaction {
  id: string;
  date: string;
  reference: string;
  type: 'Invoice' | 'Receipt';
  description: string;
  debit: number;
  credit: number;
}

interface StatementRow extends StatementTransaction {
  balance: number;
}

@Component({
  selector: 'app-customer-statement',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './customer-statement.component.html'
})
export class CustomerStatementComponent {
  private customerService = inject(CustomerService);
  private invoiceService = inject(InvoiceService);
  private receiptService = inject(ReceiptService);

  customers = this.customerService.customers;

  // Customer IDs are GUID strings.
  selectedCustomerId = signal<string | null>(null);

  startDate = signal('');
  endDate = signal('');

  // Find the selected customer synchronously from the customers signal.
  selectedCustomer = computed(() => {
    const id = this.selectedCustomerId();

    if (!id) {
      return null;
    }

    return this.customers().find(
      customer => customer.id === id
    ) ?? null;
  });

  // Combine customer invoices and receipts into statement transactions.
  allTransactions = computed<StatementTransaction[]>(() => {
    const customerId = this.selectedCustomerId();

    if (!customerId) {
      return [];
    }

    const invoiceTransactions: StatementTransaction[] =
      this.invoiceService.invoices()
        .filter(invoice =>
          invoice.customerId === customerId &&
          invoice.status !== 'Draft' &&
          invoice.status !== 'Void'
        )
        .map(invoice => ({
          id: `invoice-${invoice.id}`,
          date: invoice.invoiceDate,
          reference: invoice.invoiceNumber,
          type: 'Invoice',
          description: invoice.description || 'Sales invoice',
          debit: this.invoiceService.calculateTotal(invoice),
          credit: 0
        }));

    const receiptTransactions: StatementTransaction[] =
      this.receiptService.receipts()
        .filter(receipt => receipt.customerId === customerId)
        .map(receipt => ({
          id: `receipt-${receipt.id}`,
          date: receipt.receiptDate,
          reference: receipt.receiptNumber,
          type: 'Receipt',
          description: `${receipt.paymentMethod} payment received`,
          debit: 0,
          credit: receipt.amount
        }));

    return [
      ...invoiceTransactions,
      ...receiptTransactions
    ].sort(
      (a, b) =>
        a.date.localeCompare(b.date) ||
        (a.type === 'Invoice' ? -1 : 1)
    );
  });

  // Calculate the balance brought forward before the selected period.
  openingBalance = computed(() => {
    const customer = this.selectedCustomer();

    if (!customer) {
      return 0;
    }

    const periodStart = this.startDate();

    if (!periodStart) {
      return Number(customer.openingBalance) || 0;
    }

    return this.allTransactions()
      .filter(transaction => transaction.date < periodStart)
      .reduce(
        (balance, transaction) =>
          balance + transaction.debit - transaction.credit,
        Number(customer.openingBalance) || 0
      );
  });

  // Apply statement period filters.
  filteredTransactions = computed(() => {
    const start = this.startDate();
    const end = this.endDate();

    return this.allTransactions().filter(transaction => {
      const afterStart =
        !start || transaction.date >= start;

      const beforeEnd =
        !end || transaction.date <= end;

      return afterStart && beforeEnd;
    });
  });

  // Calculate running balances.
  statementRows = computed<StatementRow[]>(() => {
    let runningBalance = this.openingBalance();

    return this.filteredTransactions().map(transaction => {
      runningBalance +=
        transaction.debit - transaction.credit;

      return {
        ...transaction,
        balance: runningBalance
      };
    });
  });

  // Statement debit total.
  totalDebit = computed(() =>
    this.filteredTransactions().reduce(
      (total, transaction) =>
        total + transaction.debit,
      0
    )
  );

  // Statement credit total.
  totalCredit = computed(() =>
    this.filteredTransactions().reduce(
      (total, transaction) =>
        total + transaction.credit,
      0
    )
  );

  // Closing balance.
  closingBalance = computed(() =>
    this.openingBalance() +
    this.totalDebit() -
    this.totalCredit()
  );

  // Transaction count.
  transactionCount = computed(() =>
    this.filteredTransactions().length
  );

  // Update selected customer using GUID string.
  updateCustomer(value: string | null): void {
    this.selectedCustomerId.set(value || null);
  }

  // Update statement start date.
  updateStartDate(value: string): void {
    this.startDate.set(value);
  }

  // Update statement end date.
  updateEndDate(value: string): void {
    this.endDate.set(value);
  }

  // Clear period filters.
  clearFilters(): void {
    this.startDate.set('');
    this.endDate.set('');
  }

  // Export customer statement to CSV.
  exportCsv(): void {
    const customer = this.selectedCustomer();

    if (!customer) {
      return;
    }

    const rows = [
      ['Customer Statement'],
      ['Customer', customer.name],
      ['Customer Code', customer.code],
      ['Period Start', this.startDate() || 'Beginning'],
      ['Period End', this.endDate() || 'No end date'],
      [],
      [
        'Date',
        'Reference',
        'Type',
        'Description',
        'Debit',
        'Credit',
        'Balance'
      ],
      [
        '',
        '',
        'Opening Balance',
        '',
        '',
        '',
        this.openingBalance().toFixed(2)
      ],
      ...this.statementRows().map(row => [
        row.date,
        row.reference,
        row.type,
        row.description,
        row.debit.toFixed(2),
        row.credit.toFixed(2),
        row.balance.toFixed(2)
      ]),
      [],
      [
        '',
        '',
        'Totals',
        '',
        this.totalDebit().toFixed(2),
        this.totalCredit().toFixed(2),
        this.closingBalance().toFixed(2)
      ]
    ];

    const csv = rows
      .map(row =>
        row.map(value =>
          `"${String(value ?? '').replace(/"/g, '""')}"`
        ).join(',')
      )
      .join('\n');

    const blob = new Blob([csv], {
      type: 'text/csv;charset=utf-8;'
    });

    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');

    link.href = url;
    link.download = `customer-statement-${customer.code}.csv`;

    link.click();

    URL.revokeObjectURL(url);
  }
}
