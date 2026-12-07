
import { CommonModule } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { CustomerService } from '../services/customer.service';
import { InvoiceService } from '../services/invoice.service';
import { ReceiptService } from '../services/receipt.service';
import { AccountingDataService } from '../services/accounting-data.service';

import { CustomerCreditNote } from '../customer-credit-note/customer-credit-note.component';

export type CustomerRefundStatus = 'Draft' | 'Paid' | 'Void';

export type CustomerRefundMethod =
  | 'Cash'
  | 'Bank Transfer'
  | 'Card'
  | 'Cheque'
  | 'Other';

export interface CustomerRefund {
  id: string;
  refundNumber: string;
  customerId: string;
  creditNoteId: string;
  invoiceId: string;
  refundDate: string;
  amount: number;
  paymentMethod: CustomerRefundMethod;
  reference: string;
  notes: string;
  status: CustomerRefundStatus;
  createdAt: string;
}

@Component({
  selector: 'app-customer-refunds',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './customer-refund.component.html'
})
export class CustomerRefundComponent {
  private customerService = inject(CustomerService);
  private invoiceService = inject(InvoiceService);
  private receiptService = inject(ReceiptService);
  private accountingService = inject(AccountingDataService);

  private readonly storageKey = 'accounting_customer_refunds';
  private readonly creditNoteStorageKey = 'accounting_customer_credit_notes';

  customers = this.customerService.customers;
  invoices = this.invoiceService.invoices;
  receipts = this.receiptService.receipts;

  creditNotes = signal<CustomerCreditNote[]>(this.loadCreditNotes());
  refunds = signal<CustomerRefund[]>(this.loadRefunds());

  // Form fields
  refundDate = signal(new Date().toISOString().slice(0, 10));
  customerId = signal<string | null>(null);
  creditNoteId = signal<string | null>(null);
  amount = signal(0);
  paymentMethod = signal<CustomerRefundMethod>('Bank Transfer');
  reference = signal('');
  notes = signal('');

  // Filters
  searchTerm = signal('');
  selectedStatus = signal<'All' | CustomerRefundStatus>('All');

  // UI state
  showForm = signal(false);
  errorMessage = signal('');
  successMessage = signal('');

  selectedCustomer = computed(() => {
    const id = this.customerId();

    if (!id) return null;

    return this.customers().find(customer => customer.id === id) ?? null;
  });

  selectedCreditNote = computed(() => {
    const id = this.creditNoteId();

    if (!id) return null;

    return this.creditNotes().find(note => note.id === id) ?? null;
  });

  customerCreditNotes = computed(() => {
    const id = this.customerId();

    if (!id) return [];

    return this.creditNotes().filter(note =>
      note.customerId === id &&
      note.status === 'Issued' &&
      this.remainingRefundableAmount(note) > 0
    );
  });

  selectedInvoice = computed(() => {
    const note = this.selectedCreditNote();

    if (!note) return null;

    return this.invoiceService.getInvoice(note.invoiceId) ?? null;
  });

  selectedNotePaidAmount = computed(() => {
    const note = this.selectedCreditNote();

    return note ? this.invoicePaidAmount(note.invoiceId) : 0;
  });

  selectedNoteRefundableAmount = computed(() => {
    const note = this.selectedCreditNote();

    return note ? this.remainingRefundableAmount(note) : 0;
  });

  totalRefunds = computed(() =>
    this.refunds().filter(refund => refund.status !== 'Void').length
  );

  totalPaidAmount = computed(() =>
    this.refunds()
      .filter(refund => refund.status === 'Paid')
      .reduce((total, refund) => total + refund.amount, 0)
  );

  totalDraftAmount = computed(() =>
    this.refunds()
      .filter(refund => refund.status === 'Draft')
      .reduce((total, refund) => total + refund.amount, 0)
  );

  totalVoidedAmount = computed(() =>
    this.refunds()
      .filter(refund => refund.status === 'Void')
      .reduce((total, refund) => total + refund.amount, 0)
  );

