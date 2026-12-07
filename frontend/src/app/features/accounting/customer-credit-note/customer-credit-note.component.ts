
import { CommonModule } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { CustomerService } from '../services/customer.service';
import { InvoiceService } from '../services/invoice.service';
import { ReceiptService } from '../services/receipt.service';
import { AccountingDataService } from '../services/accounting-data.service';

export type CreditNoteStatus = 'Draft' | 'Issued' | 'Void';

export interface CustomerCreditNote {
  id: string;
  creditNoteNumber: string;
  customerId: string;
  invoiceId: string;
  creditNoteDate: string;
  reason: string;
  description: string;
  amount: number;
  status: CreditNoteStatus;
  createdAt: string;
}

@Component({
  selector: 'app-customer-credit-note',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './customer-credit-note.component.html'
})
export class CustomerCreditNoteComponent {
  private customerService = inject(CustomerService);
  private invoiceService = inject(InvoiceService);
  private receiptService = inject(ReceiptService);
  private accountingService = inject(AccountingDataService);

  private readonly storageKey = 'accounting_customer_credit_notes';

  customers = this.customerService.customers;
  invoices = this.invoiceService.invoices;
  receipts = this.receiptService.receipts;

  creditNotes = signal<CustomerCreditNote[]>(
    this.loadCreditNotes()
  );

  // Form fields
  creditNoteDate = signal(
    new Date().toISOString().slice(0, 10)
  );

  customerId = signal<string | null>(null);
  invoiceId = signal<string | null>(null);
  reason = signal('Sales Return');
  description = signal('');
  amount = signal(0);

  // Filters
  searchTerm = signal('');
  selectedStatus = signal<'All' | CreditNoteStatus>('All');

  // UI state
  showForm = signal(false);
  errorMessage = signal('');
  successMessage = signal('');

  selectedCustomer = computed(() => {
    const id = this.customerId();

    if (!id) return null;

    return this.customers().find(
      customer => customer.id === id
    ) ?? null;
  });

  selectedInvoice = computed(() => {
    const id = this.invoiceId();

    if (!id) return null;

    return this.invoices().find(
      invoice => invoice.id === id
    ) ?? null;
  });

  customerInvoices = computed(() => {
    const id = this.customerId();

    if (!id) return [];

    return this.invoices().filter(invoice =>
      invoice.customerId === id &&
      invoice.status !== 'Draft' &&
      invoice.status !== 'Void'
    );
  });

  issuedCreditNotesForInvoice = computed(() => {
    const id = this.invoiceId();

    if (!id) return [];

    return this.creditNotes().filter(note =>
      note.invoiceId === id &&
      note.status === 'Issued'
    );
  });

  creditedAmount = computed(() =>
    this.issuedCreditNotesForInvoice().reduce(
      (total, note) => total + note.amount,
      0
    )
  );

  remainingCreditableAmount = computed(() => {
    const invoice = this.selectedInvoice();

    if (!invoice) return 0;

    return this.roundMoney(
      Math.max(
        0,
        this.invoiceService.calculateTotal(invoice) -
        this.creditedAmount()
      )
    );
  });

  paidAmount = computed(() => {
    const invoiceId = this.invoiceId();

    if (!invoiceId) return 0;

    return this.receipts()
      .filter(receipt => receipt.invoiceId === invoiceId)
      .reduce(
        (total, receipt) => total + receipt.amount,
        0
      );
  });

  invoiceBalance = computed(() => {
    const invoice = this.selectedInvoice();

    if (!invoice) return 0;

    return this.roundMoney(
      Math.max(
        0,
        this.invoiceService.calculateTotal(invoice) -
        this.paidAmount() -
        this.creditedAmount()
      )
    );
  });

  customerCreditBalance = computed(() => {
    const invoice = this.selectedInvoice();

    if (!invoice) return 0;

    return this.roundMoney(
      Math.max(
        0,
        this.paidAmount() +
        this.creditedAmount() -
        this.invoiceService.calculateTotal(invoice)
      )
    );
  });

  filteredCreditNotes = computed(() => {
    const search = this.searchTerm().trim().toLowerCase();
    const status = this.selectedStatus();

    return this.creditNotes()
      .filter(note => {
        const customer = this.customers().find(
          item => item.id === note.customerId
        );

        const matchesSearch =
          !search ||
          note.creditNoteNumber.toLowerCase().includes(search) ||
          note.reason.toLowerCase().includes(search) ||
          note.description.toLowerCase().includes(search) ||
          (customer?.name.toLowerCase().includes(search) ?? false);

        const matchesStatus =
          status === 'All' || note.status === status;

        return matchesSearch && matchesStatus;
      })
      .sort((a, b) =>
        b.creditNoteDate.localeCompare(a.creditNoteDate) ||
        b.createdAt.localeCompare(a.createdAt)
      );
  });

