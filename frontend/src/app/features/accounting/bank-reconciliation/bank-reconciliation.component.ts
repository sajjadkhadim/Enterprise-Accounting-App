
import { CommonModule } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import {
    AccountingDataService,
    JournalEntry
} from '../services/accounting-data.service';

export type BankTransactionType = 'Deposit' | 'Withdrawal';

export interface BankStatementTransaction {
    id: string;
    date: string;
    description: string;
    reference: string;
    type: BankTransactionType;
    amount: number;
    journalEntryId: string | null;
    journalLineIndex: number | null;
    createdAt: string;
}

@Component({
    selector: 'app-bank-reconciliation',
    standalone: true,
    imports: [CommonModule, FormsModule],
    templateUrl: './bank-reconciliation.component.html'
})
export class BankReconciliationComponent {
    private readonly accountingData = inject(AccountingDataService);

    private readonly storageKey = 'accounting_bank_statement_transactions';

    readonly bankAccountCode = '1010';

    readonly bankAccountName = 'Bank';

    readonly transactions = signal<BankStatementTransaction[]>(
        this.loadTransactions()
    );

    readonly periodStart = signal(this.getFirstDayOfMonth());

    readonly periodEnd = signal(this.getToday());

    readonly transactionDate = signal(this.getToday());

    readonly transactionDescription = signal('');

    readonly transactionReference = signal('');

    readonly transactionType = signal<BankTransactionType>('Deposit');

    readonly transactionAmount = signal<number | null>(null);

    readonly searchTerm = signal('');

    readonly matchFilter = signal<'All' | 'Matched' | 'Unmatched'>('All');

    readonly errorMessage = signal('');

    readonly successMessage = signal('');

    readonly showForm = signal(false);

    readonly selectedStatementId = signal<string | null>(null);

    readonly statementClosingBalanceInput = signal<number | null>(null);


    readonly accounts = this.accountingData.accounts;

    readonly postedEntries = this.accountingData.postedEntries;



    readonly bankLedgerLines = computed(() => {
        const start = this.periodStart();
        const end = this.periodEnd();

        return this.postedEntries()
            .filter(entry => entry.date >= start && entry.date <= end)
            .flatMap(entry =>
                entry.lines
                    .map((line, index) => ({
                        id: `${entry.id}-${index}`,
                        entryId: entry.id,
                        lineIndex: index,
                        date: entry.date,
                        reference: entry.reference,
                        description: line.description || entry.description,
                        debit: Number(line.debit) || 0,
                        credit: Number(line.credit) || 0,
                        amount: this.roundMoney(
                            (Number(line.debit) || 0) -
                            (Number(line.credit) || 0)
                        )
                    }))
                    .filter(line =>
                        entry.status === 'Posted' &&
                        entry.lines[line.lineIndex].accountCode === this.bankAccountCode &&
                        line.amount !== 0
                    )
            )
            .sort((a, b) =>
                a.date.localeCompare(b.date) ||
                a.entryId.localeCompare(b.entryId)
            );
    });

    readonly periodTransactions = computed(() =>
        this.transactions()
            .filter(transaction =>
                transaction.date >= this.periodStart() &&
                transaction.date <= this.periodEnd()
            )
            .sort((a, b) =>
                a.date.localeCompare(b.date) ||
                a.createdAt.localeCompare(b.createdAt)
            )
    );

    readonly filteredTransactions = computed(() => {
        const search = this.searchTerm().trim().toLowerCase();
        const filter = this.matchFilter();

        return this.periodTransactions().filter(transaction => {
            const matched = transaction.journalEntryId !== null;

            const matchesFilter =
                filter === 'All' ||
                (filter === 'Matched' && matched) ||
                (filter === 'Unmatched' && !matched);

            const matchesSearch =
                !search ||
                transaction.description.toLowerCase().includes(search) ||
                transaction.reference.toLowerCase().includes(search);

            return matchesFilter && matchesSearch;
        });
    });

    readonly matchedTransactions = computed(() =>
        this.periodTransactions().filter(
            transaction => transaction.journalEntryId !== null
        )
    );

    readonly unmatchedTransactions = computed(() =>
        this.periodTransactions().filter(
            transaction => transaction.journalEntryId === null
        )
    );

    readonly matchedLedgerLines = computed(() => {
        const matchedIds = new Set(
            this.matchedTransactions()
                .map(transaction =>
                    `${transaction.journalEntryId}-${transaction.journalLineIndex}`
                )
        );

        return this.bankLedgerLines().filter(line =>
            matchedIds.has(line.id)
        );
    });