  filteredRefunds = computed(() => {
    const search = this.searchTerm().trim().toLowerCase();
    const status = this.selectedStatus();

    return this.refunds()
      .filter(refund => {
        const customer = this.customers().find(
          item => item.id === refund.customerId
        );

        const matchesSearch =
          !search ||
          refund.refundNumber.toLowerCase().includes(search) ||
          refund.reference.toLowerCase().includes(search) ||
          refund.notes.toLowerCase().includes(search) ||
          (customer?.name.toLowerCase().includes(search) ?? false) ||
          this.creditNoteNumber(refund.creditNoteId).toLowerCase().includes(search);

        const matchesStatus =
          status === 'All' || refund.status === status;

        return matchesSearch && matchesStatus;
      })
      .sort((a, b) =>
        b.refundDate.localeCompare(a.refundDate) ||
        b.createdAt.localeCompare(a.createdAt)
      );
  });

  getNextRefundNumber(): string {
    const highest = this.refunds().reduce((max, refund) => {
      const match = refund.refundNumber.match(/(\d+)$/);

      return match ? Math.max(max, Number(match[1])) : max;
    }, 0);

    return `CR-${String(highest + 1).padStart(5, '0')}`;
  }

  customerName(customerId: string): string {
    return this.customers().find(
      customer => customer.id === customerId
    )?.name ?? 'Unknown Customer';
  }

  creditNoteNumber(creditNoteId: string): string {
    return this.creditNotes().find(
      note => note.id === creditNoteId
    )?.creditNoteNumber ?? 'Unknown Credit Note';
  }

  invoiceNumber(invoiceId: string): string {
    return this.invoices().find(
      invoice => invoice.id === invoiceId
    )?.invoiceNumber ?? 'Unknown Invoice';
  }

  invoicePaidAmount(invoiceId: string): number {
    return this.roundMoney(
      this.receipts()
        .filter(receipt => receipt.invoiceId === invoiceId)
        .reduce((total, receipt) => total + Number(receipt.amount), 0)
    );
  }

  private getReservedForCreditNote(
    creditNoteId: string,
    excludeRefundId?: string
  ): number {
    return this.refunds()
      .filter(refund =>
        refund.creditNoteId === creditNoteId &&
        refund.status !== 'Void' &&
        refund.id !== excludeRefundId
      )
      .reduce((total, refund) => total + refund.amount, 0);
  }

  private getReservedForInvoice(
    invoiceId: string,
    excludeRefundId?: string
  ): number {
    return this.refunds()
      .filter(refund =>
        refund.invoiceId === invoiceId &&
        refund.status !== 'Void' &&
        refund.id !== excludeRefundId
      )
      .reduce((total, refund) => total + refund.amount, 0);
  }

  remainingRefundableAmount(
    note: CustomerCreditNote,
    excludeRefundId?: string
  ): number {
    if (note.status !== 'Issued') return 0;

    const noteRemaining =
      note.amount -
      this.getReservedForCreditNote(note.id, excludeRefundId);

    const invoiceRemaining =
      this.invoicePaidAmount(note.invoiceId) -
      this.getReservedForInvoice(note.invoiceId, excludeRefundId);

    return this.roundMoney(
      Math.max(0, Math.min(noteRemaining, invoiceRemaining))
    );
  }

  openForm(): void {
    this.resetForm();
    this.showForm.set(true);
  }

  closeForm(): void {
    this.showForm.set(false);
    this.errorMessage.set('');
  }

  updateCustomer(value: string | null): void {
    this.customerId.set(value || null);
    this.creditNoteId.set(null);
    this.amount.set(0);
    this.errorMessage.set('');
  }

  updateCreditNote(value: string | null): void {
    this.creditNoteId.set(value || null);
    this.amount.set(0);
    this.errorMessage.set('');
  }

  updateRefundDate(value: string): void {
    this.refundDate.set(value);
  }

  updateAmount(value: number | string): void {
    const parsed = Number(value);
    this.amount.set(Number.isFinite(parsed) ? parsed : 0);
  }

  updatePaymentMethod(value: CustomerRefundMethod): void {
    this.paymentMethod.set(value);
  }

  updateReference(value: string): void {
    this.reference.set(value);
  }

  updateNotes(value: string): void {
    this.notes.set(value);
  }

