
import { Injectable, computed, inject, signal } from '@angular/core';
import { AuthService } from '../../../core/auth/auth.service';
import { WorkspaceContextService } from '../../../core/services/workspace-context.service';

// =====================================================
// TYPES
// =====================================================

export type JournalStatus = 'Draft' | 'Posted';

export type JournalSourceType =
    | 'SalesInvoice'
    | 'CustomerReceipt'
    | 'PurchaseBill'
    | 'SupplierPayment'
    | 'CustomerCreditNote'
    | 'SupplierDebitNote'
    | 'SupplierRefund'
    | 'CustomerRefund'
    | 'CustomerPayment'
    | 'SupplierCreditNote';

export interface AccountingAccount {
    code: string;
    name: string;
}

export interface AccountOpeningBalance {
    tenantId: string;
    companyId: string;
    accountingBookId: string;
    code: string;
    openingBalance: number;
}

export interface JournalLine {
    accountCode: string;
    description: string;
    debit: number;
    credit: number;
}

export interface JournalEntry {
    id: string;
    tenantId: string;
    companyId: string;
    accountingBookId: string;
    date: string;
    reference: string;
    description: string;
    status: JournalStatus;
    lines: JournalLine[];
    createdAt: string;
    sourceType?: JournalSourceType;
    sourceId?: string;
}

export type FiscalPeriodStatus =
    | 'Future'
    | 'Open'
    | 'Closed'
    | 'Locked';

export interface FiscalPeriod {
    id: string;
    tenantId: string;
    companyId: string;
    accountingBookId: string;
    fiscalYear: string;
    name: string;
    startDate: string;
    endDate: string;
    status: FiscalPeriodStatus;
    createdAt: string;
    closedAt?: string;
}

interface WorkspaceScope {
    tenantId: string;
    companyId: string;
    accountingBookId: string;
}

// =====================================================
// SERVICE
// =====================================================

@Injectable({
    providedIn: 'root'
})
export class AccountingDataService {

    private readonly authService = inject(AuthService);

    private readonly workspaceContext =
        inject(WorkspaceContextService);

    private readonly storageKey =
        'accounting_journal_entries';

    private readonly openingBalancesStorageKey =
        'accounting_opening_balances';

    private readonly fiscalPeriodsStorageKey =
        'accounting_fiscal_periods';

    // =================================================
    // CHART OF ACCOUNTS
    // =================================================

    readonly accounts = signal<AccountingAccount[]>([
        { code: '1001', name: 'Cash' },
        { code: '1010', name: 'Bank' },
        { code: '1020', name: 'Card Clearing' },
        { code: '1030', name: 'Undeposited Funds' },
        { code: '1101', name: 'Accounts Receivable' },
        { code: '2001', name: 'Accounts Payable' },
        { code: '2101', name: 'VAT Payable' },
        { code: '3001', name: 'Owner Equity' },
        { code: '4001', name: 'Sales Revenue' },
        { code: '5001', name: 'Office Expenses' },
        { code: '1501', name: 'Property, Plant and Equipment' },
        { code: '1591', name: 'Accumulated Depreciation' },
        { code: '5101', name: 'Depreciation Expense' }
    ]);

    // =================================================
    // OPENING BALANCES
    // =================================================

    readonly accountOpeningBalances =
        signal<AccountOpeningBalance[]>(
            this.loadOpeningBalances()
        );

    readonly workspaceOpeningBalances = computed(() => {

        const user = this.authService.user();

        const company =
            this.workspaceContext.selectedCompany();

        const book =
            this.workspaceContext.selectedAccountingBook();

        if (
            !user?.tenantId ||
            !company ||
            !book ||
            book.companyId !== company.id
        ) {
            return [];
        }

        const scope: WorkspaceScope = {
            tenantId: String(user.tenantId),
            companyId: String(company.id),
            accountingBookId: String(book.id)
        };

        const storedBalances =
            this.accountOpeningBalances().filter(balance =>
                this.belongsToWorkspace(balance, scope)
            );

        const defaultBalances: Record<string, number> = {
            '1001': 10000,
            '3001': -10000
        };

        return this.accounts().map(account => {

            const storedBalance = storedBalances.find(
                item => item.code === account.code
            );

            return {
                ...scope,
                code: account.code,
                openingBalance:
                    storedBalance?.openingBalance ??
                    defaultBalances[account.code] ??
                    0
            };
        });
    });

    // =================================================
    // JOURNAL ENTRIES
    // =================================================

