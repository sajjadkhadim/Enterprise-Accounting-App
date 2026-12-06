
import { CommonModule } from '@angular/common';
import {
    Component,
    OnInit,
    computed,
    inject,
    signal,
    ElementRef,
    HostListener,
    ViewChild
} from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import {
    LucideNetwork,
    LucideRefreshCw,
    LucideBookOpen,
    LucideAlertCircle,
    LucideArrowRight,
    LucidePlus,
    LucideX
} from '@lucide/angular';

import { AuthService } from '../../core/auth/auth.service';
import { WorkspaceContextService } from '../../core/services/workspace-context.service';

import {
    ChartOfAccountsService,
    ChartAccount,
    CreateAccountRequest,
    UpdateAccountRequest
} from './chart-of-accounts.service';

import {
    ChartOfAccounts,
    CreateChartOfAccountsRequest
} from './chart-of-accounts.models';

interface AccountTreeNode {
    account: ChartAccount;
    children: AccountTreeNode[];
}

interface AccountTreeRow {
    account: ChartAccount;
    depth: number;
    hasChildren: boolean;
    expanded: boolean;
}

@Component({
    selector: 'app-chart-of-accounts',
    standalone: true,
    imports: [
        CommonModule,
        ReactiveFormsModule,
        LucideNetwork,
        LucideRefreshCw,
        LucideBookOpen,
        LucideAlertCircle,
        LucideArrowRight,
        LucidePlus,
        LucideX
    ],
    templateUrl: './chart-of-accounts.component.html',
    styleUrl: './chart-of-accounts.component.scss'
})
export class ChartOfAccountsComponent implements OnInit {
    private readonly chartService = inject(ChartOfAccountsService);
    private readonly workspace = inject(WorkspaceContextService);
    private readonly authService = inject(AuthService);
    private readonly fb = inject(FormBuilder);

    readonly selectedCompany = this.workspace.selectedCompany;
    readonly selectedBook = this.workspace.selectedAccountingBook;

    readonly charts = signal<ChartOfAccounts[]>([]);
    readonly chart = signal<ChartOfAccounts | null>(null);
    readonly accounts = signal<ChartAccount[]>([]);

    readonly editingAccount = signal<ChartAccount | null>(null);
    readonly viewingAccount = signal<ChartAccount | null>(null);

    readonly accountSearch = signal('');
    readonly accountTypeFilter = signal('');
    readonly postingFilter = signal('');

    readonly pageSize = signal(10);
    readonly currentPage = signal(1);

    readonly loading = signal(false);
    readonly loadingAccounts = signal(false);
    readonly loadingEditAccount = signal(false);
    readonly loadingViewAccount = signal(false);
    readonly saving = signal(false);
    readonly loadingHierarchy = signal(false);

    readonly showCreateForm = signal(false);
    readonly showAccountForm = signal(false);
    readonly showEditAccountForm = signal(false);
    readonly showAccountDetails = signal(false);
    readonly showMoveAccountForm = signal(false);

    readonly errorMessage = signal('');
    readonly successMessage = signal('');

    readonly expandedAccountIds = signal<Set<string>>(new Set());
    readonly hierarchyLevelFilter = signal('');

    @ViewChild('accountSearchInput')
    private accountSearchInput?: ElementRef<HTMLInputElement>;

    @HostListener('document:keydown', ['$event'])
    handleAccountSearchShortcut(event: KeyboardEvent): void {
        if (
            (event.ctrlKey || event.metaKey) &&
            event.key.toLowerCase() === 'k'
        ) {
            event.preventDefault();
            this.accountSearchInput?.nativeElement.focus();
        }

        if (event.key === 'Escape' && this.accountSearch()) {
            this.onAccountSearchChange('');
        }
    }

    readonly availableParentAccounts = computed(() => {
        const account = this.viewingAccount();

        if (!account) {
            return [];
        }

        const excludedIds = this.getDescendantIds(account.id);
        excludedIds.add(account.id);

        return this.accounts()
            .filter(item => !excludedIds.has(item.id))
            .sort((a, b) =>
                a.code.localeCompare(b.code, undefined, { numeric: true })
            );
    });

    readonly siblingAccounts = computed(() => {
        const account = this.viewingAccount();

        if (!account) {
            return [];
        }

        return this.accounts()
            .filter(item =>
                item.parentAccountId === account.parentAccountId &&
                item.id !== account.id
            )
            .sort((a, b) =>
                a.code.localeCompare(b.code, undefined, { numeric: true })
            );
    });

    readonly siblingPosition = computed(() => {
        const account = this.viewingAccount();

        if (!account) {
            return { current: 0, total: 0 };
        }

        const siblings = this.accounts()
            .filter(item =>
                item.parentAccountId === account.parentAccountId
            )
            .sort((a, b) =>
                a.code.localeCompare(b.code, undefined, { numeric: true })
            );

        return {
            current: siblings.findIndex(item => item.id === account.id) + 1,
            total: siblings.length
        };
    });

