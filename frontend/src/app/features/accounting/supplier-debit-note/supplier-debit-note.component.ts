
import { CommonModule } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { SupplierService } from '../services/supplier.service';
import {
  PurchaseBill,
  PurchaseBillService
} from '../services/purchase-bill.service';
import { AccountingDataService } from '../services/accounting-data.service';

export type SupplierDebitNoteStatus = 'Draft' | 'Issued' | 'Void';

export interface SupplierDebitNote {
  id: string;
  debitNoteNumber: string;
  supplierId: number;
  billId: number;
  debitNoteDate: string;
  reason: string;
  description: string;
  amount: number;
  status: SupplierDebitNoteStatus;
  createdAt: string;
}

@Component({
  selector: 'app-supplier-debit-notes',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './supplier-debit-note.component.html'
})
export class SupplierDebitNoteComponent {
  private readonly storageKey = 'accounting_supplier_debit_notes';

  private supplierService = inject(SupplierService);
  private billService = inject(PurchaseBillService);
  private accountingService = inject(AccountingDataService);

  suppliers = this.supplierService.activeSuppliers;
  bills = this.billService.bills;

  debitNotes = signal<SupplierDebitNote[]>(this.loadDebitNotes());

  searchTerm = signal('');
  selectedStatus = signal<'All' | SupplierDebitNoteStatus>('All');

  showForm = signal(false);
  errorMessage = signal('');
  successMessage = signal('');

  debitNoteDate = signal(new Date().toISOString().slice(0, 10));
  supplierId = signal<number | null>(null);
  billId = signal<number | null>(null);
  reason = signal('Purchase return');
  description = signal('');
  amount = signal<number | null>(null);

  selectedBill = computed(() => {
    const id = this.billId();
    if (id === null) return null;

    return this.bills().find(bill => bill.id === id) ?? null;
  });

  supplierBills = computed(() => {
    const supplierId = this.supplierId();

    if (supplierId === null) return [];

    return this.bills()
      .filter(bill =>
        bill.supplierId === supplierId &&
        bill.status === 'Posted'
      )
      .sort((a, b) => b.billDate.localeCompare(a.billDate));
  });

  issuedDebitNotesForBill = computed(() => {
    const billId = this.billId();

    if (billId === null) return [];

    return this.debitNotes().filter(note =>
      note.billId === billId &&
      note.status === 'Issued'
    );
  });

  selectedBillTotal = computed(() => {
    const bill = this.selectedBill();

    return bill ? this.billService.calculateTotal(bill) : 0;
  });

  alreadyDebitedAmount = computed(() =>
    this.issuedDebitNotesForBill().reduce(
      (total, note) => total + note.amount,
      0
    )
  );

  remainingDebitLimit = computed(() =>
    Math.max(0, this.roundMoney(
      this.selectedBillTotal() - this.alreadyDebitedAmount()
    ))
  );

  totalDebitNotes = computed(() => this.debitNotes().length);

  issuedDebitNotes = computed(() =>
    this.debitNotes().filter(note => note.status === 'Issued')
  );

  draftDebitNotes = computed(() =>
    this.debitNotes().filter(note => note.status === 'Draft')
  );

  voidDebitNotes = computed(() =>
    this.debitNotes().filter(note => note.status === 'Void')
  );

  totalIssuedAmount = computed(() =>
    this.issuedDebitNotes().reduce(
      (total, note) => total + note.amount,
      0
    )
  );

  totalDraftAmount = computed(() =>
    this.draftDebitNotes().reduce(
      (total, note) => total + note.amount,
      0
    )
  );

  filteredDebitNotes = computed(() => {
    const term = this.searchTerm().trim().toLowerCase();
    const status = this.selectedStatus();

    return this.debitNotes()
      .filter(note => {
        const supplierName =
          this.supplierService.getSupplier(note.supplierId)?.name ?? '';

        const bill = this.billService.getBill(note.billId);
        const billNumber = bill?.billNumber ?? '';

        const matchesSearch = !term || [
          note.debitNoteNumber,
          note.reason,
          note.description,
          supplierName,
          billNumber
        ].some(value => value.toLowerCase().includes(term));

        const matchesStatus =
          status === 'All' || note.status === status;

        return matchesSearch && matchesStatus;
      })
      .sort((a, b) =>
        b.debitNoteDate.localeCompare(a.debitNoteDate) ||
        b.createdAt.localeCompare(a.createdAt)
      );
  });

