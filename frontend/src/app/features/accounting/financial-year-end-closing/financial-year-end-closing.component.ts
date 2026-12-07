
import { CommonModule } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import {
    AccountingDataService,
    FiscalPeriod
} from '../services/accounting-data.service';
import { AuthService } from '../../../core/auth/auth.service';
import { WorkspaceContextService } from '../../../core/services/workspace-context.service';

interface ClosingJournalLine {
    accountCode: string;
    description: string;
    debit: number;
    credit: number;
}

@Component({
    selector: 'app-financial-year-end-closing',
    standalone: true,
    imports: [CommonModule, FormsModule],
    templateUrl: './financial-year-end-closing.component.html'
})
export class FinancialYearEndClosingComponent {
    private readonly accounting = inject(AccountingDataService);
    private readonly authService = inject(AuthService);
    private readonly workspaceContext = inject(WorkspaceContextService);

    readonly selectedFiscalYear = signal('');

    readonly processing = signal(false);
    readonly successMessage = signal('');
    readonly errorMessage = signal('');

    readonly hasWorkspace = computed(() => {
        const tenantId = this.authService.user()?.tenantId;
        const company = this.workspaceContext.selectedCompany();
        const book = this.workspaceContext.selectedAccountingBook();

        return !!tenantId &&
            !!company?.id &&
            !!book?.id &&
            String(book.companyId) === String(company.id);
    });

    readonly fiscalYears = computed(() => {
        return [
            ...new Set(
                this.accounting.workspaceFiscalPeriods()
                    .map(period => period.fiscalYear)
            )
        ].sort((a, b) => b.localeCompare(a));
    });

    readonly activeFiscalYear = computed(() =>
        this.selectedFiscalYear() || this.fiscalYears()[0] || ''
    );

    readonly yearPeriods = computed(() => {
        const year = this.activeFiscalYear();

        if (!year) {
            return [];
        }

        return this.accounting.workspaceFiscalPeriods()
            .filter(period => period.fiscalYear === year)
            .sort((a, b) => a.startDate.localeCompare(b.startDate));
    });

    readonly yearStart = computed(() => {
        const periods = this.yearPeriods();
        return periods.length
            ? periods[0].startDate
            : '';
    });

    readonly yearEnd = computed(() => {
        const periods = this.yearPeriods();

        return periods.length
            ? [...periods].sort((a, b) =>
                b.endDate.localeCompare(a.endDate)
            )[0].endDate
            : '';
    });

    readonly yearDraftEntries = computed(() => {
        const start = this.yearStart();
        const end = this.yearEnd();

        if (!start || !end) {
            return [];
        }

        return this.accounting.workspaceDraftEntries().filter(entry =>
            entry.date >= start && entry.date <= end
        );
    });

    readonly yearPostedEntries = computed(() => {
        const start = this.yearStart();
        const end = this.yearEnd();

        if (!start || !end) {
            return [];
        }

        return this.accounting.workspacePostedEntries().filter(entry =>
            entry.date >= start &&
            entry.date <= end &&
            entry.reference !== this.closingReference()
        );
    });

    readonly closingReference = computed(() =>
        this.activeFiscalYear()
            ? `YE-${this.activeFiscalYear()}`
            : ''
    );

    readonly existingClosingEntry = computed(() =>
        this.accounting.workspacePostedEntries().find(entry =>
            entry.reference === this.closingReference() &&
            entry.description ===
                `Year-end closing for ${this.activeFiscalYear()}`
        ) ?? null
    );