    readonly unmatchedLedgerLines = computed(() => {
        const matchedIds = new Set(
            this.matchedTransactions()
                .map(transaction =>
                    `${transaction.journalEntryId}-${transaction.journalLineIndex}`
                )
        );

        return this.bankLedgerLines().filter(line =>
            !matchedIds.has(line.id)
        );
    });

    readonly statementDeposits = computed(() =>
        this.periodTransactions()
            .filter(transaction => transaction.type === 'Deposit')
            .reduce((total, transaction) => total + transaction.amount, 0)
    );

    readonly statementWithdrawals = computed(() =>
        this.periodTransactions()
            .filter(transaction => transaction.type === 'Withdrawal')
            .reduce((total, transaction) => total + transaction.amount, 0)
    );

    readonly statementNetMovement = computed(() =>
        this.roundMoney(
            this.statementDeposits() - this.statementWithdrawals()
        )
    );

    readonly bookDeposits = computed(() =>
        this.bankLedgerLines()
            .filter(line => line.amount > 0)
            .reduce((total, line) => total + line.amount, 0)
    );

    readonly bookWithdrawals = computed(() =>
        this.bankLedgerLines()
            .filter(line => line.amount < 0)
            .reduce((total, line) => total + Math.abs(line.amount), 0)
    );

    readonly bookNetMovement = computed(() =>
        this.roundMoney(
            this.bookDeposits() - this.bookWithdrawals()
        )
    );

    readonly openingBalance = computed(() =>
        this.accountingData.getOpeningBalance(this.bankAccountCode)
    );

    readonly bookClosingBalance = computed(() => {
        const movements = this.postedEntries()
            .filter(entry => entry.date <= this.periodEnd())
            .flatMap(entry =>
                entry.lines
                    .filter(line => line.accountCode === this.bankAccountCode)
                    .map(line =>
                        (Number(line.debit) || 0) -
                        (Number(line.credit) || 0)
                    )
            );

        return this.roundMoney(
            this.accountingData.getOpeningBalance(this.bankAccountCode) +
            movements.reduce((total, amount) => total + amount, 0)
        );
    });

    readonly statementClosingBalance = computed(() =>
        Number(this.statementClosingBalanceInput()) || 0
    );

    readonly difference = computed(() =>
        this.roundMoney(
            this.statementClosingBalance() - this.bookClosingBalance()
        )
    );

    readonly matchedCount = computed(() =>
        this.matchedTransactions().length
    );

    readonly unmatchedCount = computed(() =>
        this.unmatchedTransactions().length
    );

    readonly ledgerUnmatchedCount = computed(() =>
        this.unmatchedLedgerLines().length
    );

    readonly isBalanced = computed(() =>
        this.unmatchedCount() === 0 &&
        this.ledgerUnmatchedCount() === 0 &&
        this.difference() === 0
    );



    constructor() {
        this.loadTransactions();
    }

    private loadTransactions(): BankStatementTransaction[] {
        try {
            const stored = localStorage.getItem(this.storageKey);

            if (!stored) {
                return [];
            }

            const parsed: unknown = JSON.parse(stored);

            if (!Array.isArray(parsed)) {
                return [];
            }

            return parsed as BankStatementTransaction[];
        } catch (error) {
            console.error('Unable to load bank statement transactions:', error);
            return [];
        }
    }

    private persistTransactions(): void {
        try {
            localStorage.setItem(
                this.storageKey,
                JSON.stringify(this.transactions())
            );
        } catch (error) {
            console.error('Unable to save bank statement transactions:', error);
            throw new Error('Could not save bank reconciliation data.');
        }
    }

    updateStatementClosingBalance(value: number | null): void {
        this.statementClosingBalanceInput.set(value);
    }

    private getToday(): string {
        const date = new Date();
        const year = date.getFullYear();
        const month = String(date.getMonth() + 1).padStart(2, '0');
        const day = String(date.getDate()).padStart(2, '0');

        return `${year}-${month}-${day}`;
    }

    private getFirstDayOfMonth(): string {
        const date = new Date();
        const year = date.getFullYear();
        const month = String(date.getMonth() + 1).padStart(2, '0');

        return `${year}-${month}-01`;
    }

