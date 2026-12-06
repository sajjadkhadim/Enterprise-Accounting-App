
import { Injectable, computed, signal } from '@angular/core';
import {
  AccountingBook,
  Company
} from '../auth/tenant.models';

@Injectable({
  providedIn: 'root'
})
export class WorkspaceContextService {
  private readonly selectedCompanyState = signal<Company | null>(
    this.restore<Company>('selected_company')
  );

  private readonly selectedBookState = signal<AccountingBook | null>(
    this.restore<AccountingBook>('selected_accounting_book')
  );

  readonly selectedCompany = computed(
    () => this.selectedCompanyState()
  );

  readonly selectedAccountingBook = computed(
    () => this.selectedBookState()
  );

  readonly hasCompany = computed(
    () => this.selectedCompanyState() !== null
  );

  readonly hasAccountingBook = computed(
    () => this.selectedBookState() !== null
  );

  selectCompany(company: Company): void {
    this.selectedCompanyState.set(company);
    this.selectedBookState.set(null);

    localStorage.setItem(
      'selected_company',
      JSON.stringify(company)
    );

    localStorage.removeItem('selected_accounting_book');
  }

  selectAccountingBook(book: AccountingBook): void {
    const company = this.selectedCompanyState();

    if (!company || book.companyId !== company.id) {
      throw new Error(
        'The accounting book does not belong to the selected company.'
      );
    }

    this.selectedBookState.set(book);

    localStorage.setItem(
      'selected_accounting_book',
      JSON.stringify(book)
    );
  }

  clearCompanyContext(): void {
    this.selectedCompanyState.set(null);
    this.selectedBookState.set(null);

    localStorage.removeItem('selected_company');
    localStorage.removeItem('selected_accounting_book');
  }

  clearAccountingBook(): void {
    this.selectedBookState.set(null);
    localStorage.removeItem('selected_accounting_book');
  }

  private restore<T>(key: string): T | null {
    const storedValue = localStorage.getItem(key);

    if (!storedValue) {
      return null;
    }

    try {
      return JSON.parse(storedValue) as T;
    } catch {
      localStorage.removeItem(key);
      return null;
    }
  }
}