    readonly accountBalances = computed(() => {
        const balances = new Map<string, number>();

        if (!this.hasWorkspace() || !this.yearEnd()) {
            return balances;
        }

        for (const account of this.accounting.accounts()) {
            balances.set(
                account.code,
                this.accounting.getOpeningBalance(account.code)
            );
        }

        for (const entry of this.accounting.workspacePostedEntries()) {
            if (entry.date > this.yearEnd()) {
                continue;
            }

            for (const line of entry.lines) {
                const current = balances.get(line.accountCode) ?? 0;

                balances.set(
                    line.accountCode,
                    current +
                    Number(line.debit || 0) -
                    Number(line.credit || 0)
                );
            }
        }

        // Exclude this year's closing journal from the preview calculation.
        const closingEntry = this.existingClosingEntry();

        if (closingEntry) {
            for (const line of closingEntry.lines) {
                const current = balances.get(line.accountCode) ?? 0;

                balances.set(
                    line.accountCode,
                    current -
                    Number(line.debit || 0) +
                    Number(line.credit || 0)
                );
            }
        }

        return balances;
    });

    readonly profitAndLossAccounts = computed(() =>
        this.accounting.accounts().filter(account =>
            ['4001', '5001', '5101'].includes(account.code)
        )
    );

    readonly closingJournalLines = computed(() => {
        const lines: ClosingJournalLine[] = [];

        let totalDebits = 0;
        let totalCredits = 0;

        for (const account of this.profitAndLossAccounts()) {
            const balance =
                this.accountBalances().get(account.code) ?? 0;

            if (Math.abs(balance) < 0.005) {
                continue;
            }

            const debit = balance < 0 ? -balance : 0;
            const credit = balance > 0 ? balance : 0;

            lines.push({
                accountCode: account.code,
                description: `Close ${account.name}`,
                debit: this.roundAmount(debit),
                credit: this.roundAmount(credit)
            });

            totalDebits += debit;
            totalCredits += credit;
        }

        const difference = this.roundAmount(
            totalDebits - totalCredits
        );

        if (Math.abs(difference) >= 0.005) {
            lines.push({
                accountCode: '3001',
                description: 'Transfer net profit or loss to owner equity',
                debit: difference < 0 ? -difference : 0,
                credit: difference > 0 ? difference : 0
            });
        }

        return lines;
    });

    readonly totalDebits = computed(() =>
        this.roundAmount(
            this.closingJournalLines().reduce(
                (total, line) => total + line.debit,
                0
            )
        )
    );

    readonly totalCredits = computed(() =>
        this.roundAmount(
            this.closingJournalLines().reduce(
                (total, line) => total + line.credit,
                0
            )
        )
    );

    readonly netProfitOrLoss = computed(() =>
        this.roundAmount(
            this.closingJournalLines().reduce((total, line) => {
                if (line.accountCode === '3001') {
                    return total;
                }

                return total + line.credit - line.debit;
            }, 0)
        )
    );

    readonly isJournalBalanced = computed(() =>
        Math.abs(this.totalDebits() - this.totalCredits()) < 0.005
    );

    readonly periodsOpen = computed(() =>
        this.yearPeriods().filter(period => period.status === 'Open').length
    );

    readonly periodsClosed = computed(() =>
        this.yearPeriods().filter(period => period.status === 'Closed').length
    );

    readonly periodsLocked = computed(() =>
        this.yearPeriods().filter(period => period.status === 'Locked').length
    );

    readonly allPeriodsLocked = computed(() =>
        this.yearPeriods().length > 0 &&
        this.periodsLocked() === this.yearPeriods().length
    );

    readonly allPeriodsReady = computed(() =>
        this.yearPeriods().length > 0 &&
        this.yearPeriods().every(period =>
            period.status === 'Open' ||
            period.status === 'Closed' ||
            period.status === 'Locked'
        )
    );

    readonly closingComplete = computed(() =>
        this.allPeriodsLocked() &&
        this.yearDraftEntries().length === 0
    );

    readonly canCloseYear = computed(() => {
        if (
            !this.hasWorkspace() ||
            !this.activeFiscalYear() ||
            this.yearPeriods().length === 0 ||
            !this.yearEnd() ||
            !this.allPeriodsReady() ||
            this.yearDraftEntries().length > 0 ||
            !this.isJournalBalanced() ||
            this.closingComplete()
        ) {
            return false;
        }

        // If a closing journal already exists, allow the user to finish
        // closing periods without posting the journal again.
        if (this.existingClosingEntry()) {
            return true;
        }

        // A new closing journal must be posted while every period is open.
        return this.yearPeriods().every(period =>
            period.status === 'Open'
        );
    });

