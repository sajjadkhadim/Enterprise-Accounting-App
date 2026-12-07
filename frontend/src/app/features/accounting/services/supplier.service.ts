
import { Injectable, computed, signal } from '@angular/core';

export interface Supplier {
  id: number;
  code: string;
  name: string;
  email: string;
  phone: string;
  address: string;
  taxNumber: string;
  openingBalance: number;
  status: 'Active' | 'Inactive';
  createdAt: string;
}

@Injectable({ providedIn: 'root' })
export class SupplierService {
  private readonly storageKey = 'accounting_suppliers';

  private readonly initialSuppliers: Supplier[] = [
    {
      id: 1,
      code: 'SUP-001',
      name: 'Emirates Office Supplies LLC',
      email: 'accounts@emiratesoffice.example',
      phone: '+971 4 555 0101',
      address: 'Dubai, UAE',
      taxNumber: '',
      openingBalance: 0,
      status: 'Active',
      createdAt: new Date().toISOString()
    },
    {
      id: 2,
      code: 'SUP-002',
      name: 'Gulf Technology Trading',
      email: 'finance@gulftech.example',
      phone: '+971 4 555 0102',
      address: 'Sharjah, UAE',
      taxNumber: '',
      openingBalance: 0,
      status: 'Active',
      createdAt: new Date().toISOString()
    }
  ];

  suppliers = signal<Supplier[]>(this.loadSuppliers());

  activeSuppliers = computed(() =>
    this.suppliers().filter(supplier => supplier.status === 'Active')
  );

  totalSuppliers = computed(() => this.suppliers().length);

  getSupplier(id: number): Supplier | undefined {
    return this.suppliers().find(supplier => supplier.id === id);
  }

  addSupplier(
    data: Omit<Supplier, 'id' | 'createdAt'>
  ): Supplier {
    const supplier: Supplier = {
      ...data,
      id: this.getNextId(),
      createdAt: new Date().toISOString()
    };

    this.suppliers.update(current => [...current, supplier]);
    this.persist();

    return supplier;
  }

  updateSupplier(updatedSupplier: Supplier): void {
    this.suppliers.update(current =>
      current.map(supplier =>
        supplier.id === updatedSupplier.id
          ? { ...updatedSupplier }
          : supplier
      )
    );

    this.persist();
  }

  deleteSupplier(id: number): boolean {
    if (!this.getSupplier(id)) return false;

    this.suppliers.update(current =>
      current.filter(supplier => supplier.id !== id)
    );

    this.persist();
    return true;
  }

  getNextCode(): string {
    const nextNumber =
      this.suppliers().reduce((max, supplier) => {
        const number = Number(supplier.code.replace('SUP-', ''));
        return Number.isFinite(number) ? Math.max(max, number) : max;
      }, 0) + 1;

    return `SUP-${String(nextNumber).padStart(3, '0')}`;
  }

  private getNextId(): number {
    return (
      this.suppliers().reduce(
        (max, supplier) => Math.max(max, supplier.id),
        0
      ) + 1
    );
  }

  private loadSuppliers(): Supplier[] {
    try {
      const saved = localStorage.getItem(this.storageKey);

      if (saved) {
        const parsed = JSON.parse(saved);

        if (Array.isArray(parsed)) return parsed;
      }
    } catch {
      // Use the initial supplier list if stored data cannot be read.
    }

    return this.initialSuppliers;
  }

  private persist(): void {
    localStorage.setItem(
      this.storageKey,
      JSON.stringify(this.suppliers())
    );
  }
}
