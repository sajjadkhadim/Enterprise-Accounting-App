
import { Injectable, computed, signal } from '@angular/core';
import { AccountingDataService } from './accounting-data.service';

export type InvoiceStatus =
  | 'Draft'
  | 'Issued'
  | 'Partially Paid'
  | 'Paid'
  | 'Void'
  | 'Cancelled';

export interface InvoiceLine {
  description: string;
  quantity: number;
  unitPrice: number;
  taxRate: number;
}

export interface SalesInvoice {
  id: string;
  invoiceNumber: string;
  customerId: string;
  invoiceDate: string;
  dueDate: string;
  description: string;
  lines: InvoiceLine[];
  status: InvoiceStatus;
  createdAt: string;
}

@Injectable({
  providedIn: 'root'
})
export class InvoiceService {
  private readonly storageKey = 'accounting_sales_invoices';

  invoices = signal<SalesInvoice[]>(this.loadInvoices());

  totalInvoices = computed(() => this.invoices().length);

  issuedInvoices = computed(() =>
    this.invoices().filter(invoice =>
      invoice.status !== 'Draft' &&
      invoice.status !== 'Void'
    )
  );

  constructor(
    private readonly accountingService: AccountingDataService
  ) {}

  getInvoice(id: string): SalesInvoice | undefined {
    return this.invoices().find(
      invoice => invoice.id === id
    );
  }

  getNextInvoiceNumber(): string {
    const highest = this.invoices().reduce((max, invoice) => {
      const number = Number(
        invoice.invoiceNumber.replace('INV-', '')
      );

      return Number.isFinite(number)
        ? Math.max(max, number)
        : max;
    }, 0);

    return `INV-${String(highest + 1).padStart(5, '0')}`;
  }

  calculateSubtotal(invoice: SalesInvoice): number {
    return invoice.lines.reduce(
      (total, line) =>
        total +
        Number(line.quantity) * Number(line.unitPrice),
      0
    );
  }

  calculateTax(invoice: SalesInvoice): number {
    return invoice.lines.reduce(
      (total, line) =>
        total +
        Number(line.quantity) *
        Number(line.unitPrice) *
        Number(line.taxRate) / 100,
      0
    );
  }

  calculateTotal(invoice: SalesInvoice): number {
    return this.calculateSubtotal(invoice) +
      this.calculateTax(invoice);
  }

  saveInvoice(
    data: Omit<SalesInvoice, 'id' | 'createdAt'>
  ): SalesInvoice {
    const invoice: SalesInvoice = {
      ...data,
      id: this.getNextId(),
      lines: data.lines.map(line => ({ ...line })),
      createdAt: new Date().toISOString()
    };

    const previousInvoices = this.invoices();

    this.invoices.update(current => [
      ...current,
      invoice
    ]);

    try {
      this.persist();

      if (
        invoice.status !== 'Draft' &&
        invoice.status !== 'Void'
      ) {
        this.postInvoiceToLedger(invoice);
      }
    } catch (error) {
      this.invoices.set(previousInvoices);

      try {
        this.persist();
      } catch (rollbackError) {
        console.error(
          'Unable to roll back invoice:',
          rollbackError
        );
      }

      throw error;
    }

    return invoice;
  }

  updateInvoice(invoice: SalesInvoice): void {
    const previousInvoices = this.invoices();

    const existingInvoice = previousInvoices.find(
      item => item.id === invoice.id
    );

    if (!existingInvoice) {
      return;
    }

    // Once issued, financial details cannot be edited here.
    // Use a credit note or adjustment process instead.
    if (existingInvoice.status !== 'Draft') {
      if (invoice.status === 'Void') {
        throw new Error(
          'An issued invoice cannot be voided directly. ' +
          'Use a credit note or reversal process.'
        );
      }

      if (this.hasFinancialChanges(existingInvoice, invoice)) {
        throw new Error(
          'An issued invoice cannot have its financial details changed.'
        );
      }
    }

    this.invoices.update(current =>
      current.map(item =>
        item.id === invoice.id
          ? {
              ...invoice,
              lines: invoice.lines.map(line => ({ ...line }))
            }
          : item
      )
    );

    try {
      this.persist();

      // Only a transition from Draft to an issued status
      // creates a new journal entry.
      if (
        existingInvoice.status === 'Draft' &&
        invoice.status !== 'Draft' &&
        invoice.status !== 'Void'
      ) {
        this.postInvoiceToLedger(invoice);
      }
    } catch (error) {
      this.invoices.set(previousInvoices);

      try {
        this.persist();
      } catch (rollbackError) {
        console.error(
          'Unable to roll back invoice update:',
          rollbackError
        );
      }

      throw error;
    }
  }