  getNextDebitNoteNumber(): string {
    const highestNumber = this.debitNotes().reduce((max, note) => {
      const number = Number(note.debitNoteNumber.replace('SDN-', ''));

      return Number.isFinite(number) ? Math.max(max, number) : max;
    }, 0);

    return `SDN-${String(highestNumber + 1).padStart(5, '0')}`;
  }

  supplierName(id: number): string {
    return this.supplierService.getSupplier(id)?.name ??
      'Supplier unavailable';
  }

  billNumber(id: number): string {
    return this.billService.getBill(id)?.billNumber ??
      'Bill unavailable';
  }

  billTotal(bill: PurchaseBill): number {
    return this.billService.calculateTotal(bill);
  }

  openForm(): void {
    this.resetForm();

    const firstSupplier = this.suppliers()[0];
    this.supplierId.set(firstSupplier?.id ?? null);

    const firstBill = this.bills().find(bill =>
      bill.supplierId === firstSupplier?.id &&
      bill.status === 'Posted'
    );

    this.billId.set(firstBill?.id ?? null);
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

    const firstBill = this.bills().find(bill =>
      bill.supplierId === this.supplierId() &&
      bill.status === 'Posted'
    );

    this.billId.set(firstBill?.id ?? null);
    this.amount.set(null);
  }

  updateBill(value: string | number): void {
    const id = value === '' ? null : Number(value);

    this.billId.set(
      id !== null && Number.isFinite(id) ? id : null
    );

    this.amount.set(null);
  }

  updateDate(value: string): void {
    this.debitNoteDate.set(value);
  }

  updateReason(value: string): void {
    this.reason.set(value);
  }

  updateDescription(value: string): void {
    this.description.set(value);
  }

  updateAmount(value: string | number): void {
    const parsed = value === '' ? null : Number(value);

    this.amount.set(
      parsed !== null && Number.isFinite(parsed) ? parsed : null
    );
  }

  saveDebitNote(status: 'Draft' | 'Issued'): void {
    this.errorMessage.set('');
    this.successMessage.set('');

    const supplierId = this.supplierId();
    const billId = this.billId();
    const bill = this.selectedBill();
    const amount = this.amount();
    const date = this.debitNoteDate();
    const reason = this.reason().trim();

    if (
      supplierId === null ||
      !this.supplierService.getSupplier(supplierId)
    ) {
      this.errorMessage.set('Please select a valid supplier.');
      return;
    }

    if (
      billId === null ||
      !bill ||
      bill.supplierId !== supplierId ||
      bill.status !== 'Posted'
    ) {
      this.errorMessage.set(
        'Please select a valid posted purchase bill.'
      );
      return;
    }

    if (!date) {
      this.errorMessage.set('Please enter a debit note date.');
      return;
    }

    if (!reason) {
      this.errorMessage.set('Please select a debit note reason.');
      return;
    }

    if (
      amount === null ||
      !Number.isFinite(amount) ||
      amount <= 0
    ) {
      this.errorMessage.set(
        'Please enter an amount greater than zero.'
      );
      return;
    }

    if (amount > this.remainingDebitLimit() + 0.009) {
      this.errorMessage.set(
        `The amount cannot exceed the remaining bill limit of ${this.remainingDebitLimit().toFixed(2)}.`
      );
      return;
    }

    const note: SupplierDebitNote = {
      id: crypto.randomUUID(),
      debitNoteNumber: this.getNextDebitNoteNumber(),
      supplierId,
      billId,
      debitNoteDate: date,
      reason,
      description: this.description().trim(),
      amount: this.roundMoney(amount),
      status,
      createdAt: new Date().toISOString()
    };

    const previousNotes = this.debitNotes();

    this.debitNotes.update(notes => [...notes, note]);

    try {
      this.persistDebitNotes();

      if (status === 'Issued') {
        this.postDebitNoteToLedger(note, bill);
      }

      this.successMessage.set(
        status === 'Issued'
          ? `Debit note ${note.debitNoteNumber} issued and posted to the ledger.`
          : `Debit note ${note.debitNoteNumber} saved as draft.`
      );

      this.closeForm();
      this.resetForm();
    } catch (error) {
      this.debitNotes.set(previousNotes);

      try {
        this.persistDebitNotes();
      } catch {
        // Keep the original error message.
      }

      this.errorMessage.set(
        error instanceof Error
          ? error.message
          : 'Unable to save the supplier debit note.'
      );
    }
  }

