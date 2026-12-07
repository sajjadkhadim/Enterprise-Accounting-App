
import { CommonModule } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { SupplierService } from '../services/supplier.service';
import { AccountingDataService } from '../services/accounting-data.service';
import {
  SupplierDebitNote
} from '../supplier-debit-note/supplier-debit-note.component';

export type SupplierRefundStatus = 'Draft' | 'Received' | 'Void';

export type SupplierRefundMethod =
  | 'Cash'
  | 'Bank Transfer'
  | 'Cheque'
  | 'Other';

export interface SupplierRefund {
  id: string;
  refundNumber: string;
  supplierId: number;
  debitNoteId: string;
  refundDate: string;
  amount: number;
  paymentMethod: SupplierRefundMethod;
  reference: string;
  notes: string;
  status: SupplierRefundStatus;
  createdAt: string;
}

@Component({
  selector: 'app-supplier-refunds',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './supplier-refund.component.html'
})
export class SupplierRefundComponent {
  private readonly storageKey = 'accounting_supplier_refunds';
  private readonly debitNoteStorageKey = 'accounting_supplier_debit_notes';

  private readonly supplierService = inject(SupplierService);
  private readonly accountingService = inject(AccountingDataService);

  suppliers = this.supplierService.activeSuppliers;

  debitNotes = signal<SupplierDebitNote[]>(this.loadDebitNotes());
  refunds = signal<SupplierRefund[]>(this.loadRefunds());

  searchTerm = signal('');
  selectedStatus = signal<'All' | SupplierRefundStatus>('All');

  showForm = signal(false);
  errorMessage = signal('');
  successMessage = signal('');

  refundDate = signal(new Date().toISOString().slice(0, 10));
  supplierId = signal<number | null>(null);
  debitNoteId = signal<string | null>(null);
  amount = signal<number | null>(null);
  paymentMethod = signal<SupplierRefundMethod>('Bank Transfer');
  reference = signal('');
  notes = signal('');

  selectedDebitNote = computed(() => {
    const id = this.debitNoteId();

    if (!id) return null;

    return this.debitNotes().find(note => note.id === id) ?? null;
  });

  eligibleDebitNotes = computed(() => {
    const supplierId = this.supplierId();

    if (supplierId === null) return [];

    return this.debitNotes()
      .filter(note =>
        note.supplierId === supplierId &&
        note.status === 'Issued' &&
        this.remainingRefundAmount(note.id) > 0
      )
      .sort((a, b) =>
        b.debitNoteDate.localeCompare(a.debitNoteDate)
      );
  });

  selectedDebitNoteAmount = computed(() =>
    this.selectedDebitNote()?.amount ?? 0
  );

  alreadyRefundedAmount = computed(() => {
    const id = this.debitNoteId();

    return id ? this.getRefundedAmount(id) : 0;
  });

  remainingRefundableAmount = computed(() => {
    const note = this.selectedDebitNote();

    return note
      ? this.remainingRefundAmount(note.id)
      : 0;
  });

  totalRefunds = computed(() => this.refunds().length);

  receivedRefunds = computed(() =>
    this.refunds().filter(refund => refund.status === 'Received')
  );

  draftRefunds = computed(() =>
    this.refunds().filter(refund => refund.status === 'Draft')
  );

  voidRefunds = computed(() =>
    this.refunds().filter(refund => refund.status === 'Void')
  );

  totalReceivedAmount = computed(() =>
    this.receivedRefunds().reduce(
      (total, refund) => total + refund.amount,
      0
    )
  );

  totalDraftAmount = computed(() =>
    this.draftRefunds().reduce(
      (total, refund) => total + refund.amount,
      0
    )
  );

