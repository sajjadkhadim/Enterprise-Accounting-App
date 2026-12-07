
import { CommonModule } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CustomerService } from '../services/customer.service';
import { InvoiceService, SalesInvoice } from '../services/invoice.service';
import { ReceiptService } from '../services/receipt.service';

export interface ReceivablesAgingRow {
  invoiceId: string;
  invoiceNumber: string;
  customerId: string;
  customerName: string;
  invoiceDate: string;
  dueDate: string;
  invoiceTotal: number;
  paidAmount: number;
  balanceDue: number;
  daysOverdue: number;
  current: number;
  days1To30: number;
  days31To60: number;
  days61To90: number;
  over90Days: number;
}

@Component({
  selector: 'app-receivables-aging',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './receivables-aging.component.html'
})
export class ReceivablesAgingComponent {
  private readonly customerService = inject(CustomerService);
  private readonly invoiceService = inject(InvoiceService);
  private readonly receiptService = inject(ReceiptService);

  readonly asOfDate = signal(new Date().toISOString().slice(0, 10));
  readonly searchTerm = signal('');

  readonly allRows = computed<ReceivablesAgingRow[]>(() => {
    const asOf = this.dateToUtcDays(this.asOfDate());

    if (asOf === null) {
      return [];
    }

    return this.invoiceService.invoices()
      .filter(invoice =>
        invoice.status !== 'Draft' &&
        invoice.status !== 'Void'
      )
      .map(invoice => {
        const invoiceTotal = this.invoiceService.calculateTotal(invoice);
        const paidAmount = this.receiptService.getPaidAmount(invoice.id);
        const balanceDue = Math.max(0, invoiceTotal - paidAmount);
        const dueDays = this.dateToUtcDays(invoice.dueDate);

        const daysOverdue = dueDays === null
          ? 0
          : Math.max(0, asOf - dueDays);

        const current = dueDays !== null && dueDays >= asOf
          ? balanceDue
          : 0;

        return {
          invoiceId: invoice.id,
          invoiceNumber: invoice.invoiceNumber,
          customerId: invoice.customerId,
          customerName: 'Unknown customer',
          invoiceDate: invoice.invoiceDate,
          dueDate: invoice.dueDate,
          invoiceTotal,
          paidAmount,
          balanceDue,
          daysOverdue,
          current,
          days1To30: daysOverdue >= 1 && daysOverdue <= 30 ? balanceDue : 0,
          days31To60: daysOverdue >= 31 && daysOverdue <= 60 ? balanceDue : 0,
          days61To90: daysOverdue >= 61 && daysOverdue <= 90 ? balanceDue : 0,
          over90Days: daysOverdue > 90 ? balanceDue : 0
        };
      })
      .filter(row => row.balanceDue > 0.009)
      .sort((a, b) =>
        a.customerName.localeCompare(b.customerName) ||
        a.dueDate.localeCompare(b.dueDate)
      );
  });

  readonly filteredRows = computed(() => {
    const term = this.searchTerm().trim().toLowerCase();

    if (!term) {
      return this.allRows();
    }

    return this.allRows().filter(row =>
      row.customerName.toLowerCase().includes(term) ||
      row.invoiceNumber.toLowerCase().includes(term)
    );
  });

  readonly totalOutstanding = computed(() =>
    this.filteredRows().reduce((sum, row) => sum + row.balanceDue, 0)
  );

  readonly totalCurrent = computed(() =>
    this.filteredRows().reduce((sum, row) => sum + row.current, 0)
  );

  readonly total1To30 = computed(() =>
    this.filteredRows().reduce((sum, row) => sum + row.days1To30, 0)
  );

  readonly total31To60 = computed(() =>
    this.filteredRows().reduce((sum, row) => sum + row.days31To60, 0)
  );

  readonly total61To90 = computed(() =>
    this.filteredRows().reduce((sum, row) => sum + row.days61To90, 0)
  );

  readonly totalOver90 = computed(() =>
    this.filteredRows().reduce((sum, row) => sum + row.over90Days, 0)
  );

  readonly customerCount = computed(() =>
    new Set(this.filteredRows().map(row => row.customerId)).size
  );

  readonly invoiceCount = computed(() => this.filteredRows().length);

  updateAsOfDate(value: string): void {
    this.asOfDate.set(value);
  }

  updateSearch(value: string): void {
    this.searchTerm.set(value);
  }

  clearFilters(): void {
    this.searchTerm.set('');
    this.asOfDate.set(new Date().toISOString().slice(0, 10));
  }

  exportCsv(): void {
    const headers = [
      'Customer',
      'Invoice Number',
      'Invoice Date',
      'Due Date',
      'Invoice Total',
      'Paid',
      'Balance Due',
      'Days Overdue',
      'Current',
      '1-30 Days',
      '31-60 Days',
      '61-90 Days',
      'Over 90 Days'
    ];

    const rows = this.filteredRows().map(row => [
      row.customerName,
      row.invoiceNumber,
      row.invoiceDate,
      row.dueDate,
      row.invoiceTotal.toFixed(2),
      row.paidAmount.toFixed(2),
      row.balanceDue.toFixed(2),
      String(row.daysOverdue),
      row.current.toFixed(2),
      row.days1To30.toFixed(2),
      row.days31To60.toFixed(2),
      row.days61To90.toFixed(2),
      row.over90Days.toFixed(2)
    ]);

    const escapeCsv = (value: string) =>
      `"${value.replace(/"/g, '""')}"`;

    const csv = [
      headers.map(escapeCsv).join(','),
      ...rows.map(row => row.map(value => escapeCsv(String(value))).join(','))
    ].join('\n');

    const blob = new Blob([csv], {
      type: 'text/csv;charset=utf-8;'
    });

    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');

    link.href = url;
    link.download = `receivables-aging-${this.asOfDate()}.csv`;
    link.click();

    URL.revokeObjectURL(url);
  }

  private dateToUtcDays(value: string): number | null {
    if (!value) {
      return null;
    }

    const parts = value.split('-').map(Number);

    if (
      parts.length !== 3 ||
      parts.some(part => !Number.isInteger(part))
    ) {
      return null;
    }

    const [year, month, day] = parts;
    const timestamp = Date.UTC(year, month - 1, day);
    const date = new Date(timestamp);

    if (
      date.getUTCFullYear() !== year ||
      date.getUTCMonth() !== month - 1 ||
      date.getUTCDate() !== day
    ) {
      return null;
    }

    return Math.floor(timestamp / 86400000);
  }
}
