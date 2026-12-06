
export interface TenantContext {
    tenantId: string;
    tenantName: string;
  }
  
  export interface Company {
    id: string;
    name: string;
    code: string;
    legalName: string | null;
    countryCode: string;
    baseCurrencyCode: string;
    isActive: boolean;
    taxRegistrationNumber?: string | null;
    createdAtUtc?: string;
  }
  
  export interface AccountingBook {
    id: string;
    companyId: string;
    name: string;
    code: string;
    accountingBasis: string;
    currencyCode: string;
    isActive: boolean;
  }
  
  export interface CompanyContext {
    company: Company | null;
    accountingBook: AccountingBook | null;
  }
  