
import { CommonModule } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { AccountingDataService } from '../services/accounting-data.service';

type TransactionStatus = 'Posted' | 'Draft';

interface LedgerTransaction {
  id: number;
  date: string;
  journalNumber: string;
  reference: string;
  accountCode: string;
  accountName: string;
  description: string;
  debit: number;
  credit: number;
  status: TransactionStatus;
}

interface LedgerAccount {
  code: string;
  name: string;

  // Debit-positive convention:
  // Debit balances are positive; credit balances are negative.
  openingBalance: number;
}

interface LedgerTransactionWithBalance extends LedgerTransaction {
  runningBalance: number;
}

@Component({
  selector: 'app-general-ledger',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './general-ledger.component.html',
  styleUrl: './general-ledger.component.scss'
})
export class GeneralLedgerComponent {

  private accountingService = inject(AccountingDataService);
  // --------------------------------------------------
  // Account opening balances
  // --------------------------------------------------

  accountOpeningBalances = signal<LedgerAccount[]>([
    {
      code: '1001',
      name: 'Cash',
      openingBalance: 10000
    },
    {
      code: '1101',
      name: 'Accounts Receivable',
      openingBalance: 0
    },
    {
      code: '4001',
      name: 'Sales Revenue',
      openingBalance: 0
    },
    {
      code: '5001',
      name: 'Office Expenses',
      openingBalance: 0
    }
  ]);

  // --------------------------------------------------
  // Filters
  // --------------------------------------------------

  searchTerm = signal('');
  selectedAccount = signal('all');
  selectedStatus = signal('all');
  postedOnly = signal(true);

  startDate = signal('');
  endDate = signal('');

  // --------------------------------------------------
  // Pagination
  // --------------------------------------------------

  currentPage = signal(1);
  pageSize = signal(10);

  // --------------------------------------------------
  // Sample ledger transactions
  // --------------------------------------------------

  transactions = computed<LedgerTransaction[]>(() => {
    return this.accountingService.journalEntries().flatMap(entry =>
      entry.lines.map((line, index) => {
        const account = this.accountingService.getAccount(
          line.accountCode
        );
  
        return {
          id: entry.id * 1000 + index,
          date: entry.date,
          journalNumber: entry.reference,
          reference: entry.reference,
          accountCode: line.accountCode,
          accountName: account?.name ?? 'Unknown Account',
          description: line.description || entry.description,
          debit: Number(line.debit || 0),
          credit: Number(line.credit || 0),
          status: entry.status
        };
      })
    );
  });

  // --------------------------------------------------
  // Account dropdown options
  // --------------------------------------------------

  accounts = computed(() => this.accountOpeningBalances());

  // --------------------------------------------------
  // Transactions with account-specific running balances
  // --------------------------------------------------

  allTransactionsWithBalance = computed<
    LedgerTransactionWithBalance[]
  >(() => {
    const openingBalances = new Map<string, number>();

    this.accountOpeningBalances().forEach(account => {
      openingBalances.set(account.code, account.openingBalance);
    });

    const balanceByAccount = new Map(openingBalances);

    const eligibleTransactions = this.transactions()
      .filter(transaction =>
        !this.postedOnly() || transaction.status === 'Posted'
      )
      .sort((a, b) => {
        const dateComparison = a.date.localeCompare(b.date);
        return dateComparison !== 0
          ? dateComparison
          : a.id - b.id;
      });

    return eligibleTransactions.map(transaction => {
      const previousBalance =
        balanceByAccount.get(transaction.accountCode) ?? 0;

      const runningBalance =
        previousBalance + transaction.debit - transaction.credit;

      balanceByAccount.set(
        transaction.accountCode,
        runningBalance
      );

      return {
        ...transaction,
        runningBalance
      };
    });
  });

  // --------------------------------------------------
  // Filtered transactions
  // --------------------------------------------------

  filteredTransactions = computed<
    LedgerTransactionWithBalance[]
  >(() => {
    const search = this.searchTerm().toLowerCase().trim();

    return this.allTransactionsWithBalance()
      .filter(transaction => {
        const matchesSearch =
          !search ||
          transaction.journalNumber.toLowerCase().includes(search) ||
          transaction.reference.toLowerCase().includes(search) ||
          transaction.accountCode.toLowerCase().includes(search) ||
          transaction.accountName.toLowerCase().includes(search) ||
          transaction.description.toLowerCase().includes(search);

        const matchesAccount =
          this.selectedAccount() === 'all' ||
          transaction.accountCode === this.selectedAccount();

        const matchesStatus =
          this.selectedStatus() === 'all' ||
          transaction.status === this.selectedStatus();

        const matchesStartDate =
          !this.startDate() ||
          transaction.date >= this.startDate();

        const matchesEndDate =
          !this.endDate() ||
          transaction.date <= this.endDate();

        return matchesSearch &&
          matchesAccount &&
          matchesStatus &&
          matchesStartDate &&
          matchesEndDate;
      });
  });

  // --------------------------------------------------
  // Transaction totals
  // --------------------------------------------------

  totalDebit = computed(() =>
    this.filteredTransactions().reduce(
      (total, transaction) => total + transaction.debit,
      0
    )
  );

  totalCredit = computed(() =>
    this.filteredTransactions().reduce(
      (total, transaction) => total + transaction.credit,
      0
    )
  );

