
import { Injectable, computed, signal } from '@angular/core';

export type PurchaseBillStatus = 'Draft' | 'Posted' | 'Void';

export interface PurchaseBillLine {
  description: string;
  quantity: number;
  unitPrice: number;
  taxRate: number;
}

export interface PurchaseBill {
  id: number;
  billNumber: string;
  supplierId: number;
  supplierInvoiceNumber: string;
  billDate: string;
  dueDate: string;
  description: string;
  lines: PurchaseBillLine[];
  status: PurchaseBillStatus;
  createdAt: string;
}

@Injectable({ providedIn: 'root' })
export class PurchaseBillService {
  private readonly storageKey = 'accounting_purchase_bills';

  bills = signal<PurchaseBill[]>(this.loadBills());

  postedBills = computed(() =>
    this.bills().filter(bill => bill.status === 'Posted')
  );

  draftBills = computed(() =>
    this.bills().filter(bill => bill.status === 'Draft')
  );

  getBill(id: number): PurchaseBill | undefined {
    return this.bills().find(bill => bill.id === id);
  }

  getNextBillNumber(): string {
    const nextId =
      this.bills().reduce((max, bill) => Math.max(max, bill.id), 0) + 1;

    return `PB-${String(nextId).padStart(5, '0')}`;
  }

  calculateSubtotal(bill: PurchaseBill): number {
    return bill.lines.reduce(
      (total, line) => total + line.quantity * line.unitPrice,
      0
    );
  }

  calculateTax(bill: PurchaseBill): number {
    return bill.lines.reduce(
      (total, line) =>
        total + (line.quantity * line.unitPrice * line.taxRate) / 100,
      0
    );
  }

  calculateTotal(bill: PurchaseBill): number {
    return this.calculateSubtotal(bill) + this.calculateTax(bill);
  }

  saveBill(
    data: Omit<PurchaseBill, 'id' | 'createdAt'>
  ): PurchaseBill {
    const bill: PurchaseBill = {
      ...data,
      id: this.getNextId(),
      lines: data.lines.map(line => ({ ...line })),
      createdAt: new Date().toISOString()
    };

    this.bills.update(current => [...current, bill]);
    this.persist();

    return bill;
  }

  updateBill(updatedBill: PurchaseBill): void {
    this.bills.update(current =>
      current.map(bill =>
        bill.id === updatedBill.id
          ? { ...updatedBill, lines: updatedBill.lines.map(line => ({ ...line })) }
          : bill
      )
    );

    this.persist();
  }

  private getNextId(): number {
    return (
      this.bills().reduce((max, bill) => Math.max(max, bill.id), 0) + 1
    );
  }

  private loadBills(): PurchaseBill[] {
    try {
      const saved = localStorage.getItem(this.storageKey);
      if (!saved) return [];

      const parsed: unknown = JSON.parse(saved);
      return Array.isArray(parsed) ? parsed as PurchaseBill[] : [];
    } catch {
      return [];
    }
  }

  private persist(): void {
    localStorage.setItem(this.storageKey, JSON.stringify(this.bills()));
  }
}