  saveRefund(status: 'Draft' | 'Paid'): void {
    this.errorMessage.set('');
    this.successMessage.set('');

    const customer = this.selectedCustomer();
    const note = this.selectedCreditNote();
    const refundAmount = this.roundMoney(Number(this.amount()));

    if (!customer || !this.customerId()) {
      this.errorMessage.set('Please select a customer.');
      return;
    }

    if (!note || !this.creditNoteId()) {
      this.errorMessage.set('Please select an issued customer credit note.');
      return;
    }

    if (note.customerId !== customer.id || note.status !== 'Issued') {
      this.errorMessage.set('The selected credit note is not valid for this customer.');
      return;
    }

    if (!this.refundDate()) {
      this.errorMessage.set('Please select a refund date.');
      return;
    }

    if (!Number.isFinite(refundAmount) || refundAmount <= 0) {
      this.errorMessage.set('Enter a valid refund amount.');
      return;
    }

    const available = this.remainingRefundableAmount(note);

    if (refundAmount > available) {
      this.errorMessage.set(
        `The refund exceeds the remaining refundable balance of ${available.toFixed(2)}.`
      );
      return;
    }

    const refund: CustomerRefund = {
      id: crypto.randomUUID(),
      refundNumber: this.getNextRefundNumber(),
      customerId: customer.id,
      creditNoteId: note.id,
      invoiceId: note.invoiceId,
      refundDate: this.refundDate(),
      amount: refundAmount,
      paymentMethod: this.paymentMethod(),
      reference: this.reference().trim(),
      notes: this.notes().trim(),
      status,
      createdAt: new Date().toISOString()
    };

    const previousRefunds = this.refunds();

    this.refunds.update(refunds => [...refunds, refund]);

    try {
      this.persistRefunds();

      if (status === 'Paid') {
        this.postRefundToLedger(refund);
      }
    } catch (error) {
      this.refunds.set(previousRefunds);

      try {
        this.persistRefunds();
      } catch (rollbackError) {
        console.error('Unable to roll back customer refund:', rollbackError);
      }

      this.errorMessage.set(
        error instanceof Error
          ? error.message
          : 'Unable to save the customer refund.'
      );

      return;
    }

    this.successMessage.set(
      `${refund.refundNumber} saved successfully as ${status}.`
    );

    this.resetForm();
    this.showForm.set(false);
  }

  updateRefundStatus(
    refundId: string,
    status: 'Paid' | 'Void'
  ): void {
    this.errorMessage.set('');
    this.successMessage.set('');

    const refund = this.refunds().find(item => item.id === refundId);

    if (!refund) return;

    if (refund.status !== 'Draft') {
      this.errorMessage.set(
        'Only draft refunds can be marked as paid or voided.'
      );
      return;
    }

    if (status === 'Paid') {
      const note = this.creditNotes().find(
        item => item.id === refund.creditNoteId
      );

      if (!note || note.status !== 'Issued') {
        this.errorMessage.set('The related credit note is no longer available.');
        return;
      }

      const available = this.remainingRefundableAmount(note, refund.id);

      if (refund.amount > available) {
        this.errorMessage.set(
          `This refund exceeds the remaining refundable balance of ${available.toFixed(2)}.`
        );
        return;
      }
    }

    const previousRefunds = this.refunds();

    this.refunds.update(refunds =>
      refunds.map(item =>
        item.id === refundId ? { ...item, status } : item
      )
    );

    try {
      this.persistRefunds();

      if (status === 'Paid') {
        this.postRefundToLedger({ ...refund, status: 'Paid' });
      }
    } catch (error) {
      this.refunds.set(previousRefunds);

      try {
        this.persistRefunds();
      } catch (rollbackError) {
        console.error('Unable to roll back refund status:', rollbackError);
      }

      this.errorMessage.set(
        error instanceof Error
          ? error.message
          : 'Unable to update the customer refund.'
      );

      return;
    }

    this.successMessage.set(`${refund.refundNumber} updated to ${status}.`);
  }

  deleteDraft(refundId: string): void {
    const refund = this.refunds().find(item => item.id === refundId);

    if (!refund || refund.status !== 'Draft') return;

    const previousRefunds = this.refunds();

    this.refunds.update(refunds =>
      refunds.filter(item => item.id !== refundId)
    );

    try {
      this.persistRefunds();
      this.successMessage.set(`${refund.refundNumber} deleted successfully.`);
    } catch {
      this.refunds.set(previousRefunds);
      this.errorMessage.set('Unable to delete the draft refund.');
    }
  }

