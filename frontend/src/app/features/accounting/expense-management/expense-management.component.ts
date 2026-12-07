
import { CommonModule } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AccountingDataService } from '../services/accounting-data.service';
import { AuthService } from '../../../core/auth/auth.service';
import { WorkspaceContextService } from '../../../core/services/workspace-context.service';

export type ExpenseStatus = 'Draft' | 'Posted' | 'Void';

export type ExpensePaymentMethod =
    | 'Cash'
    | 'Bank Transfer'
    | 'Card';

export interface BusinessExpense {
    id: string;
    tenantId?: string;
    companyId?: string;
    accountingBookId?: string;
    expenseNumber: string;
    expenseDate: string;
    category: string;
    description: string;
    paymentMethod: ExpensePaymentMethod;
    reference: string;
    amount: number;
    notes: string;
    status: ExpenseStatus;
    createdAt: string;
    journalEntryId?: string;
}

interface ExpenseWorkspaceScope {
    tenantId: string;
    companyId: string;
    accountingBookId: string;
}

@Component({
    selector: 'app-expense-management',
    standalone: true,
    imports: [CommonModule, FormsModule],
    templateUrl: './expense-management.component.html'
})
export class ExpenseManagementComponent {
    private readonly accountingData = inject(AccountingDataService);
    private readonly authService = inject(AuthService);
    private readonly workspaceContext = inject(WorkspaceContextService);

    private readonly storageKey = 'accounting_business_expenses';

    readonly expenses = signal<BusinessExpense[]>(this.loadExpenses());

    readonly hasWorkspace = computed(() =>
        this.getWorkspaceScope() !== null
    );

    readonly workspaceExpenses = computed(() => {
        const scope = this.getWorkspaceScope();

        if (!scope) {
            return [];
        }

        return this.expenses().filter(expense =>
            this.belongsToWorkspace(expense, scope)
        );
    });

    readonly expenseDate = signal(this.getToday());
    readonly category = signal('Office Expenses');
    readonly description = signal('');
    readonly paymentMethod = signal<ExpensePaymentMethod>('Bank Transfer');
    readonly reference = signal('');
    readonly amount = signal<number | null>(null);
    readonly notes = signal('');

    readonly searchTerm = signal('');
    readonly selectedStatus = signal<'All' | ExpenseStatus>('All');
    readonly showForm = signal(false);
    readonly editingId = signal<string | null>(null);

    readonly errorMessage = signal('');
    readonly successMessage = signal('');

    readonly totalExpenses = computed(() =>
        this.workspaceExpenses()
            .filter(expense => expense.status === 'Posted')
            .reduce((total, expense) => total + expense.amount, 0)
    );

    readonly draftTotal = computed(() =>
        this.workspaceExpenses()
            .filter(expense => expense.status === 'Draft')
            .reduce((total, expense) => total + expense.amount, 0)
    );

    readonly postedCount = computed(() =>
        this.workspaceExpenses()
            .filter(expense => expense.status === 'Posted').length
    );

    readonly draftCount = computed(() =>
        this.workspaceExpenses()
            .filter(expense => expense.status === 'Draft').length
    );

    readonly filteredExpenses = computed(() => {
        const search = this.searchTerm().trim().toLowerCase();
        const status = this.selectedStatus();

        return [...this.workspaceExpenses()]
            .filter(expense => {
                const matchesStatus =
                    status === 'All' || expense.status === status;

                const matchesSearch =
                    !search ||
                    expense.expenseNumber.toLowerCase().includes(search) ||
                    expense.description.toLowerCase().includes(search) ||
                    expense.category.toLowerCase().includes(search) ||
                    expense.reference.toLowerCase().includes(search);

                return matchesStatus && matchesSearch;
            })
            .sort((a, b) =>
                b.expenseDate.localeCompare(a.expenseDate) ||
                b.createdAt.localeCompare(a.createdAt)
            );
    });

    private getWorkspaceScope(): ExpenseWorkspaceScope | null {
        const tenantId = this.authService.user()?.tenantId;
        const company = this.workspaceContext.selectedCompany();
        const book = this.workspaceContext.selectedAccountingBook();

        if (
            !tenantId ||
            !company ||
            !book ||
            book.companyId !== company.id
        ) {
            return null;
        }

        return {
            tenantId: String(tenantId),
            companyId: String(company.id),
            accountingBookId: String(book.id)
        };
    }

    getEditingExpenseNumber(): string {
        const id = this.editingId();

        if (!id) {
            return this.getNextExpenseNumber();
        }

        return this.workspaceExpenses().find(
            expense => expense.id === id
        )?.expenseNumber ?? '';
    }
    
    private belongsToWorkspace(
        expense: BusinessExpense,
        scope: ExpenseWorkspaceScope
    ): boolean {
        return (
            expense.tenantId === scope.tenantId &&
            expense.companyId === scope.companyId &&
            expense.accountingBookId === scope.accountingBookId
        );
    }

    private requireWorkspace(): ExpenseWorkspaceScope {
        const scope = this.getWorkspaceScope();

        if (!scope) {
            throw new Error(
                'Select a valid company and accounting book before managing expenses.'
            );
        }

        return scope;
    }

    private replaceWorkspaceExpenses(
        workspaceExpenses: BusinessExpense[]
    ): void {
        const scope = this.requireWorkspace();

        const otherExpenses = this.expenses().filter(expense =>
            !this.belongsToWorkspace(expense, scope)
        );

        this.expenses.set([
            ...otherExpenses,
            ...workspaceExpenses
        ]);
    }

    private loadExpenses(): BusinessExpense[] {
        try {
            const stored = localStorage.getItem(this.storageKey);

            if (!stored) {
                return [];
            }

            const parsed: unknown = JSON.parse(stored);

            return Array.isArray(parsed)
                ? parsed as BusinessExpense[]
                : [];
        } catch (error) {
            console.error('Unable to load expenses:', error);
            return [];
        }
    }

    private persistExpenses(): void {
        try {
            localStorage.setItem(
                this.storageKey,
                JSON.stringify(this.expenses())
            );
        } catch (error) {
            console.error('Unable to save expenses:', error);
            throw new Error('Could not save expenses to local storage.');
        }
    }

    private getToday(): string {
        const date = new Date();

        return [
            date.getFullYear(),
            String(date.getMonth() + 1).padStart(2, '0'),
            String(date.getDate()).padStart(2, '0')
        ].join('-');
    }

    getNextExpenseNumber(): string {
        const highest = this.workspaceExpenses().reduce((max, expense) => {
            const number = Number(
                expense.expenseNumber.replace('EXP-', '')
            );

            return Number.isFinite(number) ? Math.max(max, number) : max;
        }, 0);

        return `EXP-${String(highest + 1).padStart(5, '0')}`;
    }

    openForm(): void {
        this.clearMessages();

        if (!this.hasWorkspace()) {
            this.errorMessage.set(
                'Select a company and accounting book first.'
            );
            return;
        }

        this.resetForm();
        this.showForm.set(true);
    }

    closeForm(): void {
        this.showForm.set(false);
        this.resetForm();
    }

    editExpense(expense: BusinessExpense): void {
        if (expense.status !== 'Draft') {
            return;
        }

        if (!this.workspaceExpenses().some(item => item.id === expense.id)) {
            return;
        }

        this.clearMessages();
        this.editingId.set(expense.id);
        this.expenseDate.set(expense.expenseDate);
        this.category.set(expense.category);
        this.description.set(expense.description);
        this.paymentMethod.set(expense.paymentMethod);
        this.reference.set(expense.reference);
        this.amount.set(expense.amount);
        this.notes.set(expense.notes);
        this.showForm.set(true);
    }

    saveDraft(): void {
        this.saveExpense('Draft');
    }

    saveAndPost(): void {
        this.saveExpense('Posted');
    }

    private saveExpense(status: 'Draft' | 'Posted'): void {
        this.clearMessages();

        const scope = this.getWorkspaceScope();

        if (!scope) {
            this.errorMessage.set(
                'Select a company and accounting book before saving an expense.'
            );
            return;
        }

        const amount = Number(this.amount());
        const description = this.description().trim();
        const date = this.expenseDate();

        if (!date || !description || !this.category().trim()) {
            this.errorMessage.set(
                'Enter an expense date, category and description.'
            );
            return;
        }

        if (!Number.isFinite(amount) || amount <= 0) {
            this.errorMessage.set('Enter an amount greater than zero.');
            return;
        }

        if (date > this.getToday()) {
            this.errorMessage.set('Expense date cannot be in the future.');
            return;
        }

        const editingId = this.editingId();

        const existing = editingId
            ? this.workspaceExpenses().find(item => item.id === editingId)
            : undefined;

        if (editingId && (!existing || existing.status !== 'Draft')) {
            this.errorMessage.set('Only draft expenses can be edited.');
            return;
        }

        const expense: BusinessExpense = {
            id: existing?.id ?? this.createId(),
            tenantId: scope.tenantId,
            companyId: scope.companyId,
            accountingBookId: scope.accountingBookId,
            expenseNumber: existing?.expenseNumber ?? this.getNextExpenseNumber(),
            expenseDate: date,
            category: this.category().trim(),
            description,
            paymentMethod: this.paymentMethod(),
            reference: this.reference().trim(),
            amount: this.roundMoney(amount),
            notes: this.notes().trim(),
            status,
            createdAt: existing?.createdAt ?? new Date().toISOString(),
            journalEntryId: existing?.journalEntryId
        };

        const previous = this.expenses();
        const currentWorkspaceExpenses = this.workspaceExpenses();

        const updatedWorkspaceExpenses = existing
            ? currentWorkspaceExpenses.map(item =>
                item.id === existing.id ? expense : item
            )
            : [...currentWorkspaceExpenses, expense];

        this.replaceWorkspaceExpenses(updatedWorkspaceExpenses);

        try {
            this.persistExpenses();
        } catch (error) {
            this.expenses.set(previous);
            this.errorMessage.set(
                error instanceof Error
                    ? error.message
                    : 'Unable to save expense.'
            );
            return;
        }

        if (status === 'Posted') {
            try {
                this.postExpenseToLedger(expense);
            } catch (error) {
                this.expenses.set(previous);

                try {
                    this.persistExpenses();
                } catch {
                    // Preserve the original posting error.
                }

                this.errorMessage.set(
                    error instanceof Error
                        ? error.message
                        : 'Unable to post expense to the ledger.'
                );
                return;
            }
        }

        this.successMessage.set(
            status === 'Posted'
                ? 'Expense saved and posted to the General Ledger.'
                : 'Expense draft saved successfully.'
        );

        this.showForm.set(false);
        this.resetForm();
    }

    private postExpenseToLedger(expense: BusinessExpense): void {
        const scope = this.requireWorkspace();

        if (!this.workspaceExpenses().some(item => item.id === expense.id)) {
            throw new Error('This expense does not belong to the active workspace.');
        }

        if (expense.journalEntryId) {
            return;
        }

        const existingEntry = this.accountingData
            .workspaceJournalEntries()
            .find(entry => entry.reference === expense.expenseNumber);

        if (existingEntry) {
            throw new Error(
                'A journal entry already exists for this expense number.'
            );
        }

        const paymentAccountCode = this.getPaymentAccountCode(
            expense.paymentMethod
        );

        if (!this.accountingData.getAccount('5001')) {
            throw new Error('Expense account 5001 is not configured.');
        }

        if (!this.accountingData.getAccount(paymentAccountCode)) {
            throw new Error(
                `Payment account ${paymentAccountCode} is not configured.`
            );
        }

        const journalEntry = this.accountingData.saveEntry({
            date: expense.expenseDate,
            reference: expense.expenseNumber,
            description: `${expense.category}: ${expense.description}`,
            status: 'Posted',
            lines: [
                {
                    accountCode: '5001',
                    description: expense.description,
                    debit: expense.amount,
                    credit: 0
                },
                {
                    accountCode: paymentAccountCode,
                    description: `Paid by ${expense.paymentMethod}`,
                    debit: 0,
                    credit: expense.amount
                }
            ]
        });

        const previous = this.expenses();

        const updatedWorkspaceExpenses = this.workspaceExpenses().map(item =>
            item.id === expense.id
                ? {
                    ...item,
                    status: 'Posted' as const,
                    journalEntryId: journalEntry.id
                }
                : item
        );

        this.replaceWorkspaceExpenses(updatedWorkspaceExpenses);

        try {
            this.persistExpenses();
        } catch (error) {
            this.expenses.set(previous);

            // The journal entry has already been saved.
            // Do not silently remove or reverse it here.
            throw new Error(
                'The journal entry was posted, but the expense record could not be updated with its journal link. Reconcile this expense before retrying.'
            );
        }
    }

    private getPaymentAccountCode(
        method: ExpensePaymentMethod
    ): string {
        switch (method) {
            case 'Cash':
                return '1001';
            case 'Card':
                return '1020';
            case 'Bank Transfer':
                return '1010';
        }
    }

    postDraft(expense: BusinessExpense): void {
        this.clearMessages();

        if (!this.workspaceExpenses().some(item => item.id === expense.id)) {
            this.errorMessage.set(
                'This expense does not belong to the active workspace.'
            );
            return;
        }

        if (expense.status !== 'Draft') {
            this.errorMessage.set('Only draft expenses can be posted.');
            return;
        }

        try {
            this.postExpenseToLedger(expense);
            this.successMessage.set(
                `${expense.expenseNumber} posted to the General Ledger.`
            );
        } catch (error) {
            this.errorMessage.set(
                error instanceof Error
                    ? error.message
                    : 'Unable to post expense.'
            );
        }
    }