    updatePeriodStart(value: string): void {
        this.periodStart.set(value);
        this.clearMessages();
    }

    updatePeriodEnd(value: string): void {
        this.periodEnd.set(value);
        this.clearMessages();
    }

    updateSearch(value: string): void {
        this.searchTerm.set(value);
    }

    updateMatchFilter(value: string): void {
        if (
            value === 'All' ||
            value === 'Matched' ||
            value === 'Unmatched'
        ) {
            this.matchFilter.set(value);
        }
    }

    updateTransactionDate(value: string): void {
        this.transactionDate.set(value);
    }

    updateTransactionDescription(value: string): void {
        this.transactionDescription.set(value);
    }

    updateTransactionReference(value: string): void {
        this.transactionReference.set(value);
    }

    updateTransactionType(value: string): void {
        if (value === 'Deposit' || value === 'Withdrawal') {
            this.transactionType.set(value);
        }
    }

    updateTransactionAmount(value: number | null): void {
        this.transactionAmount.set(value);
    }

    openForm(): void {
        this.clearMessages();
        this.showForm.set(true);
    }

    closeForm(): void {
        this.showForm.set(false);
        this.resetForm();
    }

    saveStatementTransaction(): void {
        this.clearMessages();

        const date = this.transactionDate();
        const description = this.transactionDescription().trim();
        const amount = Number(this.transactionAmount());

        if (!date || !description || !Number.isFinite(amount) || amount <= 0) {
            this.errorMessage.set(
                'Enter a valid date, description and amount greater than zero.'
            );
            return;
        }

        if (
            date < this.periodStart() ||
            date > this.periodEnd()
        ) {
            this.errorMessage.set(
                'The transaction date must be within the selected reconciliation period.'
            );
            return;
        }

        const transaction: BankStatementTransaction = {
            id: this.createId(),
            date,
            description,
            reference: this.transactionReference().trim(),
            type: this.transactionType(),
            amount: this.roundMoney(amount),
            journalEntryId: null,
            journalLineIndex: null,
            createdAt: new Date().toISOString()
        };

        const previous = this.transactions();

        this.transactions.set([...previous, transaction]);

        try {
            this.persistTransactions();
            this.successMessage.set('Bank statement transaction added.');
            this.resetForm();
            this.showForm.set(false);
        } catch (error) {
            this.transactions.set(previous);
            this.errorMessage.set(
                error instanceof Error ? error.message : 'Unable to save transaction.'
            );
        }
    }

    matchTransaction(
        statementTransaction: BankStatementTransaction,
        ledgerLineId: string
    ): void {
        this.clearMessages();

        const ledgerLine = this.bankLedgerLines().find(
            line => line.id === ledgerLineId
        );

        if (!ledgerLine) {
            this.errorMessage.set('The selected ledger transaction could not be found.');
            return;
        }

        if (statementTransaction.journalEntryId !== null) {
            this.errorMessage.set('This statement transaction is already matched.');
            return;
        }

        const alreadyMatched = this.transactions().some(transaction =>
            transaction.journalEntryId === ledgerLine.entryId &&
            transaction.journalLineIndex === ledgerLine.lineIndex
        );

        if (alreadyMatched) {
            this.errorMessage.set('This ledger transaction is already matched.');
            return;
        }

        const statementSignedAmount =
            statementTransaction.type === 'Deposit'
                ? statementTransaction.amount
                : -statementTransaction.amount;

        if (this.roundMoney(statementSignedAmount) !== ledgerLine.amount) {
            this.errorMessage.set(
                'The statement amount and ledger amount must match exactly before matching.'
            );
            return;
        }

        const previous = this.transactions();

        this.transactions.update(items =>
            items.map(item =>
                item.id === statementTransaction.id
                    ? {
                        ...item,
                        journalEntryId: ledgerLine.entryId,
                        journalLineIndex: ledgerLine.lineIndex
                    }
                    : item
            )
        );

        try {
            this.persistTransactions();
            this.selectedStatementId.set(null);
            this.successMessage.set('Transactions matched successfully.');
        } catch (error) {
            this.transactions.set(previous);
            this.errorMessage.set(
                error instanceof Error ? error.message : 'Unable to match transactions.'
            );
        }
    }