  totalCreditNotes = computed(() =>
    this.creditNotes().filter(
      note => note.status !== 'Void'
    ).length
  );

  totalIssued = computed(() =>
    this.creditNotes()
      .filter(note => note.status === 'Issued')
      .reduce((total, note) => total + note.amount, 0)
  );

  totalDraft = computed(() =>
    this.creditNotes()
      .filter(note => note.status === 'Draft')
      .reduce((total, note) => total + note.amount, 0)
  );

  totalVoided = computed(() =>
    this.creditNotes()
      .filter(note => note.status === 'Void')
      .reduce((total, note) => total + note.amount, 0)
  );

  getNextCreditNoteNumber(): string {
    const highest = this.creditNotes().reduce(
      (max, note) => {
        const match = note.creditNoteNumber.match(/(\d+)$/);

        return match
          ? Math.max(max, Number(match[1]))
          : max;
      },
      0
    );

    return `CN-${String(highest + 1).padStart(5, '0')}`;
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
    this.invoiceId.set(null);
    this.amount.set(0);
    this.errorMessage.set('');
  }

  updateInvoice(value: string | null): void {
    this.invoiceId.set(value || null);
    this.amount.set(0);
    this.errorMessage.set('');
  }

  updateCreditNoteDate(value: string): void {
    this.creditNoteDate.set(value);
  }

  updateReason(value: string): void {
    this.reason.set(value);
  }

  updateDescription(value: string): void {
    this.description.set(value);
  }

  updateAmount(value: number | string): void {
    const parsed = Number(value);

    this.amount.set(
      Number.isFinite(parsed) ? parsed : 0
    );
  }

  saveCreditNote(status: 'Draft' | 'Issued'): void {
    this.errorMessage.set('');
    this.successMessage.set('');

    const customer = this.selectedCustomer();
    const invoice = this.selectedInvoice();
    const creditAmount = this.roundMoney(Number(this.amount()));

    if (!customer || !this.customerId()) {
      this.errorMessage.set('Please select a customer.');
      return;
    }

    if (!invoice || !this.invoiceId()) {
      this.errorMessage.set('Please select a sales invoice.');
      return;
    }

    if (!this.creditNoteDate()) {
      this.errorMessage.set('Please select a credit note date.');
      return;
    }

    if (!this.reason().trim()) {
      this.errorMessage.set('Please select a credit note reason.');
      return;
    }

    if (!Number.isFinite(creditAmount) || creditAmount <= 0) {
      this.errorMessage.set('Enter a valid credit note amount.');
      return;
    }

    if (creditAmount > this.remainingCreditableAmount()) {
      this.errorMessage.set(
        'The credit amount exceeds the remaining creditable invoice amount.'
      );
      return;
    }

    if (
      status === 'Issued' &&
      (invoice.status === 'Draft' || invoice.status === 'Void')
    ) {
      this.errorMessage.set(
        'A draft or void invoice cannot have an issued credit note.'
      );
      return;
    }

    const note: CustomerCreditNote = {
      id: crypto.randomUUID(),
      creditNoteNumber: this.getNextCreditNoteNumber(),
      customerId: customer.id,
      invoiceId: invoice.id,
      creditNoteDate: this.creditNoteDate(),
      reason: this.reason().trim(),
      description: this.description().trim(),
      amount: creditAmount,
      status,
      createdAt: new Date().toISOString()
    };

    const previousNotes = this.creditNotes();

    this.creditNotes.update(notes => [...notes, note]);

    try {
      this.persistCreditNotes();

      if (status === 'Issued') {
        this.postCreditNoteToLedger(note);
      }
    } catch (error) {
      this.creditNotes.set(previousNotes);

      try {
        this.persistCreditNotes();
      } catch (rollbackError) {
        console.error(
          'Unable to roll back credit note:',
          rollbackError
        );
      }

      this.errorMessage.set(
        error instanceof Error
          ? error.message
          : 'Unable to save the credit note.'
      );

      return;
    }

    this.successMessage.set(
      `${note.creditNoteNumber} saved successfully as ${status}.`
    );

    this.resetForm();
    this.showForm.set(false);
  }