    readonly journalEntries = signal<JournalEntry[]>(
        this.loadEntries()
    );

    readonly postedEntries = computed(() =>
        this.journalEntries().filter(
            entry => entry.status === 'Posted'
        )
    );

    readonly draftEntries = computed(() =>
        this.journalEntries().filter(
            entry => entry.status === 'Draft'
        )
    );

    // =================================================
    // FISCAL PERIODS
    // =================================================

    readonly fiscalPeriods = signal<FiscalPeriod[]>(
        this.loadFiscalPeriods()
    );

    // =================================================
    // WORKSPACE CONTEXT
    // =================================================

    private getWorkspaceScope(): WorkspaceScope {

        const user = this.authService.user();

        const company =
            this.workspaceContext.selectedCompany();

        const book =
            this.workspaceContext.selectedAccountingBook();

        if (!user?.tenantId) {
            throw new Error(
                'No authenticated tenant was found.'
            );
        }

        if (!company) {
            throw new Error(
                'Please select a company first.'
            );
        }

        if (!book) {
            throw new Error(
                'Please select an accounting book first.'
            );
        }

        if (book.companyId !== company.id) {
            throw new Error(
                'The accounting book does not belong to the selected company.'
            );
        }

        return {
            tenantId: String(user.tenantId),
            companyId: String(company.id),
            accountingBookId: String(book.id)
        };
    }

    private belongsToWorkspace(
        item: {
            tenantId: string;
            companyId: string;
            accountingBookId: string;
        },
        scope: WorkspaceScope
    ): boolean {

        return (
            item.tenantId === scope.tenantId &&
            item.companyId === scope.companyId &&
            item.accountingBookId === scope.accountingBookId
        );
    }

    // =================================================
    // WORKSPACE JOURNAL ENTRIES
    // =================================================

    readonly workspaceJournalEntries = computed(() => {

        const user = this.authService.user();

        const company =
            this.workspaceContext.selectedCompany();

        const book =
            this.workspaceContext.selectedAccountingBook();

        if (!user?.tenantId || !company || !book) {
            return [];
        }

        const scope: WorkspaceScope = {
            tenantId: String(user.tenantId),
            companyId: String(company.id),
            accountingBookId: String(book.id)
        };

        return this.journalEntries().filter(entry =>
            this.belongsToWorkspace(entry, scope)
        );
    });

    readonly workspacePostedEntries = computed(() =>
        this.workspaceJournalEntries().filter(
            entry => entry.status === 'Posted'
        )
    );

    readonly workspaceDraftEntries = computed(() =>
        this.workspaceJournalEntries().filter(
            entry => entry.status === 'Draft'
        )
    );

    // =================================================
    // WORKSPACE FISCAL PERIODS
    // =================================================

    readonly workspaceFiscalPeriods = computed(() => {

        const user = this.authService.user();

        const company =
            this.workspaceContext.selectedCompany();

        const book =
            this.workspaceContext.selectedAccountingBook();

        if (!user?.tenantId || !company || !book) {
            return [];
        }

        return this.fiscalPeriods().filter(period =>
            period.tenantId === String(user.tenantId) &&
            period.companyId === String(company.id) &&
            period.accountingBookId === String(book.id)
        );
    });

    // =================================================
    // OPENING BALANCE VALIDATION
    // =================================================

    private isScopedOpeningBalance(
        value: unknown
    ): value is AccountOpeningBalance {

        if (!value || typeof value !== 'object') {
            return false;
        }

        const item = value as Record<string, unknown>;

        return (
            typeof item['tenantId'] === 'string' &&
            typeof item['companyId'] === 'string' &&
            typeof item['accountingBookId'] === 'string' &&
            typeof item['code'] === 'string' &&
            typeof item['openingBalance'] === 'number' &&
            Number.isFinite(item['openingBalance'])
        );
    }

    // =================================================
    // OPENING BALANCE LOADING
    // =================================================

    private loadOpeningBalances(): AccountOpeningBalance[] {

        try {
            const stored = localStorage.getItem(
                this.openingBalancesStorageKey
            );

            if (!stored) {
                return [];
            }

            const parsed: unknown = JSON.parse(stored);

            if (!Array.isArray(parsed)) {
                return [];
            }

            return parsed.filter(
                (item): item is AccountOpeningBalance =>
                    this.isScopedOpeningBalance(item)
            );

        } catch (error) {
            console.error(
                'Unable to load opening balances:',
                error
            );

            return [];
        }
    }

    // =================================================
    // JOURNAL ENTRY LOADING
    // =================================================