    openPreviousSibling(): void {
        const account = this.viewingAccount();
        const siblings = this.siblingAccounts();

        if (!account || siblings.length === 0) {
            return;
        }

        const allSiblings = this.accounts()
            .filter(item =>
                item.parentAccountId === account.parentAccountId
            )
            .sort((a, b) =>
                a.code.localeCompare(b.code, undefined, { numeric: true })
            );

        const currentIndex = allSiblings.findIndex(
            item => item.id === account.id
        );

        if (currentIndex > 0) {
            this.openAccountDetails(allSiblings[currentIndex - 1]);
        }
    }

    openNextSibling(): void {
        const account = this.viewingAccount();
        const siblings = this.siblingAccounts();

        if (!account || siblings.length === 0) {
            return;
        }

        const allSiblings = this.accounts()
            .filter(item =>
                item.parentAccountId === account.parentAccountId
            )
            .sort((a, b) =>
                a.code.localeCompare(b.code, undefined, { numeric: true })
            );

        const currentIndex = allSiblings.findIndex(
            item => item.id === account.id
        );

        if (currentIndex >= 0 && currentIndex < allSiblings.length - 1) {
            this.openAccountDetails(allSiblings[currentIndex + 1]);
        }
    }

    openParentAccount(): void {
        const account = this.viewingAccount();

        if (!account?.parentAccountId) {
            return;
        }

        const parent = this.accounts().find(
            item => item.id === account.parentAccountId
        );

        if (parent) {
            this.openAccountDetails(parent);
        }
    }

    openFirstChildAccount(): void {
        const account = this.viewingAccount();

        if (!account) {
            return;
        }

        const child = this.accounts()
            .filter(item => item.parentAccountId === account.id)
            .sort((a, b) =>
                a.code.localeCompare(b.code, undefined, { numeric: true })
            )[0];

        if (child) {
            this.openAccountDetails(child);
        }
    }

    readonly directChildAccounts = computed(() => {
        const account = this.viewingAccount();

        if (!account) {
            return [];
        }

        return this.accounts()
            .filter(item => item.parentAccountId === account.id)
            .sort((a, b) =>
                a.code.localeCompare(b.code, undefined, { numeric: true })
            );
    });

    readonly directChildCount = computed(
        () => this.directChildAccounts().length
    );

    readonly descendantAccountCount = computed(() => {
        const account = this.viewingAccount();

        return account
            ? this.getDescendantIds(account.id).size
            : 0;
    });

    readonly descendantAccounts = computed(() => {
        const account = this.viewingAccount();

        if (!account) {
            return [];
        }

        const descendantIds = this.getDescendantIds(account.id);

        return this.accounts()
            .filter(item => descendantIds.has(item.id))
            .sort((a, b) =>
                a.code.localeCompare(b.code, undefined, { numeric: true })
            );
    });

    readonly hierarchyDepth = computed(() => {
        const account = this.viewingAccount();
        return account ? this.getAccountHierarchyPath(account).length : 0;
    });

    openLastChildAccount(): void {
        const children = this.directChildAccounts();

        if (children.length === 0) {
            return;
        }

        this.openAccountDetails(children[children.length - 1]);
    }

    onHierarchyLevelFilterChange(value: string): void {
        this.hierarchyLevelFilter.set(value);
        this.currentPage.set(1);
    }

    readonly availableHierarchyLevels = computed(() =>
        [...new Set(this.accounts().map(account => account.level))]
            .sort((a, b) => a - b)
    );

    readonly hierarchyLevelSummary = computed(() => {
        const accounts = this.accounts();

        return this.availableHierarchyLevels().map(level => ({
            level,
            count: accounts.filter(account => account.level === level).length
        }));
    });

    readonly filteredAccounts = computed(() => {
        const search = this.accountSearch().trim().toLowerCase();
        const accountType = this.accountTypeFilter();
        const posting = this.postingFilter();
        const hierarchyLevel = this.hierarchyLevelFilter();

        return this.accounts().filter(account => {
            const matchesSearch =
                !search ||
                account.code.toLowerCase().includes(search) ||
                account.name.toLowerCase().includes(search);

            const matchesType =
                !accountType ||
                account.accountType.toString() === accountType;

            const matchesPosting =
                !posting ||
                (posting === 'allowed' && account.isPostingAllowed) ||
                (posting === 'blocked' && !account.isPostingAllowed);

            const matchesLevel =
                !hierarchyLevel ||
                account.level.toString() === hierarchyLevel;

            return matchesSearch &&
                matchesType &&
                matchesPosting &&
                matchesLevel;
        });
    });

