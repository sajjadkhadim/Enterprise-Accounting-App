
export interface ChartOfAccounts {
    id: string;
    accountingBookId: string;
    name: string;
    code: string;
    description?: string | null;
    isActive: boolean;
    createdAtUtc?: string;
  }
  
  export interface CreateChartOfAccountsRequest {
    accountingBookId: string;
    name: string;
    code: string;
    description?: string | null;
  }
  