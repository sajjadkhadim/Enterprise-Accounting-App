
import { CommonModule } from '@angular/common';
import { Component, computed, effect, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AccountingDataService } from '../services/accounting-data.service';
import { AuthService } from '../../../core/auth/auth.service';
import { WorkspaceContextService } from '../../../core/services/workspace-context.service';

type NoteSection =
    | 'Assets'
    | 'Liabilities'
    | 'Equity'
    | 'Income and Expenses'
    | 'Accounting Policies'
    | 'Related Parties'
    | 'Other Disclosures';

interface FinancialWorkspaceScope {
    tenantId: string;
    companyId: string;
    accountingBookId: string;
}

interface FinancialStatementNote {
    id: string;
    noteNumber: number;
    title: string;
    section: NoteSection;
    accountCodes: string[];
    narrative: string;
    accountingPolicy: string;
    createdAt: string;
    updatedAt: string;

    // Workspace ownership
    tenantId?: string;
    companyId?: string;
    accountingBookId?: string;
}

@Component({
    selector: 'app-financial-statement-notes',
    standalone: true,
    imports: [CommonModule, FormsModule],
    templateUrl: './financial-statement-notes.component.html'
})
export class FinancialStatementNotesComponent {
    private readonly accountingService = inject(AccountingDataService);
    private readonly authService = inject(AuthService);
    private readonly workspaceContext = inject(WorkspaceContextService);

    private readonly storageKey = 'accounting_financial_statement_notes';

    readonly sections: NoteSection[] = [
        'Assets',
        'Liabilities',
        'Equity',
        'Income and Expenses',
        'Accounting Policies',
        'Related Parties',
        'Other Disclosures'
    ];

    readonly accountingAccounts = computed(() =>
        this.accountingService.accounts()
    );

    asOfDate = signal(new Date().toISOString().slice(0, 10));

    private readonly allNotes = signal<FinancialStatementNote[]>(
        this.loadNotes()
    );

    readonly notes = computed(() => {
        const scope = this.getWorkspaceScope();

        if (!scope) {
            return [];
        }

        return this.allNotes().filter(note =>
            this.belongsToWorkspace(note, scope)
        );
    });

    hasWorkspace = computed(() => this.getWorkspaceScope() !== null);

    selectedNoteId = signal<string | null>(null);

    draftTitle = signal('');
    draftSection = signal<NoteSection>('Assets');
    draftAccountCodes = signal('');
    draftNarrative = signal('');
    draftAccountingPolicy = signal('');

    searchTerm = signal('');
    sectionFilter = signal('All');

    private readonly accountBalances = computed(() => {
        const balances = new Map<string, number>();

        if (!this.hasWorkspace()) {
            return balances;
        }

        for (const account of this.accountingService.accounts()) {
            balances.set(
                account.code,
                this.accountingService.getOpeningBalance(account.code)
            );
        }

        for (const entry of this.accountingService.workspacePostedEntries()) {
            if (entry.date > this.asOfDate()) {
                continue;
            }

            for (const line of entry.lines) {
                const current = balances.get(line.accountCode) ?? 0;

                balances.set(
                    line.accountCode,
                    current + Number(line.debit || 0) - Number(line.credit || 0)
                );
            }
        }

        return balances;
    });

    filteredNotes = computed(() => {
        const term = this.searchTerm().trim().toLowerCase();
        const section = this.sectionFilter();

        return this.notes().filter(note => {
            const matchesSection =
                section === 'All' || note.section === section;

            const matchesSearch =
                !term ||
                note.title.toLowerCase().includes(term) ||
                note.narrative.toLowerCase().includes(term) ||
                note.accountCodes.some(code =>
                    code.toLowerCase().includes(term)
                );

            return matchesSection && matchesSearch;
        });
    });

    totalNotes = computed(() => this.notes().length);

    linkedNotes = computed(() =>
        this.notes().filter(note => note.accountCodes.length > 0).length
    );

    unlinkedNotes = computed(() =>
        this.notes().filter(note => note.accountCodes.length === 0).length
    );

    selectedNote = computed(() =>
        this.notes().find(note => note.id === this.selectedNoteId()) ?? null
    );

    constructor() {
        // Create defaults when a valid workspace is selected and has no notes.
        effect(() => {
            const scope = this.getWorkspaceScope();

            if (!scope || this.notes().length > 0) {
                return;
            }

            const defaults = this.createDefaultNotes(scope);

            this.allNotes.update(current => [
                ...current,
                ...defaults
            ]);

            this.persistNotes();
        });
    }

    private getWorkspaceScope(): FinancialWorkspaceScope | null {
        const tenantId = this.authService.user()?.tenantId;
        const company = this.workspaceContext.selectedCompany();
        const book = this.workspaceContext.selectedAccountingBook();

        if (!tenantId || !company?.id || !book?.id) {
            return null;
        }

        if (String(book.companyId) !== String(company.id)) {
            return null;
        }

        return {
            tenantId: String(tenantId),
            companyId: String(company.id),
            accountingBookId: String(book.id)
        };
    }

    private belongsToWorkspace(
        record: FinancialStatementNote,
        scope: FinancialWorkspaceScope
    ): boolean {
        return (
            String(record.tenantId ?? '') === scope.tenantId &&
            String(record.companyId ?? '') === scope.companyId &&
            String(record.accountingBookId ?? '') === scope.accountingBookId
        );
    }

    private requireWorkspace(): FinancialWorkspaceScope | null {
        const scope = this.getWorkspaceScope();

        if (!scope) {
            alert('Please select a valid company and accounting book first.');
            return null;
        }

        return scope;
    }

    private loadNotes(): FinancialStatementNote[] {
        try {
            const stored = localStorage.getItem(this.storageKey);

            if (!stored) {
                return [];
            }

            const parsed = JSON.parse(stored);

            return Array.isArray(parsed) ? parsed : [];
        } catch {
            return [];
        }
    }

    addAccountCode(code: string): void {
        const currentCodes = this.draftAccountCodes()
            .split(',')
            .map(item => item.trim())
            .filter(Boolean);

        if (currentCodes.includes(code)) {
            return;
        }

        this.draftAccountCodes.set(
            [...currentCodes, code].join(', ')
        );
    }

    private persistNotes(): void {
        try {
            // Persist all workspaces together; never overwrite another workspace.
            localStorage.setItem(
                this.storageKey,
                JSON.stringify(this.allNotes())
            );
        } catch (error) {
            console.error('Unable to save financial statement notes:', error);
            alert('Unable to save notes. Please check browser storage.');
        }
    }