    readonly accountTree = computed<AccountTreeNode[]>(() => {
        const allAccounts = this.accounts();
        const matchingAccounts = this.filteredAccounts();

        const accountById = new Map(
            allAccounts.map(account => [account.id, account])
        );

        const relevantIds = new Set(
            matchingAccounts.map(account => account.id)
        );

        for (const account of matchingAccounts) {
            let parentId = account.parentAccountId;
            const visitedAncestors = new Set<string>();

            while (parentId && !visitedAncestors.has(parentId)) {
                visitedAncestors.add(parentId);

                const parent = accountById.get(parentId);

                if (!parent) {
                    break;
                }

                relevantIds.add(parent.id);
                parentId = parent.parentAccountId;
            }
        }

        const relevantAccounts = allAccounts.filter(
            account => relevantIds.has(account.id)
        );

        const childrenByParent = new Map<string | null, ChartAccount[]>();

        for (const account of relevantAccounts) {
            const parentId =
                account.parentAccountId &&
                    relevantIds.has(account.parentAccountId)
                    ? account.parentAccountId
                    : null;

            const children = childrenByParent.get(parentId) ?? [];
            children.push(account);
            childrenByParent.set(parentId, children);
        }

        const sortAccounts = (items: ChartAccount[]) =>
            [...items].sort((a, b) =>
                a.code.localeCompare(b.code, undefined, { numeric: true })
            );

        for (const [parentId, children] of childrenByParent) {
            childrenByParent.set(parentId, sortAccounts(children));
        }

        const visited = new Set<string>();

        const buildNode = (
            account: ChartAccount,
            ancestors: Set<string>
        ): AccountTreeNode => {
            visited.add(account.id);

            const nextAncestors = new Set(ancestors);
            nextAncestors.add(account.id);

            const children = (childrenByParent.get(account.id) ?? [])
                .filter(child =>
                    !nextAncestors.has(child.id) && !visited.has(child.id)
                )
                .map(child => buildNode(child, nextAncestors));

            return { account, children };
        };

        const roots = childrenByParent.get(null) ?? [];
        const tree = roots
            .filter(account => !visited.has(account.id))
            .map(account => buildNode(account, new Set<string>()));

        for (const account of relevantAccounts) {
            if (!visited.has(account.id)) {
                tree.push(buildNode(account, new Set<string>()));
            }
        }

        return tree;
    });

    readonly visibleTreeRows = computed<AccountTreeRow[]>(() => {
        const rows: AccountTreeRow[] = [];
        const expandedIds = this.expandedAccountIds();

        const hasActiveFilters =
            !!this.accountSearch().trim() ||
            !!this.accountTypeFilter() ||
            !!this.postingFilter() ||
            !!this.hierarchyLevelFilter();

        const visit = (nodes: AccountTreeNode[], depth: number): void => {
            for (const node of nodes) {
                const hasChildren = node.children.length > 0;

                const expanded =
                    hasChildren &&
                    (hasActiveFilters || expandedIds.has(node.account.id));

                rows.push({
                    account: node.account,
                    depth,
                    hasChildren,
                    expanded
                });

                if (expanded) {
                    visit(node.children, depth + 1);
                }
            }
        };

        visit(this.accountTree(), 0);

        return rows;
    });

    readonly paginatedTreeRows = computed(() => {
        const rows = this.visibleTreeRows();
        const pageSize = this.pageSize();
        const totalPages = Math.max(1, Math.ceil(rows.length / pageSize));
        const safePage = Math.min(this.currentPage(), totalPages);
        const start = (safePage - 1) * pageSize;

        return rows.slice(start, start + pageSize);
    });

    readonly treeRowCount = computed(
        () => this.visibleTreeRows().length
    );

    readonly filteredAccountCount = computed(
        () => this.visibleTreeRows().length
    );

    readonly totalPages = computed(() =>
        Math.max(
            1,
            Math.ceil(this.filteredAccountCount() / this.pageSize())
        )
    );

    readonly paginatedAccounts = computed(() => {
        const start = (this.currentPage() - 1) * this.pageSize();

        return this.filteredAccounts().slice(
            start,
            start + this.pageSize()
        );
    });

    readonly firstVisibleAccount = computed(() => {
        const count = this.filteredAccountCount();

        if (count === 0) {
            return 0;
        }

        const safePage = Math.min(this.currentPage(), this.totalPages());

        return (safePage - 1) * this.pageSize() + 1;
    });

    readonly lastVisibleAccount = computed(() => {
        const count = this.filteredAccountCount();

        if (count === 0) {
            return 0;
        }

        const safePage = Math.min(this.currentPage(), this.totalPages());

        return Math.min(safePage * this.pageSize(), count);
    });

    readonly chartForm = this.fb.nonNullable.group({
        name: ['', [Validators.required, Validators.maxLength(150)]],
        code: [
            '',
            [
                Validators.required,
                Validators.maxLength(30),
                Validators.pattern(/^[a-zA-Z0-9_-]+$/)
            ]
        ],
        description: ['', Validators.maxLength(500)]
    });

    readonly accountForm = this.fb.nonNullable.group({
        parentAccountId: [''],
        code: ['', [Validators.required, Validators.maxLength(50)]],
        name: ['', [Validators.required, Validators.maxLength(200)]],
        accountType: [1, Validators.required],
        accountCategory: [1, Validators.required],
        cashFlowCategory: [4, Validators.required],
        isCashOrCashEquivalent: [false],
        isPostingAllowed: [true]
    });

    readonly editAccountForm = this.fb.nonNullable.group({
        name: ['', [Validators.required, Validators.maxLength(200)]],
        cashFlowCategory: [4, Validators.required],
        isCashOrCashEquivalent: [false],
        isPostingAllowed: [true],
        isActive: [true]
    });

    readonly moveAccountForm = this.fb.nonNullable.group({
        parentAccountId: ['']
    });

    ngOnInit(): void {
        this.loadChart();
    }