  updateCreditNoteStatus(
    creditNoteId: string,
    status: 'Issued' | 'Void'
  ): void {
    this.errorMessage.set('');
    this.successMessage.set('');

    const note = this.creditNotes().find(
      item => item.id === creditNoteId
    );

    if (!note) return;

    if (note.status !== 'Draft') {
      this.errorMessage.set(
        'Only draft credit notes can be issued or voided. An issued credit note requires a reversal entry.'
      );
      return;
    }

    if (status === 'Issued') {
      const invoice = this.invoices().find(
        item => item.id === note.invoiceId
      );

      if (
        !invoice ||
        invoice.status === 'Draft' ||
        invoice.status === 'Void'
      ) {
        this.errorMessage.set(
          'The related invoice cannot be credited.'
        );
        return;
      }

      const alreadyCredited = this.creditNotes()
        .filter(item =>
          item.invoiceId === note.invoiceId &&
          item.status === 'Issued'
        )
        .reduce(
          (total, item) => total + item.amount,
          0
        );

      const remaining = this.roundMoney(
        this.invoiceService.calculateTotal(invoice) -
        alreadyCredited
      );

      if (note.amount > remaining) {
        this.errorMessage.set(
          'Issuing this credit note would exceed the remaining creditable invoice amount.'
        );
        return;
      }
    }

    const previousNotes = this.creditNotes();

    this.creditNotes.update(notes =>
      notes.map(item =>
        item.id === creditNoteId
          ? { ...item, status }
          : item
      )
    );

    try {
      this.persistCreditNotes();

      if (status === 'Issued') {
        this.postCreditNoteToLedger({
          ...note,
          status: 'Issued'
        });
      }
    } catch (error) {
      this.creditNotes.set(previousNotes);

      try {
        this.persistCreditNotes();
      } catch (rollbackError) {
        console.error(
          'Unable to roll back credit note status:',
          rollbackError
        );
      }

      this.errorMessage.set(
        error instanceof Error
          ? error.message
          : 'Unable to update credit note.'
      );

      return;
    }

    this.successMessage.set(
      `${note.creditNoteNumber} updated to ${status}.`
    );
  }

  deleteDraft(creditNoteId: string): void {
    const note = this.creditNotes().find(
      item => item.id === creditNoteId
    );

    if (!note || note.status !== 'Draft') return;

    const previousNotes = this.creditNotes();

    this.creditNotes.update(notes =>
      notes.filter(item => item.id !== creditNoteId)
    );

    try {
      this.persistCreditNotes();
      this.successMessage.set(
        `${note.creditNoteNumber} deleted successfully.`
      );
    } catch {
      this.creditNotes.set(previousNotes);

      this.errorMessage.set(
        'Unable to delete the draft credit note.'
      );
    }
  }

  private postCreditNoteToLedger(
    note: CustomerCreditNote
  ): void {
    const alreadyPosted = this.accountingService
      .journalEntries()
      .some(entry =>
        // entry.sourceType === 'CustomerCreditNote' &&
        entry.sourceId === note.id
      );

    if (alreadyPosted) return;

    const invoice = this.invoiceService.getInvoice(note.invoiceId);

    if (!invoice) {
      throw new Error('The related sales invoice was not found.');
    }

    const receivablesAccount =
      this.accountingService.getAccount('1101');

    const revenueAccount =
      this.accountingService.getAccount('4001');

    const vatAccount =
      this.accountingService.getAccount('2101');

    if (!receivablesAccount || !revenueAccount || !vatAccount) {
      throw new Error(
        'Required accounts are missing. Check Accounts Receivable, Sales Revenue and VAT Payable.'
      );
    }

    const invoiceTotal = this.invoiceService.calculateTotal(invoice);

    if (invoiceTotal <= 0) {
      throw new Error(
        'The original invoice must have a positive total.'
      );
    }

    // The credit note amount is treated as VAT-inclusive.
    // Allocate it proportionally between net sales and VAT.
    const subtotal = this.invoiceService.calculateSubtotal(invoice);
    const netCredit = this.roundMoney(
      note.amount * (subtotal / invoiceTotal)
    );

    const vatCredit = this.roundMoney(
      note.amount - netCredit
    );

    const lines = [
      {
        accountCode: '4001',
        description: `Sales credit adjustment - ${note.creditNoteNumber}`,
        debit: netCredit,
        credit: 0
      },
      ...(vatCredit > 0
        ? [{
            accountCode: '2101',
            description: `VAT reversal - ${note.creditNoteNumber}`,
            debit: vatCredit,
            credit: 0
          }]
        : []),
      {
        accountCode: '1101',
        description: `Customer credit - ${note.creditNoteNumber}`,
        debit: 0,
        credit: note.amount
      }
    ];

    const totalDebit = this.roundMoney(
      lines.reduce((sum, line) => sum + line.debit, 0)
    );

    const totalCredit = this.roundMoney(
      lines.reduce((sum, line) => sum + line.credit, 0)
    );

    if (Math.abs(totalDebit - totalCredit) > 0.01) {
      throw new Error(
        'The credit note journal entry is not balanced.'
      );
    }

    this.accountingService.saveEntry({
      date: note.creditNoteDate,
      reference: note.creditNoteNumber,
      description: `Customer credit note ${note.creditNoteNumber}`,
      status: 'Posted',
      sourceType: undefined, //'CustomerCreditNote',
      sourceId: note.id,
      lines
    });
  }

