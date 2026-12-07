
import { Injectable, inject, signal } from '@angular/core';

import {
  InvoiceService,
  SalesInvoice
} from './invoice.service';

import { AccountingDataService } from './accounting-data.service';

export interface CustomerReceipt {
  id: string;
  receiptNumber: string;
  invoiceId: string;
  customerId: string;
  receiptDate: string;
  amount: number;
  paymentMethod:
    | 'Cash'
    | 'Bank Transfer'
    | 'Card'
    | 'Cheque'
    | 'Other';
  reference: string;
  notes: string;
  createdAt: string;
}

@Injectable({
  providedIn: 'root'
})
export class ReceiptService {
  private readonly storageKey = 'accounting_customer_receipts';

  private invoiceService = inject(InvoiceService);
  private accountingService = inject(AccountingDataService);

  receipts = signal<CustomerReceipt[]>(this.loadReceipts());

  // Get total amount received against an invoice.
  getPaidAmount(invoiceId: string): number {
    return this.receipts()
      .filter(receipt => receipt.invoiceId === invoiceId)
      .reduce(
        (total, receipt) => total + receipt.amount,
        0
      );
  }

  // Calculate remaining invoice balance.
  getBalanceDue(invoice: SalesInvoice): number {
    return Math.max(
      0,
      this.invoiceService.calculateTotal(invoice) -
        this.getPaidAmount(invoice.id)
    );
  }

  // Generate the next receipt reference number.
  // Receipt numbers are sequential business references,
  // not entity IDs.
  getNextReceiptNumber(): string {
    const nextNumber =
      this.receipts().reduce((max, receipt) => {
        const match = receipt.receiptNumber.match(/(\d+)$/);
        const number = match ? Number(match[1]) : 0;

        return Math.max(max, number);
      }, 0) + 1;

    return `RCP-${String(nextNumber).padStart(5, '0')}`;
  }

  // Record a customer receipt.
  recordReceipt(
    data: Omit<CustomerReceipt, 'id' | 'receiptNumber' | 'createdAt'>
  ): CustomerReceipt {
    const invoice = this.invoiceService.getInvoice(data.invoiceId);

    if (!invoice) {
      throw new Error('The selected invoice could not be found.');
    }

    if (invoice.status === 'Draft' || invoice.status === 'Void') {
      throw new Error(
        'Receipts can only be recorded against issued invoices.'
      );
    }

    if (!Number.isFinite(data.amount) || data.amount <= 0) {
      throw new Error(
        'Enter a valid payment amount greater than zero.'
      );
    }

    if (!data.receiptDate) {
      throw new Error('Enter a valid receipt date.');
    }

    const balanceDue = this.getBalanceDue(invoice);

    if (data.amount > balanceDue + 0.001) {
      throw new Error(
        `The payment exceeds the outstanding balance of ${balanceDue.toFixed(2)}.`
      );
    }

    const accountCode = this.getPaymentAccountCode(
      data.paymentMethod
    );

    const receipt: CustomerReceipt = {
      ...data,
      amount: this.roundMoney(data.amount),
      id: crypto.randomUUID(),
      receiptNumber: this.getNextReceiptNumber(),
      createdAt: new Date().toISOString()
    };

    const previousReceipts = this.receipts();
    const previousInvoiceStatus = invoice.status;

    // Save receipt first.
    this.receipts.update(current => [
      ...current,
      receipt
    ]);

    try {
      this.persist();
    } catch (error) {
      this.receipts.set(previousReceipts);
      throw error;
    }

    try {
      const newPaidAmount = this.getPaidAmount(invoice.id);
      const invoiceTotal =
        this.invoiceService.calculateTotal(invoice);

      const newStatus =
        newPaidAmount >= invoiceTotal - 0.001
          ? 'Paid'
          : 'Partially Paid';

      // Update invoice payment status.
      this.invoiceService.updateInvoice({
        ...invoice,
        status: newStatus
      });

      // Prevent duplicate posting of this receipt.
      const alreadyPosted = this.accountingService
        .journalEntries()
        .some(entry =>
          entry.sourceType === 'CustomerReceipt' &&
          entry.sourceId === receipt.id
        );

      if (!alreadyPosted) {
        const cashOrBankAccount =
          this.accountingService.getAccount(accountCode);

        const receivablesAccount =
          this.accountingService.getAccount('1101');

        if (!cashOrBankAccount || !receivablesAccount) {
          throw new Error(
            'The payment account or Accounts Receivable account is missing.'
          );
        }

        // Post the accounting journal entry.
        this.accountingService.saveEntry({
          date: receipt.receiptDate,
          reference: receipt.receiptNumber,
          description:
            `Customer receipt ${receipt.receiptNumber} ` +
            `for invoice ${invoice.invoiceNumber}`,
          status: 'Posted',
          sourceType: 'CustomerReceipt',
          sourceId: receipt.id,
          lines: [
            {
              accountCode,
              description:
                `${data.paymentMethod} received - ${receipt.receiptNumber}`,
              debit: receipt.amount,
              credit: 0
            },
            {
              accountCode: '1101',
              description:
                `Accounts receivable settled - ${invoice.invoiceNumber}`,
              debit: 0,
              credit: receipt.amount
            }
          ]
        });
      }

      return receipt;

    } catch (error) {
      // Attempt to restore the invoice status.
      const currentInvoice =
        this.invoiceService.getInvoice(invoice.id);

      if (
        currentInvoice &&
        currentInvoice.status !== previousInvoiceStatus
      ) {
        try {
          this.invoiceService.updateInvoice({
            ...currentInvoice,
            status: previousInvoiceStatus
          });
        } catch (rollbackError) {
          console.error(
            'Unable to restore invoice status:',
            rollbackError
          );
        }
      }

      // Restore the receipt list.
      this.receipts.set(previousReceipts);

      try {
        this.persist();
      } catch (rollbackError) {
        console.error(
          'Unable to restore customer receipts:',
          rollbackError
        );
      }

      throw error;
    }
  }

  // Resolve the payment method to its ledger account.
  private getPaymentAccountCode(
    method: CustomerReceipt['paymentMethod']
  ): string {
    switch (method) {
      case 'Cash':
        return '1001';

      case 'Bank Transfer':
        return '1010';

      case 'Card':
        return '1020';

      case 'Cheque':
        return '1030';

      case 'Other':
        throw new Error(
          'The payment method "Other" needs an assigned ledger account. ' +
          'Please select Cash, Bank Transfer, Card, or Cheque.'
        );
    }
  }

  // Round monetary values to two decimal places.
  private roundMoney(value: number): number {
    return Math.round(
      (value + Number.EPSILON) * 100
    ) / 100;
  }

  // Load receipts from local storage.
  private loadReceipts(): CustomerReceipt[] {
    try {
      const saved = localStorage.getItem(this.storageKey);

      return saved
        ? JSON.parse(saved) as CustomerReceipt[]
        : [];

    } catch (error) {
      console.error(
        'Unable to load customer receipts:',
        error
      );

      return [];
    }
  }

  // Persist receipts to local storage.
  private persist(): void {
    try {
      localStorage.setItem(
        this.storageKey,
        JSON.stringify(this.receipts())
      );

    } catch (error) {
      console.error(
        'Unable to save customer receipts:',
        error
      );

      throw new Error(
        'Could not save customer receipts to local storage.'
      );
    }
  }
}