    loadChart(): void {
        const book = this.selectedBook();

        if (!book) {
            this.charts.set([]);
            this.chart.set(null);
            this.accounts.set([]);
            this.expandedAccountIds.set(new Set());
            this.errorMessage.set(
                'Select an accounting book before accessing its charts of accounts.'
            );
            return;
        }

        this.loading.set(true);
        this.errorMessage.set('');
        this.successMessage.set('');
        this.chart.set(null);
        this.accounts.set([]);
        this.expandedAccountIds.set(new Set());
        this.resetAccountFilters();

        this.chartService.getCharts(book.id).subscribe({
            next: charts => {
                this.charts.set(charts);
                this.loading.set(false);
            },
            error: error => {
                this.loading.set(false);
                this.errorMessage.set(
                    error?.error?.detail ||
                    error?.error?.message ||
                    'Unable to load charts of accounts. Please try again.'
                );
            }
        });
    }

    showCreateChartForm(): void {
        this.chartForm.reset({
            name: '',
            code: '',
            description: ''
        });

        this.errorMessage.set('');
        this.successMessage.set('');
        this.showCreateForm.set(true);
    }

    clearAccountFilters(): void {
        this.accountSearch.set('');
        this.accountTypeFilter.set('');
        this.postingFilter.set('');
        this.hierarchyLevelFilter.set('');
        this.selectedSuggestionIndex.set(-1);
        this.currentPage.set(1);
    }

    onAccountSearchChange(value: string): void {
        this.accountSearch.set(value);
        this.selectedSuggestionIndex.set(-1);
        this.currentPage.set(1);
    }

    onAccountTypeFilterChange(value: string): void {
        this.accountTypeFilter.set(value);
        this.currentPage.set(1);
    }

    onPostingFilterChange(value: string): void {
        this.postingFilter.set(value);
        this.currentPage.set(1);
    }

    changePageSize(value: string): void {
        const size = Number(value);

        if (![10, 25, 50, 100].includes(size)) {
            return;
        }

        this.pageSize.set(size);
        this.currentPage.set(1);
    }

    previousPage(): void {
        this.currentPage.update(page => Math.max(1, page - 1));
    }

    nextPage(): void {
        this.currentPage.update(page =>
            Math.min(this.totalPages(), page + 1)
        );
    }

    toggleAccountExpansion(accountId: string): void {
        this.expandedAccountIds.update(current => {
            const updated = new Set(current);

            if (updated.has(accountId)) {
                updated.delete(accountId);
            } else {
                updated.add(accountId);
            }

            return updated;
        });
    }

    isAccountExpanded(accountId: string): boolean {
        return this.expandedAccountIds().has(accountId);
    }

    hasAccountChildren(accountId: string): boolean {
        return this.accounts().some(
            account => account.parentAccountId === accountId
        );
    }

    expandAllAccounts(): void {
        const expanded = new Set<string>();

        for (const account of this.accounts()) {
            if (this.hasAccountChildren(account.id)) {
                expanded.add(account.id);
            }
        }

        this.expandedAccountIds.set(expanded);
    }

    collapseAllAccounts(): void {
        this.expandedAccountIds.set(new Set());
    }

    private initializeAccountExpansion(accounts: ChartAccount[]): void {
        const parentIds = new Set(
            accounts
                .map(account => account.parentAccountId)
                .filter((id): id is string => !!id)
        );

        this.expandedAccountIds.set(parentIds);
    }

    private resetAccountFilters(): void {
        this.accountSearch.set('');
        this.accountTypeFilter.set('');
        this.postingFilter.set('');
        this.hierarchyLevelFilter.set('');
        this.selectedSuggestionIndex.set(-1);
        this.currentPage.set(1);
    }

    cancelCreateChart(): void {
        this.showCreateForm.set(false);
        this.chartForm.reset();
    }

    createChart(): void {
        const book = this.selectedBook();

        if (!book || this.chartForm.invalid || this.saving()) {
            this.chartForm.markAllAsTouched();
            return;
        }

        const request: CreateChartOfAccountsRequest = {
            accountingBookId: book.id,
            name: this.chartForm.controls.name.value.trim(),
            code: this.chartForm.controls.code.value.trim().toUpperCase(),
            description:
                this.chartForm.controls.description.value.trim() || null
        };

        this.saving.set(true);
        this.errorMessage.set('');

        this.chartService.createChart(request).subscribe({
            next: createdChart => {
                this.saving.set(false);
                this.showCreateForm.set(false);
                this.chartForm.reset();

                this.charts.update(charts => [...charts, createdChart]);
                this.successMessage.set(
                    `Chart "${createdChart.name}" was created successfully.`
                );
            },
            error: error => {
                this.saving.set(false);
                this.errorMessage.set(
                    error?.error?.detail ||
                    error?.error?.message ||
                    error?.error ||
                    'Unable to create the chart of accounts.'
                );
            }
        });
    }