  private postRefundToLedger(refund: CustomerRefund): void {
    const alreadyPosted = this.accountingService
      .journalEntries()
      .some(entry =>
        entry.sourceType === 'CustomerRefund' &&
        entry.sourceId === refund.id
      );

    if (alreadyPosted) return;

    const receivablesAccount = this.accountingService.getAccount('1101');

    const cashAccountCode =
      refund.paymentMethod === 'Cash'
        ? '1001'
        : refund.paymentMethod === 'Card'
          ? '1020'
          : '1010';

    const paymentAccount = this.accountingService.getAccount(cashAccountCode);

    if (!receivablesAccount || !paymentAccount) {
      throw new Error(
        'Required accounts are missing. Check Accounts Receivable and the selected payment account.'
      );
    }

    this.accountingService.saveEntry({
      date: refund.refundDate,
      reference: refund.refundNumber,
      description: `Customer refund ${refund.refundNumber}`,
      status: 'Posted',
      sourceType: 'CustomerRefund',
      sourceId: refund.id,
      lines: [
        {
          accountCode: '1101',
          description: `Customer refund - ${refund.refundNumber}`,
          debit: refund.amount,
          credit: 0
        },
        {
          accountCode: cashAccountCode,
          description: `${refund.paymentMethod} refund - ${refund.refundNumber}`,
          debit: 0,
          credit: refund.amount
        }
      ]
    });
  }

  updateSearch(value: string): void {
    this.searchTerm.set(value);
  }

  updateStatus(value: 'All' | CustomerRefundStatus): void {
    this.selectedStatus.set(value);
  }

  clearFilters(): void {
    this.searchTerm.set('');
    this.selectedStatus.set('All');
  }

  resetForm(): void {
    this.refundDate.set(new Date().toISOString().slice(0, 10));
    this.customerId.set(null);
    this.creditNoteId.set(null);
    this.amount.set(0);
    this.paymentMethod.set('Bank Transfer');
    this.reference.set('');
    this.notes.set('');
    this.errorMessage.set('');
  }

  exportCsv(): void {
    const rows = [
      [
        'Refund Number',
        'Date',
        'Customer',
        'Credit Note',
        'Invoice',
        'Payment Method',
        'Reference',
        'Amount',
        'Status',
        'Notes'
      ],
      ...this.filteredRefunds().map(refund => [
        refund.refundNumber,
        refund.refundDate,
        this.customerName(refund.customerId),
        this.creditNoteNumber(refund.creditNoteId),
        this.invoiceNumber(refund.invoiceId),
        refund.paymentMethod,
        refund.reference,
        refund.amount.toFixed(2),
        refund.status,
        refund.notes
      ])
    ];

    const csv = rows
      .map(row =>
        row.map(value =>
          `"${String(value ?? '').replace(/"/g, '""')}"`
        ).join(',')
      )
      .join('\n');

    const blob = new Blob([csv], { type: 'text/csv;charset=utf-8;' });
    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');

    link.href = url;
    link.download = 'customer-refunds.csv';
    link.click();

    URL.revokeObjectURL(url);
  }

  private roundMoney(value: number): number {
    return Math.round((value + Number.EPSILON) * 100) / 100;
  }

  private loadCreditNotes(): CustomerCreditNote[] {
    try {
      const stored = localStorage.getItem(this.creditNoteStorageKey);

      if (!stored) return [];

      const parsed: unknown = JSON.parse(stored);

      return Array.isArray(parsed) ? parsed as CustomerCreditNote[] : [];
    } catch (error) {
      console.error('Unable to load customer credit notes:', error);
      return [];
    }
  }

  private loadRefunds(): CustomerRefund[] {
    try {
      const stored = localStorage.getItem(this.storageKey);

      if (!stored) return [];

      const parsed: unknown = JSON.parse(stored);

      return Array.isArray(parsed) ? parsed as CustomerRefund[] : [];
    } catch (error) {
      console.error('Unable to load customer refunds:', error);
      return [];
    }
  }

  private persistRefunds(): void {
    try {
      localStorage.setItem(this.storageKey, JSON.stringify(this.refunds()));
    } catch (error) {
      console.error('Unable to save customer refunds:', error);
      throw new Error('Could not save customer refunds to local storage.');
    }
  }
}
