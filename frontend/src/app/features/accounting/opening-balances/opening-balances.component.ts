
import { CommonModule } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import {
  AccountingDataService,
  AccountOpeningBalance
} from '../services/accounting-data.service';
import { LucideAlertTriangle, LucideCircleAlert, LucideCircleCheck, LucideScale, LucideTrendingDown, LucideTrendingUp, LucideWallet } from '@lucide/angular';

interface OpeningBalanceRow {
  code: string;
  name: string;
  debit: number;
  credit: number;
}

@Component({
  selector: 'app-opening-balances',
  standalone: true,
  imports: [CommonModule, FormsModule,
    LucideCircleCheck,
    LucideCircleAlert,
    LucideWallet,
    LucideTrendingUp,
    LucideTrendingDown,
    LucideScale,
    LucideAlertTriangle
  ],
  templateUrl: './opening-balances.component.html'
})
export class OpeningBalancesComponent {
  private accountingService = inject(AccountingDataService);

  rows = signal<OpeningBalanceRow[]>([]);

  successMessage = signal('');
  errorMessage = signal('');

  isSaving = signal(false);

  // Load accounts and existing opening balances.
  constructor() {
    this.loadBalances();
  }

  // Total debit opening balances.
  totalDebit = computed(() =>
    this.rows().reduce(
      (total, row) => total + Number(row.debit || 0),
      0
    )
  );

  // Total credit opening balances.
  totalCredit = computed(() =>
    this.rows().reduce(
      (total, row) => total + Number(row.credit || 0),
      0
    )
  );

  // Difference between debit and credit.
  difference = computed(() =>
    this.totalDebit() - this.totalCredit()
  );

  // Check whether opening balances are balanced.
  isBalanced = computed(() =>
    Math.abs(this.difference()) < 0.001
  );

  // Number of accounts.
  totalAccounts = computed(() =>
    this.rows().length
  );

  // Load balances from the shared service.
  loadBalances(): void {
    const accounts = this.accountingService.accounts();

    this.rows.set(
      accounts.map(account => {
        const balance = this.accountingService.getOpeningBalance(
          account.code
        );

        return {
          code: account.code,
          name: account.name,
          debit: balance > 0 ? balance : 0,
          credit: balance < 0 ? Math.abs(balance) : 0
        };
      })
    );

    this.clearMessages();
  }

  // Update debit value.
  updateDebit(index: number, value: number | string): void {
    const amount = this.parseAmount(value);

    this.rows.update(rows =>
      rows.map((row, i) =>
        i === index
          ? {
            ...row,
            debit: amount,
            credit: amount > 0 ? 0 : row.credit
          }
          : row
      )
    );

    this.clearMessages();
  }

  // Update credit value.
  updateCredit(index: number, value: number | string): void {
    const amount = this.parseAmount(value);

    this.rows.update(rows =>
      rows.map((row, i) =>
        i === index
          ? {
            ...row,
            credit: amount,
            debit: amount > 0 ? 0 : row.debit
          }
          : row
      )
    );

    this.clearMessages();
  }

  private parseAmount(value: number | string): number {
    const amount = Number(value);

    if (!Number.isFinite(amount) || amount < 0) {
      return 0;
    }

    return Math.round((amount + Number.EPSILON) * 100) / 100;
  }

  // Save opening balances.
  saveBalances(): void {
    this.clearMessages();

    if (this.isSaving()) {
      return;
    }

    if (!this.isBalanced()) {
      this.errorMessage.set(
        'Opening balances are not balanced. Total debit must equal total credit.'
      );
      return;
    }

    const balances = this.rows().map(row => ({
      code: row.code,
      openingBalance: Number(row.debit) - Number(row.credit)
    }));

    this.isSaving.set(true);

    try {
      this.accountingService.updateOpeningBalances(balances);

      this.successMessage.set(
        'Opening balances saved successfully.'
      );
    } catch (error) {
      this.errorMessage.set(
        error instanceof Error
          ? error.message
          : 'Unable to save opening balances.'
      );
    } finally {
      this.isSaving.set(false);
    }
  }

  // Reset the screen to the last saved balances.
  resetBalances(): void {
    this.loadBalances();
    this.clearMessages();
  }

  private clearMessages(): void {
    this.successMessage.set('');
    this.errorMessage.set('');
  }
}
