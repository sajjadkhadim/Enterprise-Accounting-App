
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import {
    Component,
    computed,
    inject,
    signal
} from '@angular/core';

import { AccountingDataService } from '../services/accounting-data.service';
import { WorkspaceContextService } from '../../../core/services/workspace-context.service';

interface TrialBalanceRow {
    code: string;
    name: string;
    openingBalance: number;
    debitMovement: number;
    creditMovement: number;
    closingBalance: number;
    debitBalance: number;
    creditBalance: number;
}

@Component({
    selector: 'app-trial-balance',
    standalone: true,
    imports: [CommonModule, FormsModule],
    templateUrl: './trial-balance.component.html'
})
export class TrialBalanceComponent {

    private readonly accountingService =
        inject(AccountingDataService);

    private readonly workspaceContext =
        inject(WorkspaceContextService);

    // =================================================
    // WORKSPACE VALIDATION
    // =================================================

    readonly hasWorkspace = computed(() => {
        return (
            this.workspaceContext.hasCompany() &&
            this.workspaceContext.hasAccountingBook()
        );
    });

    // =================================================
    // FILTERS
    // =================================================

    searchTerm = signal('');

    asOfDate = signal(
        new Date().toISOString().slice(0, 10)
    );

    // =================================================
    // TRIAL BALANCE CALCULATIONS
    // =================================================

    allTrialBalanceRows = computed<TrialBalanceRow[]>(() => {

        if (!this.hasWorkspace()) {
            return [];
        }

        const accounts =
            this.accountingService.accounts();

        const entries =
            this.accountingService.workspacePostedEntries();

        const openingBalances =
            this.accountingService.workspaceOpeningBalances();

        const selectedDate = this.asOfDate();

        return accounts.map(account => {

            // Get the opening balance for the active workspace.
            const openingBalance =
                openingBalances.find(
                    item => item.code === account.code
                )?.openingBalance ?? 0;

            // Get posted transactions up to the selected date.
            const accountLines = entries
                .filter(entry => entry.date <= selectedDate)
                .flatMap(entry =>
                    entry.lines.filter(
                        line => line.accountCode === account.code
                    )
                );

            // Calculate debit movements.
            const debitMovement = accountLines.reduce(
                (total, line) =>
                    total + Number(line.debit || 0),
                0
            );

            // Calculate credit movements.
            const creditMovement = accountLines.reduce(
                (total, line) =>
                    total + Number(line.credit || 0),
                0
            );

            // Debit-positive, credit-negative accounting convention.
            const closingBalance =
                openingBalance +
                debitMovement -
                creditMovement;

            return {
                code: account.code,
                name: account.name,
                openingBalance,
                debitMovement,
                creditMovement,
                closingBalance,

                debitBalance: Math.max(
                    closingBalance,
                    0
                ),

                creditBalance: Math.max(
                    -closingBalance,
                    0
                )
            };
        });
    });

    // =================================================
    // SEARCH FILTER
    // =================================================

    trialBalanceRows = computed<TrialBalanceRow[]>(() => {

        const search =
            this.searchTerm().toLowerCase().trim();

        return this.allTrialBalanceRows().filter(row =>
            !search ||
            row.code.toLowerCase().includes(search) ||
            row.name.toLowerCase().includes(search)
        );
    });

    // =================================================
    // OPENING BALANCE TOTALS
    // =================================================

    totalOpeningDebit = computed(() =>
        this.allTrialBalanceRows().reduce(
            (total, row) =>
                total + Math.max(row.openingBalance, 0),
            0
        )
    );

    totalOpeningCredit = computed(() =>
        this.allTrialBalanceRows().reduce(
            (total, row) =>
                total + Math.max(-row.openingBalance, 0),
            0
        )
    );

    // =================================================
    // PERIOD MOVEMENT TOTALS
    // =================================================

    totalDebitMovement = computed(() =>
        this.allTrialBalanceRows().reduce(
            (total, row) =>
                total + row.debitMovement,
            0
        )
    );

    totalCreditMovement = computed(() =>
        this.allTrialBalanceRows().reduce(
            (total, row) =>
                total + row.creditMovement,
            0
        )
    );

    // =================================================
    // CLOSING BALANCE TOTALS
    // =================================================

    totalDebitBalance = computed(() =>
        this.allTrialBalanceRows().reduce(
            (total, row) =>
                total + row.debitBalance,
            0
        )
    );

    totalCreditBalance = computed(() =>
        this.allTrialBalanceRows().reduce(
            (total, row) =>
                total + row.creditBalance,
            0
        )
    );

    // =================================================
    // BALANCE VALIDATION
    // =================================================

    difference = computed(() =>
        this.totalDebitBalance() -
        this.totalCreditBalance()
    );

    isBalanced = computed(() =>
        Math.abs(this.difference()) < 0.001
    );

    // =================================================
    // SEARCH HANDLER
    // =================================================

    updateSearch(value: string): void {
        this.searchTerm.set(value);
    }

    // =================================================
    // DATE HANDLER
    // =================================================

    updateAsOfDate(value: string): void {
        this.asOfDate.set(value);
    }

    // =================================================
    // RESET FILTERS
    // =================================================

    clearFilters(): void {
        this.searchTerm.set('');

        this.asOfDate.set(
            new Date().toISOString().slice(0, 10)
        );
    }

    // =================================================
    // CSV EXPORT
    // =================================================

    exportCsv(): void {

        if (!this.hasWorkspace()) {
            return;
        }

        const headers = [
            'Account Code',
            'Account Name',
            'Opening Debit',
            'Opening Credit',
            'Debit Movement',
            'Credit Movement',
            'Closing Debit',
            'Closing Credit'
        ];

        const rows = this.allTrialBalanceRows().map(row => [
            row.code,
            row.name,
            Math.max(row.openingBalance, 0),
            Math.max(-row.openingBalance, 0),
            row.debitMovement,
            row.creditMovement,
            row.debitBalance,
            row.creditBalance
        ]);

        const csv = [headers, ...rows]
            .map(row =>
                row.map(value =>
                    `"${String(value).replace(/"/g, '""')}"`
                ).join(',')
            )
            .join('\n');

        const blob = new Blob(
            ['\uFEFF', csv],
            {
                type: 'text/csv;charset=utf-8;'
            }
        );

        const url = URL.createObjectURL(blob);

        const link = document.createElement('a');

        link.href = url;
        link.download = 'trial-balance.csv';
        link.click();

        URL.revokeObjectURL(url);
    }
}
