
import { CommonModule } from '@angular/common';
import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { CustomerService } from '../services/customer.service';
import { LucideCircleAlert, LucideListFilter, LucideLoaderCircle, LucidePlus, LucideSave, LucideSearch, LucideUsers, LucideX } from '@lucide/angular';

@Component({
  selector: 'app-customers',
  standalone: true,
  imports: [CommonModule, 
    FormsModule,
    LucidePlus,
    LucideCircleAlert,
    LucideUsers,
    LucideListFilter,
    LucideSearch,
    LucideLoaderCircle,
    LucideUsers,
    LucideX,
    LucideCircleAlert,
    LucideSave,

  ],
  templateUrl: './customers.component.html'
})
export class CustomersComponent implements OnInit {

  private customerService = inject(CustomerService);

  customers = this.customerService.customers;

  searchTerm = signal('');
  selectedStatus = signal<'All' | 'Active' | 'Inactive'>('All');

  showForm = signal(false);
  customerName = signal('');
  customerCodeValue = signal('');
  email = signal('');
  phone = signal('');
  address = signal('');
  taxNumber = signal('');

  errorMessage = signal('');
  loading = signal(false);

  filteredCustomers = computed(() => {

    const search = this.searchTerm().trim().toLowerCase();
    const status = this.selectedStatus();

    return this.customers().filter(customer => {

      const matchesSearch =
        !search ||
        customer.code.toLowerCase().includes(search) ||
        customer.name.toLowerCase().includes(search) ||
        customer.email.toLowerCase().includes(search) ||
        customer.phone.toLowerCase().includes(search);

      const matchesStatus =
        status === 'All' || customer.status === status;

      return matchesSearch && matchesStatus;
    });
  });

  totalCustomers = computed(() =>
    this.customers().length
  );

  ngOnInit(): void {
    this.loadCustomers();
  }

  loadCustomers(): void {
    this.loading.set(true);
    this.customerService.searchCustomers(this.searchTerm(), this.selectedStatus()).subscribe({
      next: response => {
        this.customerService.setCustomers(response.items);
        this.loading.set(false);
      },
      error: error => {
        this.errorMessage.set(this.getErrorMessage(error, 'Unable to load customers.'));
        this.loading.set(false);
      }
    });
  }

  openAddForm(): void {
    this.customerName.set('');
    this.customerCodeValue.set(this.customerCode());
    this.email.set('');
    this.phone.set('');
    this.address.set('');
    this.taxNumber.set('');
    this.errorMessage.set('');
    this.showForm.set(true);
  }

  closeForm(): void {
    this.showForm.set(false);
    this.errorMessage.set('');
  }

  saveCustomer(): void {

    const name = this.customerName().trim();

    if (!this.customerCodeValue().trim()) {
      this.errorMessage.set('Customer code is required.');
      return;
    }

    if (!name) {
      this.errorMessage.set('Customer name is required.');
      return;
    }

    const customerData = {
      customerCode: this.customerCodeValue().trim(),
      name,
      countryCode: 'AE',
      currencyCode: 'AED',
      paymentTermsDays: 30,
      creditLimit: 0,
      legalName: null,
      taxRegistrationNumber: this.taxNumber().trim() || null,
      email: this.email().trim() || null,
      phone: this.phone().trim() || null,
      address: this.address().trim() || null
    };

    this.customerService.createCustomer(customerData).subscribe({
      next: customer => {
        this.customerService.setCustomers([...this.customers(), customer]);
        this.closeForm();
      },
      error: error => this.errorMessage.set(
        this.getErrorMessage(error, 'Unable to create customer.')
      )
    });
  }

  updateSearch(value: string): void {
    this.searchTerm.set(value);
    this.loadCustomers();
  }

  updateStatus(value: 'All' | 'Active' | 'Inactive'): void {
    this.selectedStatus.set(value);
    this.loadCustomers();
  }

  customerCode(): string {
    const highest = this.customers().reduce((max, customer) => {
      const numericPart = Number(customer.code.replace(/^CUS-/, ''));
      return Number.isFinite(numericPart) ? Math.max(max, numericPart) : max;
    }, 0);
    return `CUS-${String(highest + 1).padStart(3, '0')}`;
  }

  private getErrorMessage(error: unknown, fallback: string): string {
    const candidate = error as { error?: { message?: string; detail?: string }; message?: string };
    return candidate?.error?.detail ?? candidate?.error?.message ?? candidate?.message ?? fallback;
  }
}