    private loadEntries(): JournalEntry[] {

        try {
            const stored = localStorage.getItem(
                this.storageKey
            );

            if (!stored) {
                return [];
            }

            const parsed: unknown = JSON.parse(stored);

            if (!Array.isArray(parsed)) {
                return [];
            }

            return parsed as JournalEntry[];

        } catch (error) {
            console.error(
                'Unable to load journal entries:',
                error
            );

            return [];
        }
    }

    // =================================================
    // FISCAL PERIOD LOADING
    // =================================================

    private loadFiscalPeriods(): FiscalPeriod[] {

        try {
            const stored = localStorage.getItem(
                this.fiscalPeriodsStorageKey
            );

            if (!stored) {
                return [];
            }

            const parsed: unknown = JSON.parse(stored);

            if (!Array.isArray(parsed)) {
                return [];
            }

            return parsed as FiscalPeriod[];

        } catch (error) {
            console.error(
                'Unable to load fiscal periods:',
                error
            );

            return [];
        }
    }

    // =================================================
    // PERSISTENCE
    // =================================================

    private persistFiscalPeriods(
        periods: FiscalPeriod[]
    ): void {

        try {
            localStorage.setItem(
                this.fiscalPeriodsStorageKey,
                JSON.stringify(periods)
            );

        } catch (error) {
            console.error(
                'Unable to save fiscal periods:',
                error
            );

            throw new Error(
                'Could not save fiscal periods to local storage.'
            );
        }
    }

    private persistEntries(): void {

        try {
            localStorage.setItem(
                this.storageKey,
                JSON.stringify(this.journalEntries())
            );

        } catch (error) {
            console.error(
                'Unable to save journal entries:',
                error
            );

            throw new Error(
                'Could not save accounting data to local storage.'
            );
        }
    }

    private persistOpeningBalances(
        balances: AccountOpeningBalance[]
    ): void {

        try {
            const stored = localStorage.getItem(
                this.openingBalancesStorageKey
            );

            let legacyRecords: unknown[] = [];

            if (stored) {
                try {
                    const parsed: unknown = JSON.parse(stored);

                    if (Array.isArray(parsed)) {
                        legacyRecords = parsed.filter(
                            item => !this.isScopedOpeningBalance(item)
                        );
                    }
                } catch {
                    legacyRecords = [];
                }
            }

            localStorage.setItem(
                this.openingBalancesStorageKey,
                JSON.stringify([
                    ...legacyRecords,
                    ...balances
                ])
            );

        } catch (error) {
            console.error(
                'Unable to save opening balances:',
                error
            );

            throw new Error(
                'Could not save opening balances to local storage.'
            );
        }
    }

    // =================================================
    // DATE VALIDATION
    // =================================================

    private isValidDate(value: string): boolean {

        return (
            /^\d{4}-\d{2}-\d{2}$/.test(value) &&
            !Number.isNaN(
                Date.parse(`${value}T00:00:00Z`)
            ) &&
            new Date(`${value}T00:00:00Z`)
                .toISOString()
                .slice(0, 10) === value
        );
    }

    // =================================================
    // FISCAL PERIOD CREATION
    // =================================================

    createFiscalPeriods(
        periods: Omit<FiscalPeriod, 'id' | 'createdAt'>[]
    ): FiscalPeriod[] {

        if (periods.length === 0) {
            throw new Error(
                'No fiscal periods were provided.'
            );
        }

        const existing = this.fiscalPeriods();

        const candidates: Omit<
            FiscalPeriod,
            'id' | 'createdAt'
        >[] = periods.map(period => ({
            ...period
        }));

        const scope = this.getWorkspaceScope();

        for (const period of candidates) {

            if (!this.belongsToWorkspace(period, scope)) {
                throw new Error(
                    'A fiscal period does not belong to the active workspace.'
                );
            }

            if (
                !period.fiscalYear.trim() ||
                !period.name.trim() ||
                !this.isValidDate(period.startDate) ||
                !this.isValidDate(period.endDate) ||
                period.startDate > period.endDate
            ) {
                throw new Error(
                    `Invalid fiscal period: ${period.name}`
                );
            }
        }

        const combined = [
            ...existing,
            ...candidates
        ];

        const workspaceGroups = new Map<
            string,
            Array<{
                startDate: string;
                endDate: string;
                name: string;
            }>
        >();

        for (const period of combined) {

            const key = [
                period.tenantId,
                period.companyId,
                period.accountingBookId
            ].join('|');

            const group = workspaceGroups.get(key) ?? [];

            group.push({
                startDate: period.startDate,
                endDate: period.endDate,
                name: period.name
            });

            workspaceGroups.set(key, group);
        }

        for (const group of workspaceGroups.values()) {

            const sorted = [...group].sort(
                (a, b) =>
                    a.startDate.localeCompare(b.startDate)
            );

            for (let i = 1; i < sorted.length; i++) {

                const previous = sorted[i - 1];
                const current = sorted[i];

                if (current.startDate <= previous.endDate) {
                    throw new Error(
                        `Fiscal period overlap detected between "${previous.name}" and "${current.name}".`
                    );
                }
            }
        }

        const now = new Date().toISOString();

        const created: FiscalPeriod[] =
            candidates.map(period => ({
                ...period,
                id: crypto.randomUUID(),
                createdAt: now
            }));

        const updated = [
            ...existing,
            ...created
        ];

        this.fiscalPeriods.set(updated);

        try {
            this.persistFiscalPeriods(updated);

        } catch (error) {
            this.fiscalPeriods.set(existing);
            throw error;
        }

        return created;
    }