    unmatchTransaction(transaction: BankStatementTransaction): void {
        this.clearMessages();

        const previous = this.transactions();

        this.transactions.update(items =>
            items.map(item =>
                item.id === transaction.id
                    ? {
                        ...item,
                        journalEntryId: null,
                        journalLineIndex: null
                    }
                    : item
            )
        );

        try {
            this.persistTransactions();
            this.successMessage.set('Transaction unmatched.');
        } catch (error) {
            this.transactions.set(previous);
            this.errorMessage.set(
                error instanceof Error ? error.message : 'Unable to unmatch transaction.'
            );
        }
    }

    deleteStatementTransaction(transaction: BankStatementTransaction): void {
        this.clearMessages();

        if (transaction.journalEntryId !== null) {
            this.errorMessage.set('Unmatch this transaction before deleting it.');
            return;
        }

        const previous = this.transactions();

        this.transactions.update(items =>
            items.filter(item => item.id !== transaction.id)
        );

        try {
            this.persistTransactions();
            this.successMessage.set('Statement transaction deleted.');
        } catch (error) {
            this.transactions.set(previous);
            this.errorMessage.set(
                error instanceof Error ? error.message : 'Unable to delete transaction.'
            );
        }
    }

    selectStatementTransaction(id: string): void {
        this.selectedStatementId.set(
            this.selectedStatementId() === id ? null : id
        );
    }

    getAvailableLedgerLines(
        transaction: BankStatementTransaction
    ) {
        const signedAmount =
            transaction.type === 'Deposit'
                ? transaction.amount
                : -transaction.amount;

        const matchedIds = new Set(
            this.matchedTransactions()
                .map(item => `${item.journalEntryId}-${item.journalLineIndex}`)
        );

        return this.bankLedgerLines().filter(line =>
            line.amount === this.roundMoney(signedAmount) &&
            !matchedIds.has(line.id)
        );
    }

    getJournalEntry(referenceId: string | null): JournalEntry | undefined {
        if (referenceId === null) {
            return undefined;
        }

        return this.postedEntries().find(entry => entry.id === referenceId);
    }

    getLedgerLineDescription(entryId: string, lineIndex: number): string {
        const entry = this.postedEntries().find(item => item.id === entryId);

        if (!entry) {
            return 'Journal entry not found';
        }

        return entry.lines[lineIndex]?.description || entry.description;
    }

    getLedgerLineAmount(entryId: string, lineIndex: number): number {
        const entry = this.postedEntries().find(item => item.id === entryId);
        const line = entry?.lines[lineIndex];

        if (!line) {
            return 0;
        }

        return this.roundMoney(
            (Number(line.debit) || 0) - (Number(line.credit) || 0)
        );
    }

    getLedgerLineReference(entryId: string | null): string {
        if (entryId === null) {
            return '—';
        }

        return this.postedEntries().find(entry => entry.id === entryId)?.reference ?? '—';
    }

    clearFilters(): void {
        this.searchTerm.set('');
        this.matchFilter.set('All');
    }

    resetForm(): void {
        this.transactionDate.set(this.getToday());
        this.transactionDescription.set('');
        this.transactionReference.set('');
        this.transactionType.set('Deposit');
        this.transactionAmount.set(null);
    }

    exportCsv(): void {
        const headers = [
            'Date',
            'Description',
            'Reference',
            'Type',
            'Amount',
            'Status',
            'Journal Reference'
        ];

        const rows = this.periodTransactions().map(transaction => [
            transaction.date,
            transaction.description,
            transaction.reference,
            transaction.type,
            transaction.amount.toFixed(2),
            transaction.journalEntryId !== null ? 'Matched' : 'Unmatched',
            this.getLedgerLineReference(transaction.journalEntryId)
        ]);

        const csv = [headers, ...rows]
            .map(row =>
                row.map(value =>
                    `"${String(value).replace(/"/g, '""')}"`
                ).join(',')
            )
            .join('\n');

        const blob = new Blob([csv], {
            type: 'text/csv;charset=utf-8;'
        });

        const url = URL.createObjectURL(blob);
        const link = document.createElement('a');

        link.href = url;
        link.download = `bank-reconciliation-${this.periodStart()}-to-${this.periodEnd()}.csv`;
        link.click();

        URL.revokeObjectURL(url);
    }

    roundMoney(value: number): number {
        return Math.round((value + Number.EPSILON) * 100) / 100;
    }

    private createId(): string {
        return `BST-${Date.now()}-${Math.random().toString(36).slice(2, 8)}`;
    }

    private clearMessages(): void {
        this.errorMessage.set('');
        this.successMessage.set('');
    }
}