    private createDefaultNotes(
        scope: FinancialWorkspaceScope
    ): FinancialStatementNote[] {
        const now = new Date().toISOString();

        const defaults: Omit<
            FinancialStatementNote,
            | 'id'
            | 'createdAt'
            | 'updatedAt'
            | 'tenantId'
            | 'companyId'
            | 'accountingBookId'
        >[] = [
            {
                noteNumber: 1,
                title: 'Cash and Bank Balances',
                section: 'Assets',
                accountCodes: ['1001', '1010', '1020', '1030'],
                narrative:
                    'This note presents cash on hand, bank balances, card clearing and undeposited funds at the reporting date.',
                accountingPolicy:
                    'Cash and cash equivalents should include cash on hand and demand deposits. Reconcile bank balances to external bank statements.'
            },
            {
                noteNumber: 2,
                title: 'Trade Receivables',
                section: 'Assets',
                accountCodes: ['1101'],
                narrative:
                    'This note presents amounts due from customers at the reporting date. Consider documenting overdue balances, expected credit losses and subsequent collections.',
                accountingPolicy:
                    'Trade receivables are recognised when the entity has an unconditional right to receive consideration. Assess balances for impairment.'
            },
            {
                noteNumber: 3,
                title: 'Property, Plant and Equipment',
                section: 'Assets',
                accountCodes: ['1501', '1591'],
                narrative:
                    'This note presents the recorded cost of property, plant and equipment and accumulated depreciation.',
                accountingPolicy:
                    'Property, plant and equipment are recorded at cost less accumulated depreciation and impairment, where applicable. Depreciation methods and useful lives should be reviewed periodically.'
            },
            {
                noteNumber: 4,
                title: 'Trade and Other Payables',
                section: 'Liabilities',
                accountCodes: ['2001'],
                narrative:
                    'This note presents outstanding amounts payable to suppliers and other creditors at the reporting date.',
                accountingPolicy:
                    'Trade payables are recognised when the entity has a present obligation to pay for goods or services received.'
            },
            {
                noteNumber: 5,
                title: 'Tax and VAT Payable',
                section: 'Liabilities',
                accountCodes: ['2101'],
                narrative:
                    'This note presents the tax and VAT payable balance recorded at the reporting date. Reconcile this balance to relevant tax filings.',
                accountingPolicy:
                    'Tax balances are recognised in accordance with applicable tax legislation and the entity’s accounting framework.'
            },
            {
                noteNumber: 6,
                title: 'Owner Equity',
                section: 'Equity',
                accountCodes: ['3001'],
                narrative:
                    'This note presents the owner equity balance. Add details of capital contributions, drawings and other movements where applicable.',
                accountingPolicy:
                    'Equity represents the residual interest in the assets of the entity after deducting liabilities.'
            },
            {
                noteNumber: 7,
                title: 'Revenue',
                section: 'Income and Expenses',
                accountCodes: ['4001'],
                narrative:
                    'This note presents revenue recognised during the reporting period. Add a breakdown by revenue stream where relevant.',
                accountingPolicy:
                    'Revenue is recognised when the relevant performance obligations have been satisfied and the amount can be measured reliably.'
            },
            {
                noteNumber: 8,
                title: 'Operating and Depreciation Expenses',
                section: 'Income and Expenses',
                accountCodes: ['5001', '5101'],
                narrative:
                    'This note presents office expenses and depreciation expense recorded during the reporting period.',
                accountingPolicy:
                    'Expenses are recognised in the period in which the related goods or services are consumed, subject to the applicable accounting framework.'
            },
            {
                noteNumber: 9,
                title: 'Basis of Preparation',
                section: 'Accounting Policies',
                accountCodes: [],
                narrative:
                    'Describe the reporting entity, reporting period, functional currency and accounting framework used to prepare the financial statements.',
                accountingPolicy:
                    'The financial statements should be prepared using the accounting framework applicable to the entity. State whether they are prepared on an accrual basis and going-concern assumption.'
            },
            {
                noteNumber: 10,
                title: 'Related Party Transactions',
                section: 'Related Parties',
                accountCodes: [],
                narrative:
                    'Disclose material transactions and outstanding balances with owners, directors, management and other related parties, where applicable.',
                accountingPolicy:
                    'Related party relationships and transactions should be identified and disclosed in accordance with the applicable accounting framework.'
            }
        ];

        return defaults.map(note => ({
            ...note,
            id: this.createId(),
            createdAt: now,
            updatedAt: now,
            ...scope
        }));
    }

    private createId(): string {
        return `${Date.now()}-${Math.random().toString(36).slice(2, 9)}`;
    }

    updateAsOfDate(value: string): void {
        this.asOfDate.set(value);
    }

    updateSearch(value: string): void {
        this.searchTerm.set(value);
    }

    updateSectionFilter(value: string): void {
        this.sectionFilter.set(value);
    }

    accountName(code: string): string {
        return this.accountingService.getAccount(code)?.name ?? 'Unknown account';
    }

    accountBalance(code: string): number {
        return this.accountBalances().get(code) ?? 0;
    }

    /**
     * Returns a positive figure for the account's normal balance.
     * Contra-asset accumulated depreciation is credit-normal.
     */
    normalBalance(code: string): number {
        const debitNormalCodes = [
            '1001', '1010', '1020', '1030',
            '1101', '1501', '5001', '5101'
        ];

        const creditNormalCodes = [
            '1591', '2001', '2101', '3001', '4001'
        ];

        const balance = this.accountBalance(code);

        if (debitNormalCodes.includes(code)) {
            return this.roundAmount(balance);
        }

        if (creditNormalCodes.includes(code)) {
            return this.roundAmount(-balance);
        }

        return this.roundAmount(balance);
    }

    noteBalance(note: FinancialStatementNote): number {
        return this.roundAmount(
            note.accountCodes.reduce(
                (total, code) => total + this.normalBalance(code),
                0
            )
        );
    }

    formatAmount(value: number): string {
        return new Intl.NumberFormat('en', {
            minimumFractionDigits: 2,
            maximumFractionDigits: 2
        }).format(value);
    }

    startNewNote(): void {
        this.selectedNoteId.set(null);
        this.draftTitle.set('');
        this.draftSection.set('Other Disclosures');
        this.draftAccountCodes.set('');
        this.draftNarrative.set('');
        this.draftAccountingPolicy.set('');
    }