    // =================================================
    // FISCAL PERIOD STATUS
    // =================================================

    updateFiscalPeriodStatus(
        id: string,
        status: FiscalPeriodStatus
    ): boolean {

        const scope = this.getWorkspaceScope();

        const existing = this.fiscalPeriods();

        const period = existing.find(item =>
            item.id === id &&
            this.belongsToWorkspace(item, scope)
        );

        if (!period) {
            return false;
        }

        if (period.status === 'Locked') {
            throw new Error(
                'A locked fiscal period cannot be changed.'
            );
        }

        const updated = existing.map(item =>
            item.id === id &&
            this.belongsToWorkspace(item, scope)
                ? {
                    ...item,
                    status,
                    closedAt:
                        status === 'Open'
                            ? undefined
                            : new Date().toISOString()
                }
                : item
        );

        this.fiscalPeriods.set(updated);

        try {
            this.persistFiscalPeriods(updated);

        } catch (error) {
            this.fiscalPeriods.set(existing);
            throw error;
        }

        return true;
    }

    // =================================================
    // FISCAL PERIOD POSTING VALIDATION
    // =================================================

    private assertFiscalPeriodAllowsPosting(
        date: string,
        scope: WorkspaceScope
    ): void {

        const periods = this.fiscalPeriods().filter(period =>
            this.belongsToWorkspace(period, scope)
        );

        if (periods.length === 0) {
            return;
        }

        const period = periods.find(item =>
            date >= item.startDate &&
            date <= item.endDate
        );

        if (!period) {
            throw new Error(
                `No fiscal period is configured for ${date}.`
            );
        }

        if (period.status !== 'Open') {
            throw new Error(
                `Posting is not allowed. Fiscal period "${period.name}" is ${period.status}.`
            );
        }
    }

    // =================================================
    // JOURNAL ENTRY CREATION
    // =================================================

    saveEntry(
        entry: Omit<
            JournalEntry,
            | 'id'
            | 'createdAt'
            | 'tenantId'
            | 'companyId'
            | 'accountingBookId'
        >
    ): JournalEntry {

        const scope = this.getWorkspaceScope();

        if (entry.status === 'Posted') {
            this.assertFiscalPeriodAllowsPosting(
                entry.date,
                scope
            );
        }

        const savedEntry: JournalEntry = {
            ...entry,
            ...scope,
            id: crypto.randomUUID(),
            createdAt: new Date().toISOString(),
            lines: entry.lines.map(line => ({
                ...line
            }))
        };

        this.journalEntries.update(entries => [
            ...entries,
            savedEntry
        ]);

        try {
            this.persistEntries();

        } catch (error) {
            this.journalEntries.update(entries =>
                entries.filter(
                    item => item.id !== savedEntry.id
                )
            );

            throw error;
        }

        return savedEntry;
    }

    // =================================================
    // JOURNAL STATUS UPDATE
    // =================================================