    voidExpense(expense: BusinessExpense): void {
        this.clearMessages();

        if (!this.workspaceExpenses().some(item => item.id === expense.id)) {
            this.errorMessage.set(
                'This expense does not belong to the active workspace.'
            );
            return;
        }

        if (expense.status !== 'Draft') {
            this.errorMessage.set(
                'Only draft expenses can be voided. Posted expenses require a reversing journal entry.'
            );
            return;
        }

        const previous = this.expenses();

        const updatedWorkspaceExpenses = this.workspaceExpenses().map(item =>
            item.id === expense.id
                ? { ...item, status: 'Void' as const }
                : item
        );

        this.replaceWorkspaceExpenses(updatedWorkspaceExpenses);

        try {
            this.persistExpenses();
            this.successMessage.set('Expense draft voided.');
        } catch (error) {
            this.expenses.set(previous);
            this.errorMessage.set(
                error instanceof Error
                    ? error.message
                    : 'Unable to void expense.'
            );
        }
    }

    deleteDraft(expense: BusinessExpense): void {
        this.clearMessages();

        if (!this.workspaceExpenses().some(item => item.id === expense.id)) {
            this.errorMessage.set(
                'This expense does not belong to the active workspace.'
            );
            return;
        }

        if (expense.status !== 'Draft') {
            this.errorMessage.set('Only draft expenses can be deleted.');
            return;
        }

        const previous = this.expenses();

        const updatedWorkspaceExpenses = this.workspaceExpenses().filter(
            item => item.id !== expense.id
        );

        this.replaceWorkspaceExpenses(updatedWorkspaceExpenses);

        try {
            this.persistExpenses();
            this.successMessage.set('Expense draft deleted.');
        } catch (error) {
            this.expenses.set(previous);
            this.errorMessage.set(
                error instanceof Error
                    ? error.message
                    : 'Unable to delete expense.'
            );
        }
    }

    updateExpenseDate(value: string): void {
        this.expenseDate.set(value);
    }

    updateCategory(value: string): void {
        this.category.set(value);
    }

    updateDescription(value: string): void {
        this.description.set(value);
    }

    updatePaymentMethod(value: string): void {
        if (
            value === 'Cash' ||
            value === 'Bank Transfer' ||
            value === 'Card'
        ) {
            this.paymentMethod.set(value);
        }
    }

    updateReference(value: string): void {
        this.reference.set(value);
    }

    updateAmount(value: number | null): void {
        this.amount.set(value);
    }

    updateNotes(value: string): void {
        this.notes.set(value);
    }

    updateSearch(value: string): void {
        this.searchTerm.set(value);
    }

    updateStatus(value: string): void {
        if (
            value === 'All' ||
            value === 'Draft' ||
            value === 'Posted' ||
            value === 'Void'
        ) {
            this.selectedStatus.set(value);
        }
    }

    clearFilters(): void {
        this.searchTerm.set('');
        this.selectedStatus.set('All');
    }

    resetForm(): void {
        this.editingId.set(null);
        this.expenseDate.set(this.getToday());
        this.category.set('Office Expenses');
        this.description.set('');
        this.paymentMethod.set('Bank Transfer');
        this.reference.set('');
        this.amount.set(null);
        this.notes.set('');
    }

    exportCsv(): void {
        const headers = [
            'Expense Number',
            'Date',
            'Category',
            'Description',
            'Payment Method',
            'Reference',
            'Amount',
            'Status',
            'Journal Entry ID'
        ];

        const rows = this.filteredExpenses().map(expense => [
            expense.expenseNumber,
            expense.expenseDate,
            expense.category,
            expense.description,
            expense.paymentMethod,
            expense.reference,
            expense.amount.toFixed(2),
            expense.status,
            expense.journalEntryId ?? ''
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
        link.download = 'business-expenses.csv';
        link.click();

        URL.revokeObjectURL(url);
    }

    roundMoney(value: number): number {
        return Math.round((value + Number.EPSILON) * 100) / 100;
    }

    private createId(): string {
        return `EXP-${Date.now()}-${Math.random().toString(36).slice(2, 8)}`;
    }

    private clearMessages(): void {
        this.errorMessage.set('');
        this.successMessage.set('');
    }
}
