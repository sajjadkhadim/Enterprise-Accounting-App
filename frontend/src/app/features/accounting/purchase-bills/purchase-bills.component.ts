
import { CommonModule } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { SupplierService } from '../services/supplier.service';
import {
  PurchaseBill,
  PurchaseBillLine,
  PurchaseBillService,
  PurchaseBillStatus
} from '../services/purchase-bill.service';

@Component({
  selector: 'app-purchase-bills',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './purchase-bills.component.html'
})
export class PurchaseBillsComponent {
  private supplierService = inject(SupplierService);
  private billService = inject(PurchaseBillService);

  suppliers = this.supplierService.activeSuppliers;
  bills = this.billService.bills;

  searchTerm = signal('');
  selectedStatus = signal<'All' | PurchaseBillStatus>('All');

  showForm = signal(false);
  editingBill = signal<PurchaseBill | null>(null);
  errorMessage = signal('');
  successMessage = signal('');

  billDate = signal(new Date().toISOString().slice(0, 10));
  dueDate = signal(
    new Date(Date.now() + 30 * 24 * 60 * 60 * 1000)
      .toISOString().slice(0, 10)
  );
  supplierId = signal<number | null>(null);
  supplierInvoiceNumber = signal('');
  description = signal('');
  lines = signal<PurchaseBillLine[]>([
    { description: '', quantity: 1, unitPrice: 0, taxRate: 5 }
  ]);

  filteredBills = computed(() => {
    const term = this.searchTerm().trim().toLowerCase();
    const status = this.selectedStatus();

    return this.bills().filter(bill => {
      const supplierName =
        this.supplierService.getSupplier(bill.supplierId)?.name ?? '';

      const matchesSearch =
        !term ||
        [
          bill.billNumber,
          bill.supplierInvoiceNumber,
          bill.description,
          supplierName
        ].some(value => value.toLowerCase().includes(term));

      const matchesStatus =
        status === 'All' || bill.status === status;

      return matchesSearch && matchesStatus;
    }).sort((a, b) => b.billDate.localeCompare(a.billDate));
  });

  totalBills = computed(() => this.bills().length);

  postedBills = computed(() =>
    this.bills().filter(bill => bill.status === 'Posted').length
  );

  draftBills = computed(() =>
    this.bills().filter(bill => bill.status === 'Draft').length
  );

  postedBillTotal = computed(() =>
    this.bills()
      .filter(bill => bill.status === 'Posted')
      .reduce((total, bill) => total + this.billService.calculateTotal(bill), 0)
  );

  subtotal = computed(() =>
    this.lines().reduce(
      (total, line) => total + line.quantity * line.unitPrice,
      0
    )
  );

  taxTotal = computed(() =>
    this.lines().reduce(
      (total, line) =>
        total + (line.quantity * line.unitPrice * line.taxRate) / 100,
      0
    )
  );

  grandTotal = computed(() => this.subtotal() + this.taxTotal());

  supplierName(supplierId: number): string {
    return this.supplierService.getSupplier(supplierId)?.name ?? 'Supplier unavailable';
  }

  openAddForm(): void {
    this.resetForm();
    this.editingBill.set(null);
    this.supplierId.set(this.suppliers()[0]?.id ?? null);
    this.showForm.set(true);
  }

  openEditForm(bill: PurchaseBill): void {
    if (bill.status !== 'Draft') return;

    this.editingBill.set(bill);
    this.billDate.set(bill.billDate);
    this.dueDate.set(bill.dueDate);
    this.supplierId.set(bill.supplierId);
    this.supplierInvoiceNumber.set(bill.supplierInvoiceNumber);
    this.description.set(bill.description);
    this.lines.set(bill.lines.map(line => ({ ...line })));
    this.errorMessage.set('');
    this.showForm.set(true);
  }

  closeForm(): void {
    this.showForm.set(false);
    this.errorMessage.set('');
  }

  addLine(): void {
    this.lines.update(current => [
      ...current,
      { description: '', quantity: 1, unitPrice: 0, taxRate: 5 }
    ]);
  }