    updateEntryStatus(
        id: string,
        status: JournalStatus
    ): boolean {

        const scope = this.getWorkspaceScope();

        const entry = this.journalEntries().find(item =>
            item.id === id &&
            this.belongsToWorkspace(item, scope)
        );

        if (!entry) {
            return false;
        }

        if (
            entry.status === 'Posted' &&
            status === 'Draft'
        ) {
            throw new Error(
                'Posted journal entries cannot be reverted to Draft.'
            );
        }

        if (
            entry.status === 'Draft' &&
            status === 'Posted'
        ) {
            this.assertFiscalPeriodAllowsPosting(
                entry.date,
                scope
            );
        }

        const previousEntries = this.journalEntries();

        this.journalEntries.update(entries =>
            entries.map(item =>
                item.id === id &&
                this.belongsToWorkspace(item, scope)
                    ? {
                        ...item,
                        status
                    }
                    : item
            )
        );

        try {
            this.persistEntries();

        } catch (error) {
            this.journalEntries.set(previousEntries);
            throw error;
        }

        return true;
    }

    // =================================================
    // ACCOUNT LOOKUP
    // =================================================

    getAccount(
        code: string
    ): AccountingAccount | undefined {

        return this.accounts().find(
            account => account.code === code
        );
    }

    // =================================================
    // OPENING BALANCE LOOKUP
    // =================================================

    getOpeningBalance(code: string): number {

        return this.workspaceOpeningBalances().find(
            account => account.code === code
        )?.openingBalance ?? 0;
    }

    // =================================================
    // UPDATE SINGLE OPENING BALANCE
    // =================================================

    updateOpeningBalance(
        code: string,
        balance: number
    ): void {

        if (!Number.isFinite(balance)) {
            throw new Error(
                'Opening balance must be a valid number.'
            );
        }

        const accountExists = this.accounts().some(
            account => account.code === code
        );

        if (!accountExists) {
            throw new Error(
                `Account ${code} does not exist.`
            );
        }

        const scope = this.getWorkspaceScope();

        const previousBalances =
            this.accountOpeningBalances();

        const workspaceBalances =
            this.workspaceOpeningBalances();

        const updatedWorkspaceBalances =
            workspaceBalances.map(account =>
                account.code === code
                    ? {
                        ...account,
                        openingBalance: balance
                    }
                    : account
            );

        const updatedBalances = [
            ...previousBalances.filter(
                item => !this.belongsToWorkspace(item, scope)
            ),
            ...updatedWorkspaceBalances
        ];

        this.accountOpeningBalances.set(updatedBalances);

        try {
            this.persistOpeningBalances(updatedBalances);

        } catch (error) {
            this.accountOpeningBalances.set(previousBalances);
            throw error;
        }
    }

    // =================================================
    // UPDATE ALL OPENING BALANCES
    // =================================================

    updateOpeningBalances(
        balances: Array<{
            code: string;
            openingBalance: number;
        }>
    ): void {

        const scope = this.getWorkspaceScope();

        const accountCodes = new Set(
            this.accounts().map(account => account.code)
        );

        const seenCodes = new Set<string>();

        for (const balance of balances) {

            if (!accountCodes.has(balance.code)) {
                throw new Error(
                    `Unknown account code: ${balance.code}`
                );
            }

            if (seenCodes.has(balance.code)) {
                throw new Error(
                    `Duplicate account code: ${balance.code}`
                );
            }

            if (!Number.isFinite(balance.openingBalance)) {
                throw new Error(
                    `Invalid opening balance for account ${balance.code}`
                );
            }

            seenCodes.add(balance.code);
        }

        const previousBalances =
            this.accountOpeningBalances();

        const updatedWorkspaceBalances: AccountOpeningBalance[] =
            this.accounts().map(account => ({
                ...scope,
                code: account.code,
                openingBalance:
                    balances.find(
                        item => item.code === account.code
                    )?.openingBalance ?? 0
            }));

        const updatedBalances = [
            ...previousBalances.filter(
                item => !this.belongsToWorkspace(item, scope)
            ),
            ...updatedWorkspaceBalances
        ];

        this.accountOpeningBalances.set(updatedBalances);

        try {
            this.persistOpeningBalances(updatedBalances);

        } catch (error) {
            this.accountOpeningBalances.set(previousBalances);
            throw error;
        }
    }

    // =================================================
    // JOURNAL REFERENCE GENERATION
    // =================================================

    getNextReference(): string {

        const scope = this.getWorkspaceScope();

        const workspaceEntries =
            this.journalEntries().filter(entry =>
                this.belongsToWorkspace(entry, scope)
            );

        const highestNumber = workspaceEntries.reduce(
            (highest, entry) => {

                const match =
                    /^JV-(\d+)$/i.exec(entry.reference);

                return match
                    ? Math.max(
                        highest,
                        Number(match[1]) || 0
                    )
                    : highest;
            },
            0
        );

        return `JV-${String(
            highestNumber + 1
        ).padStart(4, '0')}`;
    }
}