    openChart(chart: ChartOfAccounts): void {
        if (!chart.isActive) {
            return;
        }

        this.chart.set(chart);
        this.accounts.set([]);
        this.expandedAccountIds.set(new Set());
        this.resetAccountFilters();
        this.errorMessage.set('');
        this.loadingAccounts.set(true);

        this.chartService.getAccounts(chart.id).subscribe({
            next: accounts => {
                this.accounts.set(accounts);
                this.initializeAccountExpansion(accounts);
                this.loadingAccounts.set(false);
            },
            error: error => {
                this.loadingAccounts.set(false);
                this.errorMessage.set(
                    error?.error?.detail ||
                    error?.error?.message ||
                    'Unable to load accounts for this chart.'
                );
            }
        });
    }

    closeChart(): void {
        this.chart.set(null);
        this.accounts.set([]);
        this.expandedAccountIds.set(new Set());
        this.closeEditAccountForm();
        this.closeAccountDetails();
        this.resetAccountFilters();
        this.errorMessage.set('');
    }

    openAccountForm(): void {
        this.accountForm.reset({
            parentAccountId: '',
            code: '',
            name: '',
            accountType: 1,
            accountCategory: 1,
            cashFlowCategory: 4,
            isCashOrCashEquivalent: false,
            isPostingAllowed: true
        });

        this.errorMessage.set('');
        this.successMessage.set('');
        this.showAccountForm.set(true);
    }

    closeAccountForm(): void {
        this.showAccountForm.set(false);
        this.accountForm.reset();
    }

    createAccount(): void {
        const selectedChart = this.chart();

        if (!selectedChart || this.accountForm.invalid || this.saving()) {
            this.accountForm.markAllAsTouched();
            return;
        }

        const parentId =
            this.accountForm.controls.parentAccountId.value || null;

        const parent = parentId
            ? this.accounts().find(account => account.id === parentId)
            : null;

        if (parentId && !parent) {
            this.errorMessage.set(
                'The selected parent account could not be found.'
            );
            return;
        }

        const request: CreateAccountRequest = {
            chartOfAccountsId: selectedChart.id,
            parentAccountId: parentId,
            code: this.accountForm.controls.code.value.trim(),
            name: this.accountForm.controls.name.value.trim(),
            accountType: Number(this.accountForm.controls.accountType.value),
            accountCategory: Number(this.accountForm.controls.accountCategory.value),
            cashFlowCategory: Number(this.accountForm.controls.cashFlowCategory.value),
            isCashOrCashEquivalent:
                this.accountForm.controls.isCashOrCashEquivalent.value,
            level: parent ? parent.level + 1 : 1,
            isPostingAllowed: this.accountForm.controls.isPostingAllowed.value
        };

        this.saving.set(true);
        this.errorMessage.set('');

        this.chartService.createAccount(request).subscribe({
            next: account => {
                const updatedAccounts = [...this.accounts(), account].sort(
                    (a, b) =>
                        a.code.localeCompare(b.code, undefined, { numeric: true })
                );

                this.accounts.set(updatedAccounts);

                if (parentId) {
                    this.expandedAccountIds.update(current => {
                        const updated = new Set(current);
                        updated.add(parentId);
                        return updated;
                    });
                }

                this.saving.set(false);
                this.showAccountForm.set(false);
                this.accountForm.reset();
                this.currentPage.set(1);

                this.successMessage.set(
                    `Account "${account.code} - ${account.name}" was created successfully.`
                );
            },
            error: error => {
                this.saving.set(false);
                this.errorMessage.set(
                    error?.error?.detail ||
                    error?.error?.message ||
                    error?.error ||
                    'Unable to create the account.'
                );
            }
        });
    }

    openEditAccountForm(account: ChartAccount): void {
        if (this.loadingEditAccount() || this.saving()) {
            return;
        }

        this.closeAccountDetails();
        this.errorMessage.set('');
        this.successMessage.set('');
        this.editingAccount.set(account);

        this.editAccountForm.reset({
            name: account.name,
            cashFlowCategory: account.cashFlowCategory,
            isCashOrCashEquivalent: account.isCashOrCashEquivalent,
            isPostingAllowed: account.isPostingAllowed,
            isActive: account.isActive
        });

        this.showEditAccountForm.set(true);
        this.loadingEditAccount.set(true);

        this.chartService.getAccount(account.id).subscribe({
            next: details => {
                this.editingAccount.set(details);
                this.editAccountForm.reset({
                    name: details.name,
                    cashFlowCategory: details.cashFlowCategory,
                    isCashOrCashEquivalent: details.isCashOrCashEquivalent,
                    isPostingAllowed: details.isPostingAllowed,
                    isActive: details.isActive
                });
                this.loadingEditAccount.set(false);
            },
            error: error => {
                this.loadingEditAccount.set(false);
                this.showEditAccountForm.set(false);
                this.editingAccount.set(null);
                this.errorMessage.set(
                    error?.error?.detail ||
                    error?.error?.message ||
                    'Unable to load account details.'
                );
            }
        });
    }

    closeEditAccountForm(): void {
        this.showEditAccountForm.set(false);
        this.editingAccount.set(null);
        this.loadingEditAccount.set(false);
        this.editAccountForm.reset({
            name: '',
            cashFlowCategory: 4,
            isCashOrCashEquivalent: false,
            isPostingAllowed: true,
            isActive: true
        });
    }