  updateDebitNoteStatus(
    id: string,
    status: 'Issued' | 'Void'
  ): void {
    this.errorMessage.set('');
    this.successMessage.set('');

    const note = this.debitNotes().find(item => item.id === id);

    if (!note || note.status !== 'Draft') {
      this.errorMessage.set(
        'Only draft debit notes can be issued or voided.'
      );
      return;
    }

    if (status === 'Issued') {
      const bill = this.billService.getBill(note.billId);

      if (!bill || bill.status !== 'Posted') {
        this.errorMessage.set(
          'The original purchase bill is unavailable or is not posted.'
        );
        return;
      }

      const alreadyIssued = this.debitNotes()
        .filter(item =>
          item.billId === note.billId &&
          item.status === 'Issued'
        )
        .reduce((total, item) => total + item.amount, 0);

      const billTotal = this.billService.calculateTotal(bill);
      const remaining = this.roundMoney(billTotal - alreadyIssued);

      if (note.amount > remaining + 0.009) {
        this.errorMessage.set(
          `Cannot issue this note. The remaining bill limit is ${remaining.toFixed(2)}.`
        );
        return;
      }

      const alreadyPosted = this.accountingService.journalEntries().some(
        entry =>
          entry.sourceType === 'SupplierDebitNote' &&
          entry.sourceId === note.id
      );

      if (alreadyPosted) {
        this.errorMessage.set(
          'A journal entry already exists for this debit note.'
        );
        return;
      }
    }

    const previousNotes = this.debitNotes();

    this.debitNotes.update(notes =>
      notes.map(item =>
        item.id === id ? { ...item, status } : item
      )
    );

    try {
      this.persistDebitNotes();

      if (status === 'Issued') {
        const bill = this.billService.getBill(note.billId);

        if (!bill) {
          throw new Error('The original purchase bill could not be found.');
        }

        this.postDebitNoteToLedger(note, bill);
      }

      this.successMessage.set(
        status === 'Issued'
          ? `Debit note ${note.debitNoteNumber} issued and posted.`
          : `Draft debit note ${note.debitNoteNumber} voided.`
      );
    } catch (error) {
      this.debitNotes.set(previousNotes);

      try {
        this.persistDebitNotes();
      } catch {
        // Keep the original error message.
      }

      this.errorMessage.set(
        error instanceof Error
          ? error.message
          : 'Unable to update the debit note.'
      );
    }
  }

  deleteDraft(id: string): void {
    const note = this.debitNotes().find(item => item.id === id);

    if (!note || note.status !== 'Draft') return;

    const previousNotes = this.debitNotes();

    this.debitNotes.update(notes =>
      notes.filter(item => item.id !== id)
    );

    try {
      this.persistDebitNotes();
      this.successMessage.set(
        `Draft ${note.debitNoteNumber} deleted.`
      );
    } catch {
      this.debitNotes.set(previousNotes);
      this.errorMessage.set(
        'Unable to delete the draft debit note.'
      );
    }
  }