  removeLine(index: number): void {
    if (this.lines().length <= 1) return;

    this.lines.update(current =>
      current.filter((_, lineIndex) => lineIndex !== index)
    );
  }

  updateLine(
    index: number,
    field: keyof PurchaseBillLine,
    value: string | number
  ): void {
    this.lines.update(current =>
      current.map((line, lineIndex) => {
        if (lineIndex !== index) return line;

        if (field === 'description') {
          return { ...line, description: String(value) };
        }

        return { ...line, [field]: Number(value) };
      })
    );
  }

  saveBill(status: 'Draft' | 'Posted'): void {
    this.errorMessage.set('');
    this.successMessage.set('');

    const supplierId = this.supplierId();
    const billDate = this.billDate();
    const dueDate = this.dueDate();
    const lines = this.lines();

    if (supplierId === null || !this.supplierService.getSupplier(supplierId)) {
      this.errorMessage.set('Please select a valid supplier.');
      return;
    }

    if (!billDate || !dueDate || dueDate < billDate) {
      this.errorMessage.set('Please enter valid bill and due dates.');
      return;
    }

    if (!lines.length || lines.some(line =>
      !line.description.trim() ||
      !Number.isFinite(line.quantity) ||
      !Number.isFinite(line.unitPrice) ||
      !Number.isFinite(line.taxRate) ||
      line.quantity <= 0 ||
      line.unitPrice < 0 ||
      line.taxRate < 0
    )) {
      this.errorMessage.set(
        'Each line needs a description, positive quantity, and valid non-negative price and tax rate.'
      );
      return;
    }

    if (status === 'Posted' && this.grandTotal() <= 0) {
      this.errorMessage.set('A posted bill must have a total greater than zero.');
      return;
    }

    const editing = this.editingBill();

    const billData = {
      billNumber: editing?.billNumber ?? this.billService.getNextBillNumber(),
      supplierId,
      supplierInvoiceNumber: this.supplierInvoiceNumber().trim(),
      billDate,
      dueDate,
      description: this.description().trim(),
      lines: lines.map(line => ({ ...line })),
      status
    };

    if (editing) {
      this.billService.updateBill({
        ...editing,
        ...billData
      });

      this.successMessage.set(
        status === 'Posted' ? 'Purchase bill posted.' : 'Draft bill updated.'
      );
    } else {
      const bill = this.billService.saveBill(billData);
      this.successMessage.set(
        status === 'Posted'
          ? `Purchase bill ${bill.billNumber} posted.`
          : `Purchase bill ${bill.billNumber} saved as draft.`
      );
    }

    this.closeForm();
    this.resetForm();
  }

  updateSearch(value: string): void {
    this.searchTerm.set(value);
  }

  updateStatus(value: 'All' | PurchaseBillStatus): void {
    this.selectedStatus.set(value);
  }

  updateSupplier(value: string | number): void {
    this.supplierId.set(value === '' ? null : Number(value));
  }

  updateBillDate(value: string): void {
    this.billDate.set(value);
  }

  updateDueDate(value: string): void {
    this.dueDate.set(value);
  }

  private resetForm(): void {
    this.billDate.set(new Date().toISOString().slice(0, 10));
    this.dueDate.set(
      new Date(Date.now() + 30 * 24 * 60 * 60 * 1000)
        .toISOString().slice(0, 10)
    );
    this.supplierId.set(null);
    this.supplierInvoiceNumber.set('');
    this.description.set('');
    this.lines.set([
      { description: '', quantity: 1, unitPrice: 0, taxRate: 5 }
    ]);
    this.errorMessage.set('');
  }

  billServiceTotal(bill: PurchaseBill): number {
    return this.billService.calculateTotal(bill);
  }
  
  lineTotal(line: PurchaseBillLine): number {
    const subtotal = line.quantity * line.unitPrice;
    const tax = subtotal * line.taxRate / 100;
  
    return subtotal + tax;
  }
}
