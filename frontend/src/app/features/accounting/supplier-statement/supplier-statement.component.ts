
import { CommonModule } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { SupplierService } from '../services/supplier.service';
import { PurchaseBillService } from '../services/purchase-bill.service';
import { SupplierPaymentService } from '../services/supplier-payment.service';

interface SupplierStatementTransaction {
  id: string;
  date: string;
  reference: string;
  type: 'Bill' | 'Payment';
  description: string;
  debit: number;
  credit: number;
}

interface SupplierStatementRow extends SupplierStatementTransaction {
  balance: number;
}

@Component({
  selector: 'app-supplier-statement',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './supplier-statement.component.html'
})
export class SupplierStatementComponent {
  private readonly supplierService = inject(SupplierService);
  private readonly billService = inject(PurchaseBillService);
  private readonly paymentService = inject(SupplierPaymentService);

  readonly suppliers = this.supplierService.activeSuppliers;

  readonly selectedSupplierId = signal<number | null>(null);
  readonly startDate = signal('');
  readonly endDate = signal('');

  readonly selectedSupplier = computed(() => {
    const id = this.selectedSupplierId();

    return id === null
      ? null
      : this.supplierService.getSupplier(id) ?? null;
  });

  readonly allTransactions = computed<SupplierStatementTransaction[]>(() => {
    const supplierId = this.selectedSupplierId();

    if (supplierId === null) {
      return [];
    }

    const billTransactions: SupplierStatementTransaction[] =
      this.billService.bills()
        .filter(bill =>
          bill.supplierId === supplierId &&
          bill.status === 'Posted'
        )
        .map(bill => ({
          id: `bill-${bill.id}`,
          date: bill.billDate,
          reference: bill.billNumber,
          type: 'Bill',
          description: bill.description || 'Purchase bill',
          debit: 0,
          credit: this.billService.calculateTotal(bill)
        }));

    const paymentTransactions: SupplierStatementTransaction[] =
      this.paymentService.payments()
        .filter(payment => payment.supplierId === supplierId)
        .map(payment => ({
          id: `payment-${payment.id}`,
          date: payment.paymentDate,
          reference: payment.paymentNumber,
          type: 'Payment',
          description: payment.notes || `Supplier payment - ${payment.paymentMethod}`,
          debit: payment.amount,
          credit: 0
        }));

    return [...billTransactions, ...paymentTransactions].sort((a, b) =>
      a.date.localeCompare(b.date) ||
      (a.type === 'Bill' ? -1 : 1) ||
      a.reference.localeCompare(b.reference)
    );
  });

  readonly openingBalance = computed(() => {
    const supplier = this.selectedSupplier();

    if (!supplier) {
      return 0;
    }

    const periodStart = this.startDate();

    if (!periodStart) {
      return supplier.openingBalance;
    }

    return this.allTransactions()
      .filter(transaction => transaction.date < periodStart)
      .reduce(
        (balance, transaction) =>
          balance + transaction.credit - transaction.debit,
        supplier.openingBalance
      );
  });

  readonly filteredTransactions = computed(() => {
    const start = this.startDate();
    const end = this.endDate();

    return this.allTransactions().filter(transaction => {
      const afterStart = !start || transaction.date >= start;
      const beforeEnd = !end || transaction.date <= end;

      return afterStart && beforeEnd;
    });
  });

  readonly statementRows = computed<SupplierStatementRow[]>(() => {
    let balance = this.openingBalance();

    return this.filteredTransactions().map(transaction => {
      balance += transaction.credit - transaction.debit;

      return {
        ...transaction,
        balance
      };
    });
  });

  readonly totalBills = computed(() =>
    this.filteredTransactions()
      .filter(transaction => transaction.type === 'Bill')
      .reduce((total, transaction) => total + transaction.credit, 0)
  );

  readonly totalPayments = computed(() =>
    this.filteredTransactions()
      .filter(transaction => transaction.type === 'Payment')
      .reduce((total, transaction) => total + transaction.debit, 0)
  );

  readonly closingBalance = computed(() =>
    this.openingBalance() + this.totalBills() - this.totalPayments()
  );

  readonly transactionCount = computed(() =>
    this.filteredTransactions().length
  );

  updateSupplier(value: number | string): void {
    this.selectedSupplierId.set(value === '' ? null : Number(value));
  }

  updateStartDate(value: string): void {
    this.startDate.set(value);
  }

  updateEndDate(value: string): void {
    this.endDate.set(value);
  }

  clearFilters(): void {
    this.startDate.set('');
    this.endDate.set('');
  }

  exportCsv(): void {
    const supplier = this.selectedSupplier();

    if (!supplier) {
      return;
    }

    const headers = [
      'Date',
      'Reference',
      'Type',
      'Description',
      'Debit',
      'Credit',
      'Balance'
    ];

    const rows = this.statementRows().map(row => [
      row.date,
      row.reference,
      row.type,
      row.description,
      row.debit.toFixed(2),
      row.credit.toFixed(2),
      row.balance.toFixed(2)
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
    link.download = `supplier-statement-${supplier.code}.csv`;
    link.click();

    URL.revokeObjectURL(url);
  }
}