  netMovement = computed(() =>
    this.totalDebit() - this.totalCredit()
  );

  // --------------------------------------------------
  // Selected account and period balances
  // --------------------------------------------------

  selectedAccountDetails = computed(() => {
    if (this.selectedAccount() === 'all') {
      return null;
    }

    return this.accountOpeningBalances().find(
      account => account.code === this.selectedAccount()
    ) ?? null;
  });

  accountPeriodTransactions = computed(() => {
    const accountCode = this.selectedAccount();

    if (accountCode === 'all') {
      return [];
    }

    return this.allTransactionsWithBalance().filter(transaction => {
      const matchesAccount = transaction.accountCode === accountCode;

      const matchesStartDate =
        !this.startDate() ||
        transaction.date >= this.startDate();

      const matchesEndDate =
        !this.endDate() ||
        transaction.date <= this.endDate();

      return matchesAccount && matchesStartDate && matchesEndDate;
    });
  });

  openingBalance = computed<number | null>(() => {
    const account = this.selectedAccountDetails();

    if (!account) {
      return null;
    }

    const transactionsBeforePeriod =
      this.allTransactionsWithBalance().filter(transaction =>
        transaction.accountCode === account.code &&
        !!this.startDate() &&
        transaction.date < this.startDate()
      );

    return transactionsBeforePeriod.reduce(
      (balance, transaction) =>
        balance + transaction.debit - transaction.credit,
      account.openingBalance
    );
  });

  accountPeriodDebit = computed(() =>
    this.accountPeriodTransactions().reduce(
      (total, transaction) => total + transaction.debit,
      0
    )
  );

  accountPeriodCredit = computed(() =>
    this.accountPeriodTransactions().reduce(
      (total, transaction) => total + transaction.credit,
      0
    )
  );

  closingBalance = computed<number | null>(() => {
    const opening = this.openingBalance();

    if (opening === null) {
      return null;
    }

    return opening +
      this.accountPeriodDebit() -
      this.accountPeriodCredit();
  });

  // --------------------------------------------------
  // Pagination
  // --------------------------------------------------

  totalRecords = computed(() =>
    this.filteredTransactions().length
  );

  totalPages = computed(() =>
    Math.max(
      1,
      Math.ceil(this.totalRecords() / this.pageSize())
    )
  );

  paginatedTransactions = computed(() => {
    const start = (this.currentPage() - 1) * this.pageSize();

    return this.filteredTransactions().slice(
      start,
      start + this.pageSize()
    );
  });

  startRecord = computed(() =>
    this.totalRecords() === 0
      ? 0
      : (this.currentPage() - 1) * this.pageSize() + 1
  );

  endRecord = computed(() =>
    Math.min(
      this.currentPage() * this.pageSize(),
      this.totalRecords()
    )
  );

  // --------------------------------------------------
  // Filter handlers
  // --------------------------------------------------

  updateSearch(value: string): void {
    this.searchTerm.set(value);
    this.currentPage.set(1);
  }

  updateAccount(value: string): void {
    this.selectedAccount.set(value);
    this.currentPage.set(1);
  }

  updateStatus(value: string): void {
    this.selectedStatus.set(value);
    this.currentPage.set(1);
  }

  updatePostedOnly(value: boolean): void {
    this.postedOnly.set(value);
    this.currentPage.set(1);
  }

  updateStartDate(value: string): void {
    this.startDate.set(value);
    this.currentPage.set(1);
  }

  updateEndDate(value: string): void {
    this.endDate.set(value);
    this.currentPage.set(1);
  }

  clearFilters(): void {
    this.searchTerm.set('');
    this.selectedAccount.set('all');
    this.selectedStatus.set('all');
    this.postedOnly.set(true);
    this.startDate.set('');
    this.endDate.set('');
    this.currentPage.set(1);
  }

  // --------------------------------------------------
  // Pagination handlers
  // --------------------------------------------------

  previousPage(): void {
    if (this.currentPage() > 1) {
      this.currentPage.update(page => page - 1);
    }
  }

  nextPage(): void {
    if (this.currentPage() < this.totalPages()) {
      this.currentPage.update(page => page + 1);
    }
  }

  changePageSize(value: number): void {
    this.pageSize.set(value);
    this.currentPage.set(1);
  }

  // --------------------------------------------------
  // CSV export
  // --------------------------------------------------

  exportCsv(): void {
    const headers = [
      'Date',
      'Journal Number',
      'Reference',
      'Account Code',
      'Account Name',
      'Description',
      'Debit',
      'Credit',
      'Running Balance',
      'Status'
    ];

    const rows = this.filteredTransactions().map(transaction => [
      transaction.date,
      transaction.journalNumber,
      transaction.reference,
      transaction.accountCode,
      transaction.accountName,
      transaction.description,
      transaction.debit,
      transaction.credit,
      transaction.runningBalance,
      transaction.status
    ]);

    const escapeCsv = (value: string | number): string =>
      `"${String(value).replace(/"/g, '""')}"`;

    const csv = [
      headers.map(escapeCsv).join(','),
      ...rows.map(row => row.map(escapeCsv).join(','))
    ].join('\n');

    const blob = new Blob(
      ['\uFEFF', csv],
      { type: 'text/csv;charset=utf-8;' }
    );

    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');

    link.href = url;
    link.download = 'general-ledger.csv';

    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);

    URL.revokeObjectURL(url);
  }
}
