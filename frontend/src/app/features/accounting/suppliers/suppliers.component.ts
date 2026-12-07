
import { CommonModule } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { Supplier, SupplierService } from '../services/supplier.service';

@Component({
  selector: 'app-suppliers',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './suppliers.component.html'
})
export class SuppliersComponent {
  private supplierService = inject(SupplierService);

  suppliers = this.supplierService.suppliers;

  searchTerm = signal('');
  selectedStatus = signal<'All' | 'Active' | 'Inactive'>('All');

  showForm = signal(false);
  editingSupplier = signal<Supplier | null>(null);

  supplierName = signal('');
  email = signal('');
  phone = signal('');
  address = signal('');
  taxNumber = signal('');
  openingBalance = signal(0);
  status = signal<'Active' | 'Inactive'>('Active');

  errorMessage = signal('');
  successMessage = signal('');

  filteredSuppliers = computed(() => {
    const term = this.searchTerm().trim().toLowerCase();
    const status = this.selectedStatus();

    return this.suppliers().filter(supplier => {
      const matchesSearch =
        !term ||
        [
          supplier.code,
          supplier.name,
          supplier.email,
          supplier.phone,
          supplier.taxNumber
        ].some(value => value.toLowerCase().includes(term));

      const matchesStatus =
        status === 'All' || supplier.status === status;

      return matchesSearch && matchesStatus;
    });
  });

  totalSuppliers = computed(() => this.suppliers().length);

  activeSuppliers = computed(() =>
    this.suppliers().filter(supplier => supplier.status === 'Active').length
  );

  inactiveSuppliers = computed(() =>
    this.suppliers().filter(supplier => supplier.status === 'Inactive').length
  );

  totalOpeningBalance = computed(() =>
    this.suppliers().reduce(
      (total, supplier) => total + (Number(supplier.openingBalance) || 0),
      0
    )
  );

  openAddForm(): void {
    this.resetForm();
    this.editingSupplier.set(null);
    this.showForm.set(true);
  }

  openEditForm(supplier: Supplier): void {
    this.editingSupplier.set(supplier);
    this.supplierName.set(supplier.name);
    this.email.set(supplier.email);
    this.phone.set(supplier.phone);
    this.address.set(supplier.address);
    this.taxNumber.set(supplier.taxNumber);
    this.openingBalance.set(supplier.openingBalance);
    this.status.set(supplier.status);
    this.errorMessage.set('');
    this.showForm.set(true);
  }

  closeForm(): void {
    this.showForm.set(false);
    this.errorMessage.set('');
  }

  saveSupplier(): void {
    this.errorMessage.set('');
    this.successMessage.set('');

    const name = this.supplierName().trim();
    const email = this.email().trim();
    const openingBalance = Number(this.openingBalance());

    if (!name) {
      this.errorMessage.set('Please enter the supplier name.');
      return;
    }

    if (
      !Number.isFinite(openingBalance) ||
      openingBalance < 0
    ) {
      this.errorMessage.set('Enter a valid non-negative opening balance.');
      return;
    }

    const editing = this.editingSupplier();

    const supplierData = {
      code: editing?.code ?? this.supplierService.getNextCode(),
      name,
      email,
      phone: this.phone().trim(),
      address: this.address().trim(),
      taxNumber: this.taxNumber().trim(),
      openingBalance,
      status: this.status()
    };

    if (editing) {
      this.supplierService.updateSupplier({
        ...editing,
        ...supplierData
      });

      this.successMessage.set('Supplier updated successfully.');
    } else {
      this.supplierService.addSupplier(supplierData);
      this.successMessage.set('Supplier added successfully.');
    }

    this.closeForm();
    this.resetForm();
  }

  deleteSupplier(supplier: Supplier): void {
    const confirmed = window.confirm(
      `Are you sure you want to delete ${supplier.name}?`
    );

    if (!confirmed) return;

    const deleted = this.supplierService.deleteSupplier(supplier.id);

    this.successMessage.set(
      deleted
        ? 'Supplier deleted successfully.'
        : 'Supplier could not be found.'
    );
  }

  updateSearch(value: string): void {
    this.searchTerm.set(value);
  }

  updateStatus(value: 'All' | 'Active' | 'Inactive'): void {
    this.selectedStatus.set(value);
  }

  updateOpeningBalance(value: string | number): void {
    this.openingBalance.set(Number(value));
  }

  private resetForm(): void {
    this.supplierName.set('');
    this.email.set('');
    this.phone.set('');
    this.address.set('');
    this.taxNumber.set('');
    this.openingBalance.set(0);
    this.status.set('Active');
    this.errorMessage.set('');
  }
}
