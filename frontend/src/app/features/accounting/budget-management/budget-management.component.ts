
import { CommonModule } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AccountingDataService } from '../services/accounting-data.service';
import { AuthService } from '../../../core/auth/auth.service';
import { WorkspaceContextService } from '../../../core/services/workspace-context.service';

type BudgetFrequency = 'Monthly';

interface AccountBudget {
    id: string;
    accountCode: string;
    period: string;
    amount: number;
    notes: string;
    createdAt: string;
    tenantId?: string;
    companyId?: string;
    accountingBookId?: string;
}

interface BudgetWorkspaceScope {
    tenantId: string;
    companyId: string;
    accountingBookId: string;
}

@Component({
    selector: 'app-budget-management',
    standalone: true,
    imports: [CommonModule, FormsModule],
    templateUrl: './budget-management.component.html'
})
export class BudgetManagementComponent {
    private readonly storageKey = 'accounting_account_budgets';

    private accounting = inject(AccountingDataService);
    private readonly authService = inject(AuthService);
    private readonly workspaceContext = inject(WorkspaceContextService);

    // Retains budgets belonging to every workspace.
    readonly budgets = signal<AccountBudget[]>(this.loadBudgets());

    private getWorkspaceScope(): BudgetWorkspaceScope | null {
        const tenantId = this.authService.user()?.tenantId;
        const company = this.workspaceContext.selectedCompany();
        const book = this.workspaceContext.selectedAccountingBook();

        if (
            !tenantId ||
            !company?.id ||
            !book?.id ||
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

    readonly hasWorkspace = computed(() =>
        this.getWorkspaceScope() !== null
    );

    private belongsToWorkspace(
        record: {
            tenantId?: string;
            companyId?: string;
            accountingBookId?: string;
        },
        scope: BudgetWorkspaceScope
    ): boolean {
        return (
            record.tenantId === scope.tenantId &&
            record.companyId === scope.companyId &&
            record.accountingBookId === scope.accountingBookId
        );
    }

    private requireWorkspace(): BudgetWorkspaceScope | null {
        const scope = this.getWorkspaceScope();

        if (!scope) {
            alert('Select a valid company and accounting book first.');
            return null;
        }

        return scope;
    }

    readonly workspaceBudgets = computed(() => {
        const scope = this.getWorkspaceScope();

        if (!scope) {
            return [];
        }

        return this.budgets().filter(budget =>
            this.belongsToWorkspace(budget, scope)
        );
    });

    readonly selectedPeriod = signal(this.currentPeriod());
    readonly searchTerm = signal('');
    readonly selectedAccount = signal('All');

    readonly form = {
        accountCode: '',
        period: this.currentPeriod(),
        amount: 0,
        notes: ''
    };

    readonly accounts = computed(() => this.accounting.accounts());

    readonly monthlyBudgets = computed(() =>
        this.workspaceBudgets().filter(
            budget => budget.period === this.selectedPeriod()
        )
    );

    readonly filteredBudgets = computed(() => {
        const search = this.searchTerm().trim().toLowerCase();
        const accountFilter = this.selectedAccount();

        return this.monthlyBudgets().filter(budget => {
            const account = this.accounting.getAccount(budget.accountCode);

            const matchesSearch =
                !search ||
                budget.accountCode.toLowerCase().includes(search) ||
                (account?.name ?? '').toLowerCase().includes(search);

            const matchesAccount =
                accountFilter === 'All' ||
                budget.accountCode === accountFilter;

            return matchesSearch && matchesAccount;
        });
    });

    readonly totalBudget = computed(() =>
        this.monthlyBudgets().reduce(
            (total, budget) => total + budget.amount,
            0
        )
    );

    readonly totalActual = computed(() =>
        this.monthlyBudgets().reduce(
            (total, budget) =>
                total + this.getActualForPeriod(
                    budget.accountCode,
                    budget.period
                ),
            0
        )
    );

    readonly totalVariance = computed(() =>
        this.totalBudget() - this.totalActual()
    );

    readonly annualBudget = computed(() => {
        const year = this.selectedPeriod().slice(0, 4);

        return this.workspaceBudgets()
            .filter(budget => budget.period.startsWith(`${year}-`))
            .reduce((total, budget) => total + budget.amount, 0);
    });

    readonly annualActual = computed(() => {
        const year = this.selectedPeriod().slice(0, 4);

        return this.workspaceBudgets()
            .filter(budget => budget.period.startsWith(`${year}-`))
            .reduce(
                (total, budget) =>
                    total + this.getActualForPeriod(
                        budget.accountCode,
                        budget.period
                    ),
                0
            );
    });

    readonly annualVariance = computed(() =>
        this.annualBudget() - this.annualActual()
    );

    readonly annualPeriods = computed(() => {
        const year = Number(this.selectedPeriod().slice(0, 4));

        return Array.from({ length: 12 }, (_, index) => {
            const period = `${year}-${String(index + 1).padStart(2, '0')}`;

            const periodBudgets = this.workspaceBudgets().filter(
                item => item.period === period
            );

            const budget = periodBudgets.reduce(
                (sum, item) => sum + item.amount,
                0
            );

            const actual = periodBudgets.reduce(
                (sum, item) =>
                    sum + this.getActualForPeriod(
                        item.accountCode,
                        item.period
                    ),
                0
            );

            return {
                period,
                label: new Date(year, index, 1).toLocaleString(
                    'en',
                    { month: 'short' }
                ),
                budget,
                actual,
                variance: budget - actual
            };
        });
    });

    constructor() {
        this.form.accountCode = this.accounts()[0]?.code ?? '';
    }

    private currentPeriod(): string {
        return new Date().toISOString().slice(0, 7);
    }

    private loadBudgets(): AccountBudget[] {
        try {
            const stored = localStorage.getItem(this.storageKey);

            return stored
                ? JSON.parse(stored) as AccountBudget[]
                : [];
        } catch (error) {
            console.error('Unable to load budgets:', error);
            return [];
        }
    }

    private persist(): void {
        localStorage.setItem(
            this.storageKey,
            JSON.stringify(this.budgets())
        );
    }

    private round(value: number): number {
        return Math.round((value + Number.EPSILON) * 100) / 100;
    }

    private isDebitNormal(accountCode: string): boolean {
        // Assets and expenses normally carry debit balances.
        return ['1', '5'].includes(accountCode.charAt(0));
    }

    getActualForPeriod(accountCode: string, period: string): number {
        const account = this.accounting.getAccount(accountCode);

        if (!account || !/^\d{4}-(0[1-9]|1[0-2])$/.test(period)) {
            return 0;
        }

        const debitNormal = this.isDebitNormal(accountCode);

        const movement = this.accounting.workspacePostedEntries()
            .filter(entry => entry.date.startsWith(period))
            .flatMap(entry => entry.lines)
            .filter(line => line.accountCode === accountCode)
            .reduce(
                (total, line) =>
                    total + (debitNormal
                        ? line.debit - line.credit
                        : line.credit - line.debit),
                0
            );

        return this.round(movement);
    }

    getVariance(
        accountCode: string,
        period: string,
        budget: number
    ): number {
        return this.round(
            budget - this.getActualForPeriod(accountCode, period)
        );
    }

    getVariancePercentage(
        accountCode: string,
        period: string,
        budget: number
    ): number {
        if (budget === 0) {
            return 0;
        }

        return this.round(
            (this.getVariance(accountCode, period, budget) / budget) * 100
        );
    }

    getUtilisation(
        accountCode: string,
        period: string,
        budget: number
    ): number {
        if (budget <= 0) {
            return 0;
        }

        return this.round(
            (this.getActualForPeriod(accountCode, period) / budget) * 100
        );
    }

    saveBudget(): void {
        const scope = this.requireWorkspace();

        if (!scope) {
            return;
        }

        const amount = Number(this.form.amount);
        const period = this.form.period;
        const accountCode = this.form.accountCode;

        if (!this.accounting.getAccount(accountCode)) {
            alert('Select a valid account.');
            return;
        }

        if (!/^\d{4}-(0[1-9]|1[0-2])$/.test(period)) {
            alert('Select a valid budget month.');
            return;
        }

        if (!Number.isFinite(amount) || amount < 0) {
            alert('Enter a valid budget amount.');
            return;
        }

        const existing = this.workspaceBudgets().find(
            item =>
                item.accountCode === accountCode &&
                item.period === period
        );

        const previous = this.budgets();

        let updated: AccountBudget[];

        if (existing) {
            updated = previous.map(item =>
                item.id === existing.id &&
                this.belongsToWorkspace(item, scope)
                    ? {
                        ...item,
                        amount: this.round(amount),
                        notes: this.form.notes.trim()
                    }
                    : item
            );
        } else {
            updated = [
                {
                    id: crypto.randomUUID(),
                    accountCode,
                    period,
                    amount: this.round(amount),
                    notes: this.form.notes.trim(),
                    createdAt: new Date().toISOString(),
                    ...scope
                },
                ...previous
            ];
        }

        this.budgets.set(updated);

        try {
            this.persist();
            this.selectedPeriod.set(period);
            this.form.amount = 0;
            this.form.notes = '';
            alert('Budget saved successfully.');
        } catch (error) {
            this.budgets.set(previous);
            console.error(error);
            alert('Unable to save the budget.');
        }
    }

    editBudget(budget: AccountBudget): void {
        const scope = this.requireWorkspace();

        if (
            !scope ||
            !this.belongsToWorkspace(budget, scope)
        ) {
            alert('This budget does not belong to the selected workspace.');
            return;
        }

        this.form.accountCode = budget.accountCode;
        this.form.period = budget.period;
        this.form.amount = budget.amount;
        this.form.notes = budget.notes;
    }

    deleteBudget(id: string): void {
        const scope = this.requireWorkspace();

        if (!scope) {
            return;
        }

        const budget = this.workspaceBudgets().find(
            item => item.id === id
        );

        if (!budget) {
            alert('Budget not found in the selected workspace.');
            return;
        }

        if (!confirm('Delete this budget?')) {
            return;
        }

        const previous = this.budgets();

        this.budgets.update(items =>
            items.filter(item =>
                !(
                    item.id === id &&
                    this.belongsToWorkspace(item, scope)
                )
            )
        );

        try {
            this.persist();
        } catch (error) {
            this.budgets.set(previous);
            console.error(error);
            alert('Unable to delete the budget.');
        }
    }

    updatePeriod(value: string): void {
        this.selectedPeriod.set(value);
    }

    updateSearch(value: string): void {
        this.searchTerm.set(value);
    }

    updateAccountFilter(value: string): void {
        this.selectedAccount.set(value);
    }

    exportCsv(): void {
        const headers = [
            'Period',
            'Account Code',
            'Account Name',
            'Budget',
            'Actual',
            'Variance',
            'Variance Percentage'
        ];

        const rows = this.filteredBudgets().map(budget => {
            const account = this.accounting.getAccount(budget.accountCode);
            const actual = this.getActualForPeriod(
                budget.accountCode,
                budget.period
            );

            return [
                budget.period,
                budget.accountCode,
                account?.name ?? '',
                budget.amount,
                actual,
                this.getVariance(
                    budget.accountCode,
                    budget.period,
                    budget.amount
                ),
                this.getVariancePercentage(
                    budget.accountCode,
                    budget.period,
                    budget.amount
                )
            ];
        });

        const csv = [headers, ...rows]
            .map(row =>
                row.map(value =>
                    `"${String(value).replace(/"/g, '""')}"`
                ).join(',')
            )
            .join('\r\n');

        const blob = new Blob([csv], {
            type: 'text/csv;charset=utf-8;'
        });

        const url = URL.createObjectURL(blob);
        const link = document.createElement('a');
        link.href = url;
        link.download = `budget-${this.selectedPeriod()}.csv`;
        link.click();
        URL.revokeObjectURL(url);
    }
}