    editNote(note: FinancialStatementNote): void {
        if (!this.belongsToWorkspace(note, this.requireWorkspace()!)) {
            return;
        }

        this.selectedNoteId.set(note.id);
        this.draftTitle.set(note.title);
        this.draftSection.set(note.section);
        this.draftAccountCodes.set(note.accountCodes.join(', '));
        this.draftNarrative.set(note.narrative);
        this.draftAccountingPolicy.set(note.accountingPolicy);
    }

    saveNote(): void {
        const scope = this.requireWorkspace();

        if (!scope) {
            return;
        }

        const title = this.draftTitle().trim();

        if (!title) {
            alert('Please enter a note title.');
            return;
        }

        const accountCodes = [
            ...new Set(
                this.draftAccountCodes()
                    .split(',')
                    .map(code => code.trim())
                    .filter(Boolean)
            )
        ];

        const now = new Date().toISOString();
        const selectedId = this.selectedNoteId();

        if (selectedId) {
            const existing = this.notes().find(note => note.id === selectedId);

            if (!existing) {
                alert('The selected note is not available in this workspace.');
                this.startNewNote();
                return;
            }

            this.allNotes.update(current =>
                current.map(note =>
                    note.id === selectedId &&
                    this.belongsToWorkspace(note, scope)
                        ? {
                            ...note,
                            title,
                            section: this.draftSection(),
                            accountCodes,
                            narrative: this.draftNarrative().trim(),
                            accountingPolicy: this.draftAccountingPolicy().trim(),
                            updatedAt: now
                        }
                        : note
                )
            );
        } else {
            const nextNumber =
                Math.max(0, ...this.notes().map(note => note.noteNumber)) + 1;

            const newNote: FinancialStatementNote = {
                id: this.createId(),
                noteNumber: nextNumber,
                title,
                section: this.draftSection(),
                accountCodes,
                narrative: this.draftNarrative().trim(),
                accountingPolicy: this.draftAccountingPolicy().trim(),
                createdAt: now,
                updatedAt: now,
                ...scope
            };

            this.allNotes.update(current => [...current, newNote]);
        }

        this.persistNotes();
        this.startNewNote();
    }

    deleteNote(note: FinancialStatementNote): void {
        const scope = this.requireWorkspace();

        if (!scope || !this.belongsToWorkspace(note, scope)) {
            return;
        }

        if (!confirm(`Delete note "${note.title}"?`)) {
            return;
        }

        this.allNotes.update(current =>
            current.filter(item =>
                item.id !== note.id ||
                !this.belongsToWorkspace(item, scope)
            )
        );

        if (this.selectedNoteId() === note.id) {
            this.startNewNote();
        }

        this.persistNotes();
    }

    resetDefaultNotes(): void {
        const scope = this.requireWorkspace();

        if (!scope) {
            return;
        }

        if (!confirm('Replace all notes with the original default notes?')) {
            return;
        }

        const defaults = this.createDefaultNotes(scope);

        this.allNotes.update(current => [
            ...current.filter(note => !this.belongsToWorkspace(note, scope)),
            ...defaults
        ]);

        this.persistNotes();
        this.startNewNote();
    }

    exportCsv(): void {
        if (!this.requireWorkspace()) {
            return;
        }

        const rows: string[][] = [
            ['Financial Statement Notes'],
            [`Reporting date: ${this.asOfDate()}`],
            [],
            [
                'Note Number',
                'Title',
                'Section',
                'Account Codes',
                'Linked Balance',
                'Narrative',
                'Accounting Policy'
            ]
        ];

        for (const note of this.notes()) {
            rows.push([
                String(note.noteNumber),
                note.title,
                note.section,
                note.accountCodes.join('; '),
                this.noteBalance(note).toFixed(2),
                note.narrative,
                note.accountingPolicy
            ]);
        }

        const csv = rows
            .map(row => row.map(value => this.escapeCsv(value)).join(','))
            .join('\n');

        const blob = new Blob([csv], {
            type: 'text/csv;charset=utf-8;'
        });

        const url = URL.createObjectURL(blob);
        const link = document.createElement('a');

        link.href = url;
        link.download = `financial-statement-notes-${this.asOfDate()}.csv`;
        link.click();

        URL.revokeObjectURL(url);
    }

    printNotes(): void {
        if (!this.requireWorkspace()) {
            return;
        }

        window.print();
    }

    private roundAmount(value: number): number {
        return Math.round((value + Number.EPSILON) * 100) / 100;
    }

    private escapeCsv(value: string): string {
        return `"${String(value).replace(/"/g, '""')}"`;
    }
}
