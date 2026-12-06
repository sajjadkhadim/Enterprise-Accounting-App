
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiService } from '../../core/services/api.service';
import { AccountingBook, Company } from '../../core/auth/tenant.models';

@Injectable({
  providedIn: 'root'
})
export class CompanyService {
  private readonly api = inject(ApiService);

  getCompanies(): Observable<Company[]> {
    return this.api.get<Company[]>('companies');
  }

  getCompany(id: string): Observable<Company> {
    return this.api.get<Company>(`companies/${id}`);
  }

  getAccountingBooks(companyId: string): Observable<AccountingBook[]> {
    return this.api.get<AccountingBook[]>(
      `companies/${companyId}/accounting-books`
    );
  }
}
