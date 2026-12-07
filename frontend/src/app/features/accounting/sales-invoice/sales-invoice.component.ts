
import { CommonModule } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { CustomerService } from '../services/customer.service';
import {
  InvoiceLine,
  InvoiceService,
  InvoiceStatus,
  SalesInvoice
} from '../services/invoice.service';
import { LucideCircleAlert, LucideFileText, LucideListFilter, LucidePlus, LucideSearch, LucideSend, LucideTrash2, LucideWallet, LucideX } from '@lucide/angular';

@Component({
  selector: 'app-sales-invoice',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    LucidePlus,
    LucideFileText,
    LucideWallet,
    LucideListFilter,
    LucideSearch,
    LucideX,
    LucideCircleAlert,
    LucideTrash2,
    LucideSend,
  ],
  templateUrl: './sales-invoice.component.html'
})
export class SalesInvoiceComponent {
  private customerService = inject(CustomerService);
  private invoiceService = inject(InvoiceService);

  customers = this.customerService.activeCustomers;
  invoices = this.invoiceService.invoices;

  invoiceDate = signal(new Date().toISOString().slice(0, 10));

  dueDate = signal(
    new Date(Date.now() + 30 * 86400000).toISOString().slice(0, 10)
  );

  // Customer IDs are GUID strings.
  customerId = signal<string | null>(null);

  description = signal('');

  lines = signal<InvoiceLine[]>([
    {
      description: '',
      quantity: 1,
      unitPrice: 0,
      taxRate: 5
    }
  ]);

  searchTerm = signal('');
  selectedStatus = signal<'All' | InvoiceStatus>('All');

  showForm = signal(false);
  errorMessage = signal('');

  // Filter invoices by invoice number, customer name and status.
  filteredInvoices = computed(() => {
    const search = this.searchTerm().trim().toLowerCase();
    const status = this.selectedStatus();

    return this.invoices().filter(invoice => {
      const customer = this.customers().find(
        customer => customer.id === invoice.customerId
      );

      const matchesSearch =
        !search ||
        invoice.invoiceNumber.toLowerCase().includes(search) ||
        (customer?.name.toLowerCase().includes(search) ?? false);

      const matchesStatus =
        status === 'All' || invoice.status === status;

      return matchesSearch && matchesStatus;
    });
  });

  // Invoice calculations.
  subtotal = computed(() =>
    this.lines().reduce(
      (total, line) =>
        total +
        Number(line.quantity || 0) * Number(line.unitPrice || 0),
      0
    )
  );

  taxTotal = computed(() =>
    this.lines().reduce(
      (total, line) =>
        total +
        (
          Number(line.quantity || 0) *
          Number(line.unitPrice || 0) *
          Number(line.taxRate || 0)
        ) / 100,
      0
    )
  );

  grandTotal = computed(() => this.subtotal() + this.taxTotal());

  outstandingTotal = computed(() =>
    this.invoices()
      .filter(
        invoice =>
          invoice.status === 'Issued' ||
          invoice.status === 'Partially Paid'
      )
      .reduce(
        (total, invoice) =>
          total + this.invoiceService.calculateTotal(invoice),
        0
      )
  );

  // Invoice line operations.
  addLine(): void {
    this.lines.update(lines => [
      ...lines,
      {
        description: '',
        quantity: 1,
        unitPrice: 0,
        taxRate: 5
      }
    ]);
  }

  removeLine(index: number): void {
    this.lines.update(lines => {
      if (lines.length <= 1) {
        return lines;
      }

      return lines.filter((_, i) => i !== index);
    });
  }

  updateLine(
    index: number,
    field: keyof InvoiceLine,
    value: string | number
  ): void {
    this.lines.update(lines =>
      lines.map((line, i) =>
        i === index
          ? {
            ...line,
            [field]: value
          }
          : line
      )
    );
  }

  // Form operations.
  openForm(): void {
    this.resetForm();
    this.showForm.set(true);
  }

  closeForm(): void {
    this.showForm.set(false);
    this.errorMessage.set('');
  }

  resetForm(): void {
    this.invoiceDate.set(new Date().toISOString().slice(0, 10));

    this.dueDate.set(
      new Date(Date.now() + 30 * 86400000)
        .toISOString()
        .slice(0, 10)
    );

    this.customerId.set(null);
    this.description.set('');

    this.lines.set([
      {
        description: '',
        quantity: 1,
        unitPrice: 0,
        taxRate: 5
      }
    ]);

    this.errorMessage.set('');
  }

  // Save invoice as Draft or Issued.
  saveInvoice(status: 'Draft' | 'Issued'): void {
    this.errorMessage.set('');

    if (!this.customerId()) {
      this.errorMessage.set('Please select a customer.');
      return;
    }

    if (!this.invoiceDate() || !this.dueDate()) {
      this.errorMessage.set('Invoice date and due date are required.');
      return;
    }

    if (this.dueDate() < this.invoiceDate()) {
      this.errorMessage.set(
        'Due date cannot be earlier than invoice date.'
      );
      return;
    }

    const invoiceLines = this.lines();

    if (invoiceLines.length === 0) {
      this.errorMessage.set('Please add at least one invoice line.');
      return;
    }

    const invalidLine = invoiceLines.some(line =>
      !line.description.trim() ||
      !Number.isFinite(Number(line.quantity)) ||
      Number(line.quantity) <= 0 ||
      !Number.isFinite(Number(line.unitPrice)) ||
      Number(line.unitPrice) < 0 ||
      !Number.isFinite(Number(line.taxRate)) ||
      Number(line.taxRate) < 0
    );

    if (invalidLine) {
      this.errorMessage.set(
        'Please complete all invoice lines with valid quantities, prices and tax rates.'
      );
      return;
    }

    if (status === 'Issued' && this.grandTotal() <= 0) {
      this.errorMessage.set(
        'An invoice must have a total greater than zero before it can be issued.'
      );
      return;
    }

    const invoiceNumber =
      this.invoiceService.getNextInvoiceNumber();

    this.invoiceService.saveInvoice({
      invoiceNumber,
      customerId: this.customerId() || '',
      invoiceDate: this.invoiceDate(),
      dueDate: this.dueDate(),
      description: this.description().trim(),
      lines: invoiceLines.map(line => ({
        ...line,
        quantity: Number(line.quantity),
        unitPrice: Number(line.unitPrice),
        taxRate: Number(line.taxRate)
      })),
      status
    });

    this.closeForm();
  }

  // Display helpers.
  customerName(customerId: string): string {
    return (
      this.customers().find(customer => customer.id === customerId)?.name ??
      'Unknown Customer'
    );
  }

  invoiceTotal(invoice: SalesInvoice): number {
    return this.invoiceService.calculateTotal(invoice);
  }

  // Filter updates.
  updateSearch(value: string): void {
    this.searchTerm.set(value);
  }

  updateStatus(value: 'All' | InvoiceStatus): void {
    this.selectedStatus.set(value);
  }
}
