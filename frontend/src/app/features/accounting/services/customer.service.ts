import { Injectable, computed, inject, signal } from '@angular/core';
import { Observable, map } from 'rxjs';
import { ApiService } from '../../../core/services/api.service';

export type CustomerStatus = 'Active' | 'Inactive' | 'OnHold';

export interface Customer {
  id: string;
  code: string;
  name: string;
  email: string;
  phone: string;
  address: string;
  taxNumber: string;
  openingBalance: number;
  status: CustomerStatus;
  createdAt: string;
  countryCode: string;
  currencyCode: string;
  paymentTermsDays: number;
  creditLimit: number;
  legalName: string;
}

interface CustomerApiResponse {
  id: string;
  customerCode: string;
  name: string;
  legalName?: string | null;
  taxRegistrationNumber?: string | null;
  email?: string | null;
  phone?: string | null;
  address?: string | null;
  countryCode: string;
  currencyCode: string;
  paymentTermsDays: number;
  creditLimit: number;
  status: number | string;
  createdAtUtc: string;
}

interface CustomerSearchResponse {
  totalCount: number;
  items: CustomerApiResponse[];
}

export interface CreateCustomerRequest {
  customerCode: string;
  name: string;
  countryCode: string;
  currencyCode: string;
  paymentTermsDays: number;
  creditLimit: number;
  legalName: string | null;
  taxRegistrationNumber: string | null;
  email: string | null;
  phone: string | null;
  address: string | null;
}

const endpoint = 'accounts-receivable/customers';

@Injectable({ providedIn: 'root' })
export class CustomerService {
  private readonly api = inject(ApiService);

  readonly customers = signal<Customer[]>([]);
  readonly activeCustomers = computed(() =>
    this.customers().filter(customer => customer.status === 'Active')
  );

  searchCustomers(searchTerm = '', status: 'All' | CustomerStatus = 'All'):
    Observable<{ totalCount: number; items: Customer[] }> {
    const params: Record<string, string | number> = {
      pageNumber: 1,
      pageSize: 100
    };
    if (searchTerm.trim()) params['searchTerm'] = searchTerm.trim();
    if (status !== 'All') params['status'] = status;

    return this.api.get<CustomerSearchResponse>(endpoint, params).pipe(
      map(response => ({
        ...response,
        items: response.items.map(item => this.mapCustomer(item))
      }))
    );
  }

  getCustomer(id: string): Observable<Customer> {
    return this.api.get<CustomerApiResponse>(`${endpoint}/${id}`).pipe(
      map(item => this.mapCustomer(item))
    );
  }

  createCustomer(request: CreateCustomerRequest): Observable<Customer> {
    return this.api.post<CustomerApiResponse, CreateCustomerRequest>(endpoint, request).pipe(
      map(item => this.mapCustomer(item))
    );
  }

  setCustomers(customers: Customer[]): void {
    this.customers.set(customers);
  }

  private mapCustomer(item: CustomerApiResponse): Customer {
    const status = typeof item.status === 'number'
      ? ({ 1: 'Active', 2: 'Inactive', 3: 'OnHold' } as const)[item.status] ?? 'Inactive'
      : item.status;

    return {
      id: item.id,
      code: item.customerCode,
      name: item.name,
      legalName: item.legalName ?? '',
      email: item.email ?? '',
      phone: item.phone ?? '',
      address: item.address ?? '',
      taxNumber: item.taxRegistrationNumber ?? '',
      openingBalance: 0,
      status: status as CustomerStatus,
      createdAt: item.createdAtUtc,
      countryCode: item.countryCode,
      currencyCode: item.currencyCode,
      paymentTermsDays: item.paymentTermsDays,
      creditLimit: item.creditLimit
    };
  }
}