    updateAccount(): void {
        const account = this.editingAccount();

        if (
            !account ||
            this.editAccountForm.invalid ||
            this.saving() ||
            this.loadingEditAccount()
        ) {
            this.editAccountForm.markAllAsTouched();
            return;
        }

        const request: UpdateAccountRequest = {
            name: this.editAccountForm.controls.name.value.trim(),
            cashFlowCategory: Number(
                this.editAccountForm.controls.cashFlowCategory.value
            ),
            isCashOrCashEquivalent:
                this.editAccountForm.controls.isCashOrCashEquivalent.value,
            isPostingAllowed:
                this.editAccountForm.controls.isPostingAllowed.value,
            isActive: this.editAccountForm.controls.isActive.value
        };

        this.saving.set(true);
        this.errorMessage.set('');

        this.chartService.updateAccount(account.id, request).subscribe({
            next: updatedAccount => {
                this.accounts.update(accounts =>
                    accounts.map(item =>
                        item.id === updatedAccount.id ? updatedAccount : item
                    )
                );

                this.saving.set(false);
                this.closeEditAccountForm();

                this.successMessage.set(
                    `Account "${updatedAccount.code} - ${updatedAccount.name}" was updated successfully.`
                );
            },
            error: error => {
                this.saving.set(false);
                this.errorMessage.set(
                    error?.error?.detail ||
                    error?.error?.message ||
                    error?.error ||
                    'Unable to update the account.'
                );
            }
        });
    }

    openAccountDetails(account: ChartAccount): void {
        if (this.loadingViewAccount()) {
            return;
        }

        this.closeEditAccountForm();
        this.errorMessage.set('');
        this.successMessage.set('');
        this.viewingAccount.set(null);
        this.showAccountDetails.set(true);
        this.showMoveAccountForm.set(false);
        this.loadingViewAccount.set(true);

        this.chartService.getAccount(account.id).subscribe({
            next: details => {
                this.viewingAccount.set(details);
                this.loadingViewAccount.set(false);
            },
            error: error => {
                this.loadingViewAccount.set(false);
                this.showAccountDetails.set(false);
                this.errorMessage.set(
                    error?.error?.detail ||
                    error?.error?.message ||
                    'Unable to load account details.'
                );
            }
        });
    }

    closeAccountDetails(): void {
        this.showAccountDetails.set(false);
        this.showMoveAccountForm.set(false);
        this.viewingAccount.set(null);
        this.loadingViewAccount.set(false);
        this.moveAccountForm.reset({ parentAccountId: '' });
    }

    openMoveAccountForm(): void {
        const account = this.viewingAccount();

        if (!account || this.saving() || this.loadingHierarchy()) {
            return;
        }

        this.moveAccountForm.reset({
            parentAccountId: account.parentAccountId ?? ''
        });

        this.errorMessage.set('');
        this.successMessage.set('');
        this.showMoveAccountForm.set(true);
    }

    cancelMoveAccount(): void {
        this.showMoveAccountForm.set(false);
        this.moveAccountForm.reset({ parentAccountId: '' });
    }

    moveAccount(): void {
        const account = this.viewingAccount();

        if (!account || this.moveAccountForm.invalid || this.saving()) {
            this.moveAccountForm.markAllAsTouched();
            return;
        }

        const selectedParentId =
            this.moveAccountForm.controls.parentAccountId.value || null;

        if (selectedParentId === account.parentAccountId) {
            this.errorMessage.set(
                'Select a different parent account to change the hierarchy.'
            );
            return;
        }

        if (
            selectedParentId &&
            !this.availableParentAccounts().some(
                item => item.id === selectedParentId
            )
        ) {
            this.errorMessage.set(
                'The selected parent account is not valid for this move.'
            );
            return;
        }

        this.saving.set(true);
        this.loadingHierarchy.set(true);
        this.errorMessage.set('');

        this.chartService.moveAccount(account.id, {
            parentAccountId: selectedParentId
        }).subscribe({
            next: updatedAccount => {
                const chartId = this.chart()?.id;

                if (!chartId) {
                    this.saving.set(false);
                    this.loadingHierarchy.set(false);
                    this.errorMessage.set(
                        'The chart could not be identified. Reload the chart to see the updated hierarchy.'
                    );
                    return;
                }

                this.chartService.getAccounts(chartId).subscribe({
                    next: accounts => {
                        this.accounts.set(accounts);
                        this.initializeAccountExpansion(accounts);

                        const refreshedAccount =
                            accounts.find(item => item.id === updatedAccount.id)
                            ?? updatedAccount;

                        this.viewingAccount.set(refreshedAccount);
                        this.saving.set(false);
                        this.loadingHierarchy.set(false);
                        this.showMoveAccountForm.set(false);
                        this.moveAccountForm.reset({ parentAccountId: '' });

                        this.successMessage.set(
                            `Account "${refreshedAccount.code} - ${refreshedAccount.name}" was moved successfully. Its descendant levels have been updated.`
                        );
                    },
                    error: error => {
                        this.saving.set(false);
                        this.loadingHierarchy.set(false);
                        this.errorMessage.set(
                            error?.error?.detail ||
                            error?.error?.message ||
                            'The account was moved, but the refreshed hierarchy could not be loaded. Refresh the chart to see the latest structure.'
                        );
                    }
                });
            },
            error: error => {
                this.saving.set(false);
                this.loadingHierarchy.set(false);
                this.errorMessage.set(
                    error?.error?.detail ||
                    error?.error?.message ||
                    'Unable to move the account.'
                );
            }
        });
    }

