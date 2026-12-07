
import { CommonModule } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { CustomerService } from '../services/customer.service';
import {
  InvoiceService,
  SalesInvoice
} from '../services/invoice.service';
import {
  CustomerReceipt,
  ReceiptService
} from '../services/receipt.service';

@Component({
  selector: 'app-customer-receipts',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './customer-receipts.component.html'
})
export class CustomerReceiptsComponent {
  private customerService = inject(CustomerService);
  private invoiceService = inject(InvoiceService);
  private receiptService = inject(ReceiptService);

  customers = this.customerService.activeCustomers;
  receipts = this.receiptService.receipts;
  invoices = this.invoiceService.invoices;

  searchTerm = signal('');
  showForm = signal(false);
  errorMessage = signal('');
  successMessage = signal('');

  // GUID-based invoice ID.
  invoiceId = signal<string | null>(null);

  receiptDate = signal(new Date().toISOString().slice(0, 10));
  amount = signal<number>(0);
  paymentMethod = signal<CustomerReceipt['paymentMethod']>('Bank Transfer');
  reference = signal('');
  notes = signal('');

  // Outstanding invoices available for receipt recording.
  invoiceOptions = computed(() =>
    this.invoices().filter(invoice =>
      (invoice.status === 'Issued' ||
        invoice.status === 'Partially Paid') &&
      this.receiptService.getBalanceDue(invoice) > 0.001
    )
  );

  // Find the selected invoice using its GUID.
  selectedInvoice = computed(() => {
    const id = this.invoiceId();

    if (!id) {
      return null;
    }

    return this.invoices().find(invoice => invoice.id === id) ?? null;
  });

  // Find the selected customer's name from the customer signal.
  selectedCustomerName = computed(() => {
    const invoice = this.selectedInvoice();

    if (!invoice) {
      return '';
    }

    return this.customers().find(
      customer => customer.id === invoice.customerId
    )?.name ?? 'Customer unavailable';
  });

  // Remaining balance of the selected invoice.
  invoiceBalance = computed(() => {
    const invoice = this.selectedInvoice();

    return invoice
      ? this.receiptService.getBalanceDue(invoice)
      : 0;
  });

  // Receipt list with invoice and customer display information.
  receiptRows = computed(() =>
    this.receipts().map(receipt => {
      const invoice = this.invoices().find(
        invoice => invoice.id === receipt.invoiceId
      );

      const customer = this.customers().find(
        customer => customer.id === receipt.customerId
      );

      return {
        ...receipt,
        invoiceNumber: invoice?.invoiceNumber ?? 'Invoice unavailable',
        customerName: customer?.name ?? 'Customer unavailable'
      };
    })
  );

  // Search receipts.
  filteredReceipts = computed(() => {
    const term = this.searchTerm().trim().toLowerCase();

    if (!term) {
      return this.receiptRows();
    }

    return this.receiptRows().filter(receipt =>
      [
        receipt.receiptNumber,
        receipt.invoiceNumber,
        receipt.customerName,
        receipt.reference,
        receipt.paymentMethod
      ].some(value =>
        String(value ?? '').toLowerCase().includes(term)
      )
    );
  });

  // Summary calculations.
  totalReceipts = computed(() => this.receipts().length);

  totalReceived = computed(() =>
    this.receipts().reduce(
      (total, receipt) => total + Number(receipt.amount || 0),
      0
    )
  );

  outstandingTotal = computed(() =>
    this.invoices()
      .filter(invoice =>
        invoice.status === 'Issued' ||
        invoice.status === 'Partially Paid'
      )
      .reduce(
        (total, invoice) =>
          total + this.receiptService.getBalanceDue(invoice),
        0
      )
  );

  // Open receipt form.
  openForm(): void {
    this.resetForm();

    const firstInvoice = this.invoiceOptions()[0];

    this.invoiceId.set(firstInvoice?.id ?? null);

    this.showForm.set(true);
  }

  // Close receipt form.
  closeForm(): void {
    this.showForm.set(false);
    this.errorMessage.set('');
  }

  // Save customer receipt.
  saveReceipt(): void {
    this.errorMessage.set('');
    this.successMessage.set('');

    const selectedInvoiceId = this.invoiceId();

    if (!selectedInvoiceId) {
      this.errorMessage.set('Please select an outstanding invoice.');
      return;
    }

    if (!this.receiptDate()) {
      this.errorMessage.set('Please select a receipt date.');
      return;
    }

    if (!Number.isFinite(this.amount()) || this.amount() <= 0) {
      this.errorMessage.set('Please enter a valid receipt amount.');
      return;
    }

    try {
      const invoice = this.selectedInvoice();

      if (!invoice) {
        throw new Error('The selected invoice could not be found.');
      }

      const balanceDue = this.receiptService.getBalanceDue(invoice);

      if (this.amount() > balanceDue + 0.001) {
        throw new Error(
          'Receipt amount cannot exceed the outstanding invoice balance.'
        );
      }

      const receipt = this.receiptService.recordReceipt({
        invoiceId: invoice.id,
        customerId: invoice.customerId,
        receiptDate: this.receiptDate(),
        amount: Number(this.amount()),
        paymentMethod: this.paymentMethod(),
        reference: this.reference().trim(),
        notes: this.notes().trim()
      });

      this.successMessage.set(
        `Receipt ${receipt.receiptNumber} recorded successfully.`
      );

      this.closeForm();
      this.resetForm();

    } catch (error) {
      this.errorMessage.set(
        error instanceof Error
          ? error.message
          : 'Unable to record the receipt.'
      );
    }
  }

  // Search update.
  updateSearch(value: string): void {
    this.searchTerm.set(value);
  }

  // Invoice selection update using GUID string.
  updateInvoice(value: string | null): void {
    this.invoiceId.set(value || null);
    this.amount.set(0);
  }

  // Amount update.
  updateAmount(value: string | number): void {
    this.amount.set(Number(value));
  }

  // Receipt date update.
  updateReceiptDate(value: string): void {
    this.receiptDate.set(value);
  }

  // Payment method update.
  updatePaymentMethod(
    value: CustomerReceipt['paymentMethod']
  ): void {
    this.paymentMethod.set(value);
  }

  // Reference update.
  updateReference(value: string): void {
    this.reference.set(value);
  }

  // Notes update.
  updateNotes(value: string): void {
    this.notes.set(value);
  }

  // Reset receipt form.
  private resetForm(): void {
    this.invoiceId.set(null);
    this.receiptDate.set(new Date().toISOString().slice(0, 10));
    this.amount.set(0);
    this.paymentMethod.set('Bank Transfer');
    this.reference.set('');
    this.notes.set('');
    this.errorMessage.set('');
  }

  // Customer name helper.
  customerServiceName(customerId: string): string {
    return this.customers().find(
      customer => customer.id === customerId
    )?.name ?? 'Customer unavailable';
  }

  // Invoice total helper.
  invoiceServiceTotal(invoice: SalesInvoice): number {
    return this.invoiceService.calculateTotal(invoice);
  }
}