    readonly closingHistory = computed(() =>
        this.accounting.workspacePostedEntries()
            .filter(entry =>
                entry.reference.startsWith('YE-')
            )
            .sort((a, b) => b.date.localeCompare(a.date))
    );

    updateFiscalYear(year: string): void {
        this.selectedFiscalYear.set(year);
        this.successMessage.set('');
        this.errorMessage.set('');
    }

    accountName(code: string): string {
        return this.accounting.getAccount(code)?.name ??
            'Unknown account';
    }

    formatAmount(value: number): string {
        return new Intl.NumberFormat('en', {
            minimumFractionDigits: 2,
            maximumFractionDigits: 2
        }).format(value);
    }

    periodStatusClass(status: FiscalPeriod['status']): string {
        switch (status) {
            case 'Open':
                return 'bg-green-100 text-green-700';
            case 'Closed':
                return 'bg-amber-100 text-amber-700';
            case 'Locked':
                return 'bg-red-100 text-red-700';
            default:
                return 'bg-gray-100 text-gray-700';
        }
    }

    closeFinancialYear(): void {
        if (this.processing()) {
            return;
        }

        if (!this.hasWorkspace()) {
            this.errorMessage.set(
                'Please select a valid company and accounting book.'
            );
            return;
        }

        if (!this.canCloseYear()) {
            this.errorMessage.set(
                'The selected financial year is not ready for closing. Review the checklist.'
            );
            return;
        }

        const year = this.activeFiscalYear();

        const confirmed = confirm(
            `You are about to close and lock financial year ${year}. ` +
            'This action will post the year-end closing journal if required. Continue?'
        );

        if (!confirmed) {
            return;
        }

        this.processing.set(true);
        this.errorMessage.set('');
        this.successMessage.set('');

        try {
            const existingEntry = this.existingClosingEntry();

            if (!existingEntry && this.closingJournalLines().length > 0) {
                if (!this.yearPeriods().every(period =>
                    period.status === 'Open'
                )) {
                    throw new Error(
                        'All fiscal periods must be open before posting a new closing journal.'
                    );
                }

                this.accounting.saveEntry({
                    date: this.yearEnd(),
                    reference: this.closingReference(),
                    description:
                        `Year-end closing for ${year}`,
                    status: 'Posted',
                    lines: this.closingJournalLines().map(line => ({
                        ...line
                    }))
                });
            }

            // Close and then lock every period. If interrupted, a retry
            // detects the existing closing journal and does not duplicate it.
            for (const period of this.yearPeriods()) {
                this.lockPeriod(period);
            }

            this.successMessage.set(
                `Financial year ${year} has been closed and its fiscal periods locked.`
            );

        } catch (error) {
            console.error('Year-end closing failed:', error);

            this.errorMessage.set(
                error instanceof Error
                    ? error.message
                    : 'Year-end closing could not be completed.'
            );

        } finally {
            this.processing.set(false);
        }
    }

    private lockPeriod(period: FiscalPeriod): void {
        if (period.status === 'Locked') {
            return;
        }

        if (period.status === 'Open') {
            const closed = this.accounting.updateFiscalPeriodStatus(
                period.id,
                'Closed'
            );

            if (!closed) {
                throw new Error(
                    `Could not close fiscal period "${period.name}".`
                );
            }
        }

        const locked = this.accounting.updateFiscalPeriodStatus(
            period.id,
            'Locked'
        );

        if (!locked) {
            throw new Error(
                `Could not lock fiscal period "${period.name}".`
            );
        }
    }

    private roundAmount(value: number): number {
        return Math.round((value + Number.EPSILON) * 100) / 100;
    }
}
