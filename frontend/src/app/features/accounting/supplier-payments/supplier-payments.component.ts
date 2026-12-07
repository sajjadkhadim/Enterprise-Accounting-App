
import { CommonModule } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { SupplierService } from '../services/supplier.service';
import { PurchaseBill, PurchaseBillService } from '../services/purchase-bill.service';
import {
  SupplierPayment,
  SupplierPaymentMethod,
  SupplierPaymentService
} from '../services/supplier-payment.service';

@Component({
  selector: 'app-supplier-payments',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './supplier-payments.component.html'
})
export class SupplierPaymentsComponent {
  private readonly supplierService = inject(SupplierService);
  private readonly billService = inject(PurchaseBillService);
  private readonly paymentService = inject(SupplierPaymentService);

  readonly payments = this.paymentService.payments;
  readonly bills = this.billService.bills;

  readonly searchTerm = signal('');
  readonly showForm = signal(false);
  readonly errorMessage = signal('');
  readonly successMessage = signal('');

  readonly selectedBillId = signal<number | null>(null);
  readonly paymentDate = signal(new Date().toISOString().slice(0, 10));
  readonly amount = signal<number | null>(null);
  readonly paymentMethod = signal<SupplierPaymentMethod>('Bank Transfer');
  readonly reference = signal('');
  readonly notes = signal('');

  readonly outstandingBills = computed(() =>
    this.bills().filter(bill =>
      bill.status === 'Posted' &&
      this.paymentService.getBalanceDue(bill) > 0.009
    )
  );

  readonly selectedBill = computed(() => {
    const id = this.selectedBillId();
    return id === null ? null : this.billService.getBill(id) ?? null;
  });

  readonly selectedSupplierName = computed(() => {
    const bill = this.selectedBill();
    return bill ? this.supplierName(bill.supplierId) : '';
  });

  readonly selectedBillTotal = computed(() => {
    const bill = this.selectedBill();
    return bill ? this.billService.calculateTotal(bill) : 0;
  });

  readonly selectedBillPaid = computed(() => {
    const bill = this.selectedBill();
    return bill ? this.paymentService.getPaidAmount(bill.id) : 0;
  });

  readonly selectedBillBalance = computed(() => {
    const bill = this.selectedBill();
    return bill ? this.paymentService.getBalanceDue(bill) : 0;
  });

  readonly totalPaid = computed(() =>
    this.payments().reduce((total, payment) => total + payment.amount, 0)
  );

  readonly totalOutstanding = computed(() =>
    this.bills()
      .filter(bill => bill.status === 'Posted')
      .reduce(
        (total, bill) => total + this.paymentService.getBalanceDue(bill),
        0
      )
  );

  readonly filteredPayments = computed(() => {
    const term = this.searchTerm().trim().toLowerCase();

    return [...this.payments()]
      .sort((a, b) =>
        b.paymentDate.localeCompare(a.paymentDate) || b.id - a.id
      )
      .filter(payment => {
        if (!term) return true;

        const bill = this.billService.getBill(payment.billId);
        const supplier = this.supplierName(payment.supplierId);

        return [
          payment.paymentNumber,
          payment.reference,
          payment.paymentMethod,
          bill?.billNumber ?? '',
          supplier
        ].some(value => value.toLowerCase().includes(term));
      });
  });

  openForm(): void {
    this.resetForm();
    this.showForm.set(true);
    this.errorMessage.set('');
    this.successMessage.set('');
  }

  closeForm(): void {
    this.showForm.set(false);
    this.errorMessage.set('');
  }

  updateBill(value: number | string): void {
    const id = value === '' ? null : Number(value);
    this.selectedBillId.set(id);

    const bill = id === null ? null : this.billService.getBill(id);

    this.amount.set(
      bill ? this.paymentService.getBalanceDue(bill) : null
    );
    this.errorMessage.set('');
  }

  updateAmount(value: number | string): void {
    this.amount.set(value === '' ? null : Number(value));
  }

  updatePaymentDate(value: string): void {
    this.paymentDate.set(value);
  }

  updatePaymentMethod(value: SupplierPaymentMethod): void {
    this.paymentMethod.set(value);
  }

  updateReference(value: string): void {
    this.reference.set(value);
  }

  updateNotes(value: string): void {
    this.notes.set(value);
  }

  updateSearch(value: string): void {
    this.searchTerm.set(value);
  }

  savePayment(): void {
    this.errorMessage.set('');
    this.successMessage.set('');

    const bill = this.selectedBill();
    const amount = this.amount();

    if (!bill) {
      this.errorMessage.set('Please select a purchase bill.');
      return;
    }

    if (amount === null || !Number.isFinite(amount) || amount <= 0) {
      this.errorMessage.set('Enter a valid payment amount.');
      return;
    }

    try {
      const payment = this.paymentService.recordPayment({
        billId: bill.id,
        paymentDate: this.paymentDate(),
        amount,
        paymentMethod: this.paymentMethod(),
        reference: this.reference(),
        notes: this.notes()
      });

      this.successMessage.set(
        `${payment.paymentNumber} was recorded successfully.`
      );

      this.resetForm();
      this.showForm.set(false);
    } catch (error) {
      this.errorMessage.set(
        error instanceof Error ? error.message : 'Unable to record payment.'
      );
    }
  }

  supplierName(supplierId: number): string {
    return this.supplierService.getSupplier(supplierId)?.name ?? 'Unknown supplier';
  }

  billNumber(billId: number): string {
    return this.billService.getBill(billId)?.billNumber ?? 'Bill unavailable';
  }

  billTotal(bill: PurchaseBill): number {
    return this.billService.calculateTotal(bill);
  }

  billBalance(bill: PurchaseBill): number {
    return this.paymentService.getBalanceDue(bill);
  }

  paymentStatus(bill: PurchaseBill): 'Unpaid' | 'Partially Paid' | 'Paid' {
    const paid = this.paymentService.getPaidAmount(bill.id);
    const total = this.billTotal(bill);

    if (paid <= 0.009) return 'Unpaid';
    if (this.paymentService.getBalanceDue(bill) <= 0.009) return 'Paid';
    return 'Partially Paid';
  }

  private resetForm(): void {
    this.selectedBillId.set(null);
    this.paymentDate.set(new Date().toISOString().slice(0, 10));
    this.amount.set(null);
    this.paymentMethod.set('Bank Transfer');
    this.reference.set('');
    this.notes.set('');
    this.errorMessage.set('');
  }
}