  private postInvoiceToLedger(invoice: SalesInvoice): void {
    // Prevent duplicate posting for the same invoice.
    const alreadyPosted = this.accountingService
      .journalEntries()
      .some(entry =>
        entry.sourceType === 'SalesInvoice' &&
        entry.sourceId === invoice.id
      );

    if (alreadyPosted) {
      return;
    }

    const receivablesAccount =
      this.accountingService.getAccount('1101');

    const revenueAccount =
      this.accountingService.getAccount('4001');

    const vatAccount =
      this.accountingService.getAccount('2101');

    if (!receivablesAccount || !revenueAccount || !vatAccount) {
      throw new Error(
        'Required accounts are missing. ' +
        'Check Accounts Receivable, Sales Revenue and VAT Payable.'
      );
    }

    const subtotal = this.roundMoney(
      this.calculateSubtotal(invoice)
    );

    const tax = this.roundMoney(
      this.calculateTax(invoice)
    );

    const total = this.roundMoney(subtotal + tax);

    if (
      !Number.isFinite(subtotal) ||
      !Number.isFinite(tax) ||
      subtotal < 0 ||
      tax < 0 ||
      total <= 0
    ) {
      throw new Error(
        'The invoice must have a valid positive total before posting.'
      );
    }

    const lines = [
      {
        accountCode: '1101',
        description: `Accounts receivable - ${invoice.invoiceNumber}`,
        debit: total,
        credit: 0
      },
      ...(subtotal > 0
        ? [{
            accountCode: '4001',
            description: `Sales revenue - ${invoice.invoiceNumber}`,
            debit: 0,
            credit: subtotal
          }]
        : []),
      ...(tax > 0
        ? [{
            accountCode: '2101',
            description: `VAT payable - ${invoice.invoiceNumber}`,
            debit: 0,
            credit: tax
          }]
        : [])
    ];

    const totalDebit = this.roundMoney(
      lines.reduce((sum, line) => sum + line.debit, 0)
    );

    const totalCredit = this.roundMoney(
      lines.reduce((sum, line) => sum + line.credit, 0)
    );

    if (Math.abs(totalDebit - totalCredit) > 0.01) {
      throw new Error(
        'The invoice journal entry is not balanced.'
      );
    }

    this.accountingService.saveEntry({
      date: invoice.invoiceDate,
      reference: invoice.invoiceNumber,
      description: `Sales invoice ${invoice.invoiceNumber}`,
      status: 'Posted',
      sourceType: 'SalesInvoice',
      sourceId: invoice.id,
      lines
    });
  }

  private hasFinancialChanges(
    existing: SalesInvoice,
    updated: SalesInvoice
  ): boolean {
    return (
      existing.invoiceNumber !== updated.invoiceNumber ||
      existing.customerId !== updated.customerId ||
      existing.invoiceDate !== updated.invoiceDate ||
      existing.dueDate !== updated.dueDate ||
      existing.description !== updated.description ||
      JSON.stringify(existing.lines) !==
        JSON.stringify(updated.lines)
    );
  }

  private roundMoney(value: number): number {
    return Math.round((value + Number.EPSILON) * 100) / 100;
  }

  private getNextId(): string {
    return (this.invoices().reduce(
      (max, invoice) => Math.max(max, parseInt(invoice.id)),
      0
    ) + 1).toString();
  }

  private loadInvoices(): SalesInvoice[] {
    try {
      const saved = localStorage.getItem(this.storageKey);

      if (saved) {
        const parsed: unknown = JSON.parse(saved);

        if (Array.isArray(parsed)) {
          return parsed as SalesInvoice[];
        }
      }
    } catch (error) {
      console.error('Unable to load invoices:', error);
    }

    return [];
  }

  private persist(): void {
    try {
      localStorage.setItem(
        this.storageKey,
        JSON.stringify(this.invoices())
      );
    } catch (error) {
      console.error('Unable to save invoices:', error);

      throw new Error(
        'Could not save invoices to local storage.'
      );
    }
  }
}
