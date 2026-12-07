
import { computed, inject, Injectable, signal } from '@angular/core';
import { PurchaseBill, PurchaseBillService } from './purchase-bill.service';

export type SupplierPaymentMethod =
  | 'Cash'
  | 'Bank Transfer'
  | 'Card'
  | 'Cheque'
  | 'Other';

export interface SupplierPayment {
  id: number;
  paymentNumber: string;
  billId: number;
  supplierId: number;
  paymentDate: string;
  amount: number;
  paymentMethod: SupplierPaymentMethod;
  reference: string;
  notes: string;
  createdAt: string;
}

export interface SupplierPaymentInput {
  billId: number;
  paymentDate: string;
  amount: number;
  paymentMethod: SupplierPaymentMethod;
  reference: string;
  notes: string;
}

@Injectable({
  providedIn: 'root'
})
export class SupplierPaymentService {
  private readonly storageKey = 'accounting_supplier_payments';
  private readonly billService = inject(PurchaseBillService);

  readonly payments = signal<SupplierPayment[]>(this.loadPayments());

  readonly totalPayments = computed(() => this.payments().length);

  getPaidAmount(billId: number): number {
    return this.payments()
      .filter(payment => payment.billId === billId)
      .reduce((total, payment) => total + payment.amount, 0);
  }

  getBalanceDue(bill: PurchaseBill): number {
    return Math.max(
      0,
      this.billService.calculateTotal(bill) - this.getPaidAmount(bill.id)
    );
  }

  getNextPaymentNumber(): string {
    const nextNumber =
      this.payments().reduce((max, payment) => {
        const number = Number(payment.paymentNumber.replace('SP-', ''));
        return Number.isFinite(number) ? Math.max(max, number) : max;
      }, 0) + 1;

    return `SP-${String(nextNumber).padStart(5, '0')}`;
  }

  recordPayment(data: SupplierPaymentInput): SupplierPayment {
    const bill = this.billService.getBill(data.billId);

    if (!bill) {
      throw new Error('The selected purchase bill could not be found.');
    }

    if (bill.status !== 'Posted') {
      throw new Error('Payments can only be recorded against posted bills.');
    }

    if (!Number.isFinite(data.amount) || data.amount <= 0) {
      throw new Error('Payment amount must be greater than zero.');
    }

    const balanceDue = this.getBalanceDue(bill);

    if (data.amount > balanceDue + 0.000001) {
      throw new Error(
        `Payment exceeds the outstanding balance of ${balanceDue.toFixed(2)}.`
      );
    }

    if (!data.paymentDate) {
      throw new Error('Please select a payment date.');
    }

    const payment: SupplierPayment = {
      id: this.getNextId(),
      paymentNumber: this.getNextPaymentNumber(),
      billId: bill.id,
      supplierId: bill.supplierId,
      paymentDate: data.paymentDate,
      amount: Number(data.amount),
      paymentMethod: data.paymentMethod,
      reference: data.reference.trim(),
      notes: data.notes.trim(),
      createdAt: new Date().toISOString()
    };

    const updatedPayments = [...this.payments(), payment];

    this.payments.set(updatedPayments);
    this.persist(updatedPayments);

    return payment;
  }

  private getNextId(): number {
    return this.payments().reduce(
      (max, payment) => Math.max(max, payment.id),
      0
    ) + 1;
  }

  private loadPayments(): SupplierPayment[] {
    try {
      const stored = localStorage.getItem(this.storageKey);
      return stored ? JSON.parse(stored) as SupplierPayment[] : [];
    } catch {
      return [];
    }
  }

  private persist(payments: SupplierPayment[]): void {
    localStorage.setItem(this.storageKey, JSON.stringify(payments));
  }
}