  filteredRefunds = computed(() => {
    const term = this.searchTerm().trim().toLowerCase();
    const status = this.selectedStatus();

    return this.refunds()
      .filter(refund => {
        const supplierName =
          this.supplierService.getSupplier(refund.supplierId)?.name ?? '';

        const debitNote = this.debitNotes().find(
          note => note.id === refund.debitNoteId
        );

        const matchesSearch = !term || [
          refund.refundNumber,
          refund.reference,
          refund.notes,
          supplierName,
          debitNote?.debitNoteNumber ?? ''
        ].some(value => value.toLowerCase().includes(term));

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
    const highestNumber = this.refunds().reduce((max, refund) => {
      const number = Number(refund.refundNumber.replace('SRF-', ''));

      return Number.isFinite(number) ? Math.max(max, number) : max;
    }, 0);

    return `SRF-${String(highestNumber + 1).padStart(5, '0')}`;
  }

  supplierName(id: number): string {
    return this.supplierService.getSupplier(id)?.name ??
      'Supplier unavailable';
  }

  debitNoteNumber(id: string): string {
    return this.debitNotes().find(note => note.id === id)
      ?.debitNoteNumber ?? 'Debit note unavailable';
  }

  remainingRefundAmount(debitNoteId: string): number {
    const note = this.debitNotes().find(
      item => item.id === debitNoteId
    );

    if (!note || note.status !== 'Issued') return 0;

    return this.roundMoney(
      Math.max(0, note.amount - this.getRefundedAmount(debitNoteId))
    );
  }

  private getRefundedAmount(debitNoteId: string): number {
    return this.refunds()
      .filter(refund =>
        refund.debitNoteId === debitNoteId &&
        refund.status === 'Received'
      )
      .reduce((total, refund) => total + refund.amount, 0);
  }

  openForm(): void {
    this.resetForm();

    const firstSupplier = this.suppliers()[0];

    this.supplierId.set(firstSupplier?.id ?? null);

    const firstNote = this.debitNotes().find(note =>
      note.supplierId === firstSupplier?.id &&
      note.status === 'Issued' &&
      this.remainingRefundAmount(note.id) > 0
    );

    this.debitNoteId.set(firstNote?.id ?? null);
    this.showForm.set(true);
  }

  closeForm(): void {
    this.showForm.set(false);
    this.errorMessage.set('');
  }

  updateSupplier(value: string | number): void {
    const id = value === '' ? null : Number(value);

    this.supplierId.set(
      id !== null && Number.isFinite(id) ? id : null
    );

    const firstNote = this.debitNotes().find(note =>
      note.supplierId === this.supplierId() &&
      note.status === 'Issued' &&
      this.remainingRefundAmount(note.id) > 0
    );

    this.debitNoteId.set(firstNote?.id ?? null);
    this.amount.set(null);
  }

  updateDebitNote(value: string): void {
    this.debitNoteId.set(value || null);
    this.amount.set(null);
  }

  updateDate(value: string): void {
    this.refundDate.set(value);
  }

  updateAmount(value: string | number): void {
    const parsed = value === '' ? null : Number(value);

    this.amount.set(
      parsed !== null && Number.isFinite(parsed) ? parsed : null
    );
  }

  updatePaymentMethod(value: string): void {
    const methods: SupplierRefundMethod[] = [
      'Cash',
      'Bank Transfer',
      'Cheque',
      'Other'
    ];

    if (methods.includes(value as SupplierRefundMethod)) {
      this.paymentMethod.set(value as SupplierRefundMethod);
    }
  }

  updateReference(value: string): void {
    this.reference.set(value);
  }

  updateNotes(value: string): void {
    this.notes.set(value);
  }

  saveRefund(status: 'Draft' | 'Received'): void {
    this.errorMessage.set('');
    this.successMessage.set('');

    const supplierId = this.supplierId();
    const debitNoteId = this.debitNoteId();
    const note = this.selectedDebitNote();
    const amount = this.amount();
    const date = this.refundDate();

    if (
      supplierId === null ||
      !this.supplierService.getSupplier(supplierId)
    ) {
      this.errorMessage.set('Please select a valid supplier.');
      return;
    }

    if (
      !debitNoteId ||
      !note ||
      note.supplierId !== supplierId ||
      note.status !== 'Issued'
    ) {
      this.errorMessage.set('Please select a valid issued debit note.');
      return;
    }

    if (!date) {
      this.errorMessage.set('Please select a refund date.');
      return;
    }

    if (
      amount === null ||
      !Number.isFinite(amount) ||
      amount <= 0
    ) {
      this.errorMessage.set('Please enter an amount greater than zero.');
      return;
    }

    if (amount > this.remainingRefundAmount(debitNoteId) + 0.009) {
      this.errorMessage.set(
        `The refund cannot exceed the remaining refundable amount of ${this.remainingRefundAmount(debitNoteId).toFixed(2)}.`
      );
      return;
    }

    const refund: SupplierRefund = {
      id: crypto.randomUUID(),
      refundNumber: this.getNextRefundNumber(),
      supplierId,
      debitNoteId,
      refundDate: date,
      amount: this.roundMoney(amount),
      paymentMethod: this.paymentMethod(),
      reference: this.reference().trim(),
      notes: this.notes().trim(),
      status,
      createdAt: new Date().toISOString()
    };

    const previousRefunds = this.refunds();

    this.refunds.update(items => [...items, refund]);

    try {
      this.persistRefunds();

      if (status === 'Received') {
        this.postRefundToLedger(refund);
      }

      this.successMessage.set(
        status === 'Received'
          ? `Refund ${refund.refundNumber} received and posted to the ledger.`
          : `Refund ${refund.refundNumber} saved as draft.`
      );

      this.closeForm();
      this.resetForm();
    } catch (error) {
      this.refunds.set(previousRefunds);

      try {
        this.persistRefunds();
      } catch {
        // Preserve the original error.
      }

      this.errorMessage.set(
        error instanceof Error
          ? error.message
          : 'Unable to save the supplier refund.'
      );
    }
  }

  updateRefundStatus(
    id: string,
    status: 'Received' | 'Void'
  ): void {
    this.errorMessage.set('');
    this.successMessage.set('');

    const refund = this.refunds().find(item => item.id === id);

    if (!refund || refund.status !== 'Draft') {
      this.errorMessage.set(
        'Only draft refunds can be received or voided.'
      );
      return;
    }

    if (status === 'Received') {
      const note = this.debitNotes().find(
        item => item.id === refund.debitNoteId
      );

      if (!note || note.status !== 'Issued') {
        this.errorMessage.set(
          'The linked debit note is unavailable or is not issued.'
        );
        return;
      }

      if (
        refund.amount >
        this.remainingRefundAmount(refund.debitNoteId) + 0.009
      ) {
        this.errorMessage.set(
          'This refund exceeds the remaining refundable amount.'
        );
        return;
      }

      const alreadyPosted = this.accountingService.journalEntries().some(
        entry =>
          entry.sourceType === 'SupplierRefund' &&
          entry.sourceId === refund.id
      );

      if (alreadyPosted) {
        this.errorMessage.set(
          'A journal entry already exists for this refund.'
        );
        return;
      }
    }

    const previousRefunds = this.refunds();

    this.refunds.update(items =>
      items.map(item =>
        item.id === id ? { ...item, status } : item
      )
    );

    try {
      this.persistRefunds();

      if (status === 'Received') {
        this.postRefundToLedger(refund);
      }

      this.successMessage.set(
        status === 'Received'
          ? `Refund ${refund.refundNumber} received and posted.`
          : `Draft refund ${refund.refundNumber} voided.`
      );
    } catch (error) {
      this.refunds.set(previousRefunds);

      try {
        this.persistRefunds();
      } catch {
        // Preserve the original error.
      }

      this.errorMessage.set(
        error instanceof Error
          ? error.message
          : 'Unable to update the supplier refund.'
      );
    }
  }

  deleteDraft(id: string): void {
    const refund = this.refunds().find(item => item.id === id);

    if (!refund || refund.status !== 'Draft') return;

    const previousRefunds = this.refunds();

    this.refunds.update(items =>
      items.filter(item => item.id !== id)
    );

    try {
      this.persistRefunds();

      this.successMessage.set(
        `Draft refund ${refund.refundNumber} deleted.`
      );
    } catch {
      this.refunds.set(previousRefunds);

      this.errorMessage.set(
        'Unable to delete the draft refund.'
      );
    }
  }

  private postRefundToLedger(refund: SupplierRefund): void {
    const existingEntry = this.accountingService.journalEntries().some(
      entry =>
        entry.sourceType === 'SupplierRefund' &&
        entry.sourceId === refund.id
    );

    if (existingEntry) {
      throw new Error(
        'A journal entry already exists for this refund.'
      );
    }

    const cashAccount = this.accountingService.getAccount('1001');
    const bankAccount = this.accountingService.getAccount('1010');
    const payableAccount = this.accountingService.getAccount('2001');

    if (!cashAccount || !bankAccount || !payableAccount) {
      throw new Error(
        'Required accounts are missing. Check accounts 1001, 1010 and 2001.'
      );
    }

    const accountCode =
      refund.paymentMethod === 'Cash' ? '1001' : '1010';

    const accountName =
      refund.paymentMethod === 'Cash' ? 'Cash' : 'Bank';

    const lines = [
      {
        accountCode,
        description: `${accountName} received - ${refund.refundNumber}`,
        debit: refund.amount,
        credit: 0
      },
      {
        accountCode: '2001',
        description: `Settle supplier debit note - ${refund.refundNumber}`,
        debit: 0,
        credit: refund.amount
      }
    ];

    const totalDebit = this.roundMoney(
      lines.reduce((total, line) => total + line.debit, 0)
    );

    const totalCredit = this.roundMoney(
      lines.reduce((total, line) => total + line.credit, 0)
    );

    if (Math.abs(totalDebit - totalCredit) > 0.009) {
      throw new Error('The supplier refund journal entry is not balanced.');
    }

    this.accountingService.saveEntry({
      date: refund.refundDate,
      reference: refund.refundNumber,
      description: `Supplier refund against ${this.debitNoteNumber(refund.debitNoteId)}`,
      status: 'Posted',
      sourceType: 'SupplierRefund',
      sourceId: refund.id,
      lines
    });
  }

  updateSearch(value: string): void {
    this.searchTerm.set(value);
  }

  updateStatus(value: 'All' | SupplierRefundStatus): void {
    this.selectedStatus.set(value);
  }

  clearFilters(): void {
    this.searchTerm.set('');
    this.selectedStatus.set('All');
  }

  exportCsv(): void {
    const headers = [
      'Refund Number',
      'Date',
      'Supplier',
      'Debit Note',
      'Amount',
      'Payment Method',
      'Reference',
      'Notes',
      'Status'
    ];

    const rows = this.filteredRefunds().map(refund => [
      refund.refundNumber,
      refund.refundDate,
      this.supplierName(refund.supplierId),
      this.debitNoteNumber(refund.debitNoteId),
      refund.amount.toFixed(2),
      refund.paymentMethod,
      refund.reference,
      refund.notes,
      refund.status
    ]);

    const csv = [headers, ...rows]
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
    anchor.download = 'supplier-refunds.csv';
    anchor.click();

    URL.revokeObjectURL(url);
  }

  private resetForm(): void {
    this.refundDate.set(new Date().toISOString().slice(0, 10));
    this.supplierId.set(null);
    this.debitNoteId.set(null);
    this.amount.set(null);
    this.paymentMethod.set('Bank Transfer');
    this.reference.set('');
    this.notes.set('');
    this.errorMessage.set('');
  }

  private roundMoney(value: number): number {
    return Math.round((value + Number.EPSILON) * 100) / 100;
  }

  private loadDebitNotes(): SupplierDebitNote[] {
    try {
      const saved = localStorage.getItem(this.debitNoteStorageKey);

      if (!saved) return [];

      const parsed: unknown = JSON.parse(saved);

      return Array.isArray(parsed)
        ? parsed as SupplierDebitNote[]
        : [];
    } catch {
      return [];
    }
  }

  private loadRefunds(): SupplierRefund[] {
    try {
      const saved = localStorage.getItem(this.storageKey);

      if (!saved) return [];

      const parsed: unknown = JSON.parse(saved);

      return Array.isArray(parsed)
        ? parsed as SupplierRefund[]
        : [];
    } catch {
      return [];
    }
  }

  private persistRefunds(): void {
    try {
      localStorage.setItem(
        this.storageKey,
        JSON.stringify(this.refunds())
      );
    } catch {
      throw new Error(
        'Could not save supplier refunds to local storage.'
      );
    }
  }
}