  customerName(customerId: string): string {
    return this.customers().find(
      customer => customer.id === customerId
    )?.name ?? 'Unknown Customer';
  }

  invoiceNumber(invoiceId: string): string {
    return this.invoices().find(
      invoice => invoice.id === invoiceId
    )?.invoiceNumber ?? 'Unknown Invoice';
  }

  invoiceTotal(invoiceId: string): number {
    const invoice = this.invoiceService.getInvoice(invoiceId);

    return invoice
      ? this.invoiceService.calculateTotal(invoice)
      : 0;
  }

  invoicePaidAmount(invoiceId: string): number {
    return this.receipts()
      .filter(receipt => receipt.invoiceId === invoiceId)
      .reduce(
        (total, receipt) => total + receipt.amount,
        0
      );
  }

  invoiceCreditedAmount(invoiceId: string): number {
    return this.creditNotes()
      .filter(note =>
        note.invoiceId === invoiceId &&
        note.status === 'Issued'
      )
      .reduce(
        (total, note) => total + note.amount,
        0
      );
  }

  invoiceOutstanding(invoiceId: string): number {
    return this.roundMoney(
      Math.max(
        0,
        this.invoiceTotal(invoiceId) -
        this.invoicePaidAmount(invoiceId) -
        this.invoiceCreditedAmount(invoiceId)
      )
    );
  }

  updateSearch(value: string): void {
    this.searchTerm.set(value);
  }

  updateStatus(value: 'All' | CreditNoteStatus): void {
    this.selectedStatus.set(value);
  }

  clearFilters(): void {
    this.searchTerm.set('');
    this.selectedStatus.set('All');
  }

  resetForm(): void {
    this.creditNoteDate.set(
      new Date().toISOString().slice(0, 10)
    );

    this.customerId.set(null);
    this.invoiceId.set(null);
    this.reason.set('Sales Return');
    this.description.set('');
    this.amount.set(0);
    this.errorMessage.set('');
  }

  exportCsv(): void {
    const rows = [
      [
        'Credit Note Number',
        'Date',
        'Customer',
        'Invoice',
        'Reason',
        'Description',
        'Amount',
        'Status'
      ],
      ...this.filteredCreditNotes().map(note => [
        note.creditNoteNumber,
        note.creditNoteDate,
        this.customerName(note.customerId),
        this.invoiceNumber(note.invoiceId),
        note.reason,
        note.description,
        note.amount.toFixed(2),
        note.status
      ])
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
    link.download = 'customer-credit-notes.csv';
    link.click();

    URL.revokeObjectURL(url);
  }

  private roundMoney(value: number): number {
    return Math.round((value + Number.EPSILON) * 100) / 100;
  }

  private loadCreditNotes(): CustomerCreditNote[] {
    try {
      const stored = localStorage.getItem(this.storageKey);

      if (!stored) return [];

      const parsed: unknown = JSON.parse(stored);

      if (!Array.isArray(parsed)) return [];

      return parsed as CustomerCreditNote[];
    } catch (error) {
      console.error(
        'Unable to load customer credit notes:',
        error
      );

      return [];
    }
  }

  private persistCreditNotes(): void {
    try {
      localStorage.setItem(
        this.storageKey,
        JSON.stringify(this.creditNotes())
      );
    } catch (error) {
      console.error(
        'Unable to save customer credit notes:',
        error
      );

      throw new Error(
        'Could not save customer credit notes to local storage.'
      );
    }
  }
}