  private postDebitNoteToLedger(
    note: SupplierDebitNote,
    bill: PurchaseBill
  ): void {
    const existingEntry = this.accountingService.journalEntries().some(
      entry =>
        entry.sourceType === 'SupplierDebitNote' &&
        entry.sourceId === note.id
    );

    if (existingEntry) {
      throw new Error(
        'A journal entry already exists for this debit note.'
      );
    }

    const payableAccount = this.accountingService.getAccount('2001');
    const expenseAccount = this.accountingService.getAccount('5001');
    const vatAccount = this.accountingService.getAccount('2101');

    if (!payableAccount || !expenseAccount || !vatAccount) {
      throw new Error(
        'Required accounts are missing. Check accounts 2001, 5001 and 2101.'
      );
    }

    const billSubtotal = this.billService.calculateSubtotal(bill);
    const billTax = this.billService.calculateTax(bill);
    const billTotal = billSubtotal + billTax;

    if (billTotal <= 0) {
      throw new Error(
        'The original purchase bill has an invalid total.'
      );
    }

    const netAmount = this.roundMoney(
      note.amount * (billSubtotal / billTotal)
    );

    const taxAmount = this.roundMoney(note.amount - netAmount);

    const lines = [
      {
        accountCode: '2001',
        description: `Reduce payable - ${note.debitNoteNumber}`,
        debit: note.amount,
        credit: 0
      },
      {
        accountCode: '5001',
        description: `Reverse purchase expense - ${note.debitNoteNumber}`,
        debit: 0,
        credit: netAmount
      },
      {
        accountCode: '2101',
        description: `Reverse purchase VAT - ${note.debitNoteNumber}`,
        debit: 0,
        credit: taxAmount
      }
    ];

    const totalDebit = this.roundMoney(
      lines.reduce((total, line) => total + line.debit, 0)
    );

    const totalCredit = this.roundMoney(
      lines.reduce((total, line) => total + line.credit, 0)
    );

    if (Math.abs(totalDebit - totalCredit) > 0.009) {
      throw new Error(
        'The debit note journal entry is not balanced.'
      );
    }

    this.accountingService.saveEntry({
      date: note.debitNoteDate,
      reference: note.debitNoteNumber,
      description: `Supplier debit note - ${note.reason}`,
      status: 'Posted',
      sourceType: 'SupplierDebitNote',
      sourceId: note.id,
      lines
    });
  }

  updateSearch(value: string): void {
    this.searchTerm.set(value);
  }

  updateStatus(value: 'All' | SupplierDebitNoteStatus): void {
    this.selectedStatus.set(value);
  }

  clearFilters(): void {
    this.searchTerm.set('');
    this.selectedStatus.set('All');
  }

  exportCsv(): void {
    const headers = [
      'Debit Note Number',
      'Date',
      'Supplier',
      'Purchase Bill',
      'Reason',
      'Description',
      'Amount',
      'Status'
    ];

    const rows = this.filteredDebitNotes().map(note => [
      note.debitNoteNumber,
      note.debitNoteDate,
      this.supplierName(note.supplierId),
      this.billNumber(note.billId),
      note.reason,
      note.description,
      note.amount.toFixed(2),
      note.status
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
    anchor.download = 'supplier-debit-notes.csv';
    anchor.click();

    URL.revokeObjectURL(url);
  }

  private resetForm(): void {
    this.debitNoteDate.set(new Date().toISOString().slice(0, 10));
    this.supplierId.set(null);
    this.billId.set(null);
    this.reason.set('Purchase return');
    this.description.set('');
    this.amount.set(null);
    this.errorMessage.set('');
  }

  private roundMoney(value: number): number {
    return Math.round((value + Number.EPSILON) * 100) / 100;
  }

  private loadDebitNotes(): SupplierDebitNote[] {
    try {
      const saved = localStorage.getItem(this.storageKey);

      if (!saved) return [];

      const parsed: unknown = JSON.parse(saved);

      return Array.isArray(parsed)
        ? parsed as SupplierDebitNote[]
        : [];
    } catch {
      return [];
    }
  }

  private persistDebitNotes(): void {
    try {
      localStorage.setItem(
        this.storageKey,
        JSON.stringify(this.debitNotes())
      );
    } catch {
      throw new Error(
        'Could not save supplier debit notes to local storage.'
      );
    }
  }
}