    private getDescendantIds(accountId: string): Set<string> {
        const descendants = new Set<string>();
        const queue = [accountId];

        while (queue.length > 0) {
            const parentId = queue.shift()!;

            for (const account of this.accounts()) {
                if (
                    account.parentAccountId === parentId &&
                    !descendants.has(account.id)
                ) {
                    descendants.add(account.id);
                    queue.push(account.id);
                }
            }
        }

        return descendants;
    }

    getParentAccountName(account: ChartAccount): string {
        if (!account.parentAccountId) {
            return 'Root account';
        }

        const parent = this.accounts().find(
            item => item.id === account.parentAccountId
        );

        return parent
            ? `${parent.code} - ${parent.name}`
            : 'Parent account not found in this chart';
    }

    getAccountHierarchyPath(account: ChartAccount): ChartAccount[] {
        const accountById = new Map(
            this.accounts().map(item => [item.id, item])
        );

        const path: ChartAccount[] = [];
        const visited = new Set<string>();
        let current: ChartAccount | undefined = account;

        while (current && !visited.has(current.id)) {
            visited.add(current.id);
            path.unshift(current);

            if (!current.parentAccountId) {
                break;
            }

            current = accountById.get(current.parentAccountId);
        }

        return path;
    }

    getCashFlowCategoryName(category: number): string {
        const names: Record<number, string> = {
            1: 'Operating',
            2: 'Investing',
            3: 'Financing',
            4: 'Excluded'
        };

        return names[category] ?? 'Unknown';
    }

    getAccountTypeName(type: number): string {
        const names: Record<number, string> = {
            1: 'Asset',
            2: 'Liability',
            3: 'Equity',
            4: 'Revenue',
            5: 'Expense'
        };

        return names[type] ?? 'Unknown';
    }

    getAccountCategoryName(category: number): string {
        const names: Record<number, string> = {
            1: 'Current Asset',
            2: 'Non-current Asset',
            3: 'Current Liability',
            4: 'Non-current Liability',
            5: 'Equity',
            6: 'Operating Revenue',
            7: 'Non-operating Revenue',
            8: 'Cost of Sales',
            9: 'Operating Expense',
            10: 'Non-operating Expense'
        };

        return names[category] ?? 'Unknown';
    }

    exportAccountHierarchy(): void {
        const accounts = this.accounts();

        if (accounts.length === 0) {
            return;
        }

        const escapeCsv = (value: string | number | boolean | null): string => {
            const text = String(value ?? '');
            return `"${text.replace(/"/g, '""')}"`;
        };

        const accountById = new Map(
            accounts.map(account => [account.id, account])
        );

        const rows = [
            [
                'Account Code',
                'Account Name',
                'Parent Account Code',
                'Account Type',
                'Account Category',
                'Hierarchy Level',
                'Posting Allowed',
                'Active'
            ],
            ...[...accounts]
                .sort((a, b) =>
                    a.code.localeCompare(b.code, undefined, { numeric: true })
                )
                .map(account => [
                    account.code,
                    account.name,
                    account.parentAccountId
                        ? accountById.get(account.parentAccountId)?.code ?? ''
                        : '',
                    account.accountType,
                    account.accountCategory,
                    account.level,
                    account.isPostingAllowed,
                    account.isActive
                ])
        ];

        const csv = '\uFEFF' + rows
            .map(row => row.map(escapeCsv).join(','))
            .join('\r\n');

        const blob = new Blob([csv], {
            type: 'text/csv;charset=utf-8;'
        });

        const url = URL.createObjectURL(blob);
        const link = document.createElement('a');

        link.href = url;
        link.download = 'chart-of-accounts-hierarchy.csv';
        link.click();

        URL.revokeObjectURL(url);
    }

    validateAccountHierarchy(): string[] {
        const accounts = this.accounts();
        const errors: string[] = [];

        const accountById = new Map(
            accounts.map(account => [account.id, account])
        );

        const codes = new Set<string>();

        for (const account of accounts) {
            const normalizedCode = account.code.trim().toLowerCase();

            if (codes.has(normalizedCode)) {
                errors.push(`Duplicate account code: ${account.code}`);
            }

            codes.add(normalizedCode);

            if (account.parentAccountId === account.id) {
                errors.push(`Account ${account.code} cannot be its own parent.`);
            }

            if (
                account.parentAccountId &&
                !accountById.has(account.parentAccountId)
            ) {
                errors.push(`Parent account missing for ${account.code}.`);
            }

            if (
                account.parentAccountId &&
                accountById.has(account.parentAccountId)
            ) {
                const parent = accountById.get(account.parentAccountId)!;

                if (parent.accountType !== account.accountType) {
                    errors.push(
                        `Account ${account.code} has a different account type from its parent.`
                    );
                }
            }

            const visited = new Set<string>();
            let current: ChartAccount | undefined = account;

            while (current?.parentAccountId) {
                if (visited.has(current.id)) {
                    errors.push(`Circular hierarchy detected at ${account.code}.`);
                    break;
                }

                visited.add(current.id);
                current = accountById.get(current.parentAccountId);
            }
        }

        return [...new Set(errors)];
    }

