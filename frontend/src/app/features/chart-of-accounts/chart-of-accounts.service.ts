
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { ApiService } from '../../core/services/api.service';
import {
  ChartOfAccounts,
  CreateChartOfAccountsRequest
} from './chart-of-accounts.models';

export interface ChartAccount {
  id: string;
  chartOfAccountsId: string;
  parentAccountId: string | null;
  code: string;
  name: string;
  accountType: number;
  accountCategory: number;
  cashFlowCategory: number;
  isCashOrCashEquivalent: boolean;
  isPostingAllowed: boolean;
  isActive: boolean;
  level: number;
  createdAtUtc: string;
}

export interface CreateAccountRequest {
  chartOfAccountsId: string;
  parentAccountId: string | null;
  code: string;
  name: string;
  accountType: number;
  accountCategory: number;
  cashFlowCategory: number;
  isCashOrCashEquivalent: boolean;
  level: number;
  isPostingAllowed: boolean;
}

export interface UpdateAccountRequest {
  name: string;
  cashFlowCategory: number;
  isCashOrCashEquivalent: boolean;
  isPostingAllowed: boolean;
  isActive: boolean;
}

export interface MoveAccountInHierarchyRequest {
  parentAccountId: string | null;
}

@Injectable({
  providedIn: 'root'
})
export class ChartOfAccountsService {
  private readonly api = inject(ApiService);

  getCharts(accountingBookId: string): Observable<ChartOfAccounts[]> {
    return this.api.get<ChartOfAccounts[]>(
      `charts-of-accounts?accountingBookId=${encodeURIComponent(accountingBookId)}`
    );
  }

  getChart(id: string): Observable<ChartOfAccounts> {
    return this.api.get<ChartOfAccounts>(`charts-of-accounts/${id}`);
  }

  getAccounts(chartId: string): Observable<ChartAccount[]> {
    return this.api.get<ChartAccount[]>(
      `charts-of-accounts/${chartId}/accounts`
    );
  }

  getAccount(id: string): Observable<ChartAccount> {
    return this.api.get<ChartAccount>(
      `general-ledger/accounts/${id}`
    );
  }

  createChart(
    request: CreateChartOfAccountsRequest
  ): Observable<ChartOfAccounts> {
    return this.api.post<ChartOfAccounts>(
      'charts-of-accounts',
      request
    );
  }

  createAccount(
    request: CreateAccountRequest
  ): Observable<ChartAccount> {
    return this.api.post<ChartAccount>(
      'general-ledger/accounts',
      request
    );
  }

  updateAccount(
    id: string,
    request: UpdateAccountRequest
  ): Observable<ChartAccount> {
    return this.api.put<ChartAccount>(
      `general-ledger/accounts/${id}`,
      request
    );
  }

  moveAccount(
    id: string,
    request: MoveAccountInHierarchyRequest
  ): Observable<ChartAccount> {
    return this.api.put<ChartAccount>(
      `general-ledger/accounts/${id}/hierarchy`,
      request
    );
  }
}