    readonly hierarchyValidationErrors = computed(() =>
        this.validateAccountHierarchy()
    );

    readonly isHierarchyValid = computed(() =>
        this.hierarchyValidationErrors().length === 0
    );

    readonly accountTypeSummary = computed(() => {
        const accounts = this.accounts();

        const types = [
            { value: 1, label: 'Assets' },
            { value: 2, label: 'Liabilities' },
            { value: 3, label: 'Equity' },
            { value: 4, label: 'Revenue' },
            { value: 5, label: 'Expenses' }
        ];

        return types.map(type => ({
            ...type,
            count: accounts.filter(
                account => account.accountType === type.value
            ).length
        }));
    });

    readonly activeFilterCount = computed(() => {
        let count = 0;

        if (this.accountSearch().trim()) count++;
        if (this.accountTypeFilter()) count++;
        if (this.postingFilter()) count++;
        if (this.hierarchyLevelFilter()) count++;

        return count;
    });

    highlightSearchText(value: string): string {
        const search = this.accountSearch().trim();

        if (!search) {
            return value;
        }

        const escapedSearch = search.replace(
            /[.*+?^${}()|[\]\\]/g,
            '\\$&'
        );

        return value.replace(
            new RegExp(`(${escapedSearch})`, 'gi'),
            '<mark>$1</mark>'
        );
    }

    readonly accountSearchSuggestions = computed(() => {
        const search = this.accountSearch().trim().toLowerCase();

        if (search.length < 2) {
            return [];
        }

        return this.accounts()
            .filter(account =>
                account.code.toLowerCase().includes(search) ||
                account.name.toLowerCase().includes(search)
            )
            .slice(0, 8);
    });

    readonly selectedSuggestionIndex = signal(-1);

    selectSearchSuggestion(index: number): void {
        const suggestions = this.accountSearchSuggestions();

        if (index < 0 || index >= suggestions.length) {
            return;
        }

        this.selectedSuggestionIndex.set(index);
    }

    moveSearchSuggestion(direction: number): void {
        const count = this.accountSearchSuggestions().length;

        if (count === 0) {
            this.selectedSuggestionIndex.set(-1);
            return;
        }

        const current = this.selectedSuggestionIndex();

        this.selectedSuggestionIndex.set(
            current === -1
                ? (direction > 0 ? 0 : count - 1)
                : (current + direction + count) % count
        );
    }

    openSelectedSearchSuggestion(): void {
        const index = this.selectedSuggestionIndex();

        if (index < 0) {
            return;
        }

        const account = this.accountSearchSuggestions()[index];

        if (account) {
            this.openAccountDetails(account);
            this.selectedSuggestionIndex.set(-1);
        }
    }

    readonly accountSearchResultCount = computed(() => {
        const search = this.accountSearch().trim().toLowerCase();

        if (!search) {
            return this.accounts().length;
        }

        return this.accounts().filter(account =>
            account.code.toLowerCase().includes(search) ||
            account.name.toLowerCase().includes(search)
        ).length;
    });

    // Tenant-specific account search history.
    readonly recentAccountSearches = signal<string[]>(
        this.loadRecentAccountSearches()
    );

    private getSearchHistoryStorageKey(): string {
        const tenantId =
            this.authService.getCurrentUser()?.tenantId ?? 'default';

        return `recent-account-searches-${tenantId}`;
    }

    private loadRecentAccountSearches(): string[] {
        try {
            const saved = localStorage.getItem(
                this.getSearchHistoryStorageKey()
            );

            if (!saved) {
                return [];
            }

            const parsed: unknown = JSON.parse(saved);

            if (
                !Array.isArray(parsed) ||
                !parsed.every(item => typeof item === 'string')
            ) {
                return [];
            }

            return parsed.slice(0, 5);
        } catch {
            return [];
        }
    }

    saveAccountSearch(): void {
        const search = this.accountSearch().trim();

        if (search.length < 2) {
            return;
        }

        this.recentAccountSearches.update(searches => {
            const updated = [
                search,
                ...searches.filter(
                    item => item.toLowerCase() !== search.toLowerCase()
                )
            ].slice(0, 5);

            try {
                localStorage.setItem(
                    this.getSearchHistoryStorageKey(),
                    JSON.stringify(updated)
                );
            } catch {
                // Search history remains available for the current page session.
            }

            return updated;
        });
    }

    clearRecentAccountSearches(): void {
        this.recentAccountSearches.set([]);

        try {
            localStorage.removeItem(this.getSearchHistoryStorageKey());
        } catch {
            // The in-memory history is still cleared.
        }
    }

    useRecentAccountSearch(search: string): void {
        this.onAccountSearchChange(search);
    }

    removeRecentAccountSearch(search: string): void {
        this.recentAccountSearches.update(searches => {
            const updated = searches.filter(
                item => item !== search
            );

            try {
                localStorage.setItem(
                    this.getSearchHistoryStorageKey(),
                    JSON.stringify(updated)
                );
            } catch {
                // Keep the in-memory update.
            }

            return updated;
        });
    }
}
