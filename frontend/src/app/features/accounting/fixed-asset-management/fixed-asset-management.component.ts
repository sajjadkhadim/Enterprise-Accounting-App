
import { CommonModule } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AccountingDataService } from '../services/accounting-data.service';
import { AuthService } from '../../../core/auth/auth.service';
import { WorkspaceContextService } from '../../../core/services/workspace-context.service';

type AssetStatus = 'Active' | 'Disposed';

interface FixedAsset {
    id: string;
    assetNumber: string;
    name: string;
    category: string;
    description: string;
    purchaseDate: string;
    purchaseCost: number;
    residualValue: number;
    usefulLifeMonths: number;
    paymentAccount: string;
    status: AssetStatus;
    createdAt: string;
    disposalDate?: string;
    disposalProceeds?: number;
    disposalNotes?: string;
    tenantId?: string;
    companyId?: string;
    accountingBookId?: string;
}

interface DepreciationRecord {
    id: string;
    assetId: string;
    period: string;
    amount: number;
    journalEntryId: string;
    createdAt: string;
    tenantId?: string;
    companyId?: string;
    accountingBookId?: string;
}

interface AssetWorkspaceScope {
    tenantId: string;
    companyId: string;
    accountingBookId: string;
}

@Component({
    selector: 'app-fixed-asset-management',
    standalone: true,
    imports: [CommonModule, FormsModule],
    templateUrl: './fixed-asset-management.component.html'
})
export class FixedAssetManagementComponent {
    private readonly assetStorageKey = 'accounting_fixed_assets';
    private readonly depreciationStorageKey =
        'accounting_fixed_asset_depreciation';

    private readonly accounting = inject(AccountingDataService);
    private readonly authService = inject(AuthService);
    private readonly workspaceContext = inject(WorkspaceContextService);

    // These signals retain records from every workspace.
    readonly assets = signal<FixedAsset[]>(this.loadAssets());
    readonly depreciationRecords =
        signal<DepreciationRecord[]>(this.loadDepreciationRecords());

    private getWorkspaceScope(): AssetWorkspaceScope | null {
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
        scope: AssetWorkspaceScope
    ): boolean {
        return (
            record.tenantId === scope.tenantId &&
            record.companyId === scope.companyId &&
            record.accountingBookId === scope.accountingBookId
        );
    }

    private requireWorkspace(): AssetWorkspaceScope | null {
        const scope = this.getWorkspaceScope();

        if (!scope) {
            alert('Select a valid company and accounting book first.');
            return null;
        }

        return scope;
    }

    readonly workspaceAssets = computed(() => {
        const scope = this.getWorkspaceScope();

        if (!scope) {
            return [];
        }

        return this.assets().filter(asset =>
            this.belongsToWorkspace(asset, scope)
        );
    });

    readonly workspaceDepreciationRecords = computed(() => {
        const scope = this.getWorkspaceScope();

        if (!scope) {
            return [];
        }

        return this.depreciationRecords().filter(record =>
            this.belongsToWorkspace(record, scope)
        );
    });

    readonly selectedAssetId = signal('');
    readonly searchTerm = signal('');
    readonly statusFilter = signal('All');
    readonly selectedPeriod = signal(this.currentPeriod());

    readonly assetForm = {
        name: '',
        category: 'Equipment',
        description: '',
        purchaseDate: this.today(),
        purchaseCost: 0,
        residualValue: 0,
        usefulLifeMonths: 60,
        paymentAccount: '1010'
    };

    readonly disposalForm = {
        date: this.today(),
        proceeds: 0,
        notes: ''
    };

    readonly categories = [
        'Buildings',
        'Vehicles',
        'Equipment',
        'Furniture',
        'Computers',
        'Machinery',
        'Other'
    ];

    readonly paymentAccounts = computed(() =>
        this.accounting.accounts().filter(account =>
            ['1001', '1010', '1020'].includes(account.code)
        )
    );

    readonly filteredAssets = computed(() => {
        const search = this.searchTerm().trim().toLowerCase();
        const status = this.statusFilter();

        return this.workspaceAssets().filter(asset => {
            const matchesSearch =
                !search ||
                asset.assetNumber.toLowerCase().includes(search) ||
                asset.name.toLowerCase().includes(search) ||
                asset.category.toLowerCase().includes(search);

            const matchesStatus =
                status === 'All' || asset.status === status;

            return matchesSearch && matchesStatus;
        });
    });

    readonly activeAssets = computed(() =>
        this.workspaceAssets().filter(asset => asset.status === 'Active')
    );

    readonly totalAssetCost = computed(() =>
        this.workspaceAssets().reduce(
            (total, asset) => total + asset.purchaseCost,
            0
        )
    );

    readonly totalAccumulatedDepreciation = computed(() =>
        this.workspaceAssets().reduce(
            (total, asset) => total + this.getAccumulatedDepreciation(asset.id),
            0
        )
    );

    readonly totalNetBookValue = computed(() =>
        this.workspaceAssets().reduce(
            (total, asset) => total + this.getNetBookValue(asset),
            0
        )
    );

    readonly selectedAsset = computed(() =>
        this.workspaceAssets().find(
            asset => asset.id === this.selectedAssetId()
        )
    );

    readonly selectedAssetDepreciation = computed(() => {
        const asset = this.selectedAsset();

        if (!asset) {
            return [];
        }

        const periods: {
            period: string;
            amount: number;
            posted: boolean;
        }[] = [];

        const start = new Date(
            `${asset.purchaseDate.slice(0, 7)}-01T00:00:00`
        );

        const totalMonths = Math.min(asset.usefulLifeMonths, 600);

        for (let index = 0; index < totalMonths; index++) {
            const date = new Date(start);
            date.setMonth(start.getMonth() + index);

            const period = this.formatPeriod(date);
            const posted = this.workspaceDepreciationRecords().some(
                record =>
                    record.assetId === asset.id &&
                    record.period === period
            );

            periods.push({
                period,
                amount: this.getDepreciationForPeriod(asset, period),
                posted
            });
        }

        return periods;
    });

    readonly selectedPeriodDepreciation = computed(() => {
        const period = this.selectedPeriod();

        return this.activeAssets().reduce((total, asset) => {
            return total + this.getDepreciationForPeriod(asset, period);
        }, 0);
    });

    readonly selectedPeriodPosted = computed(() =>
        this.workspaceDepreciationRecords()
            .filter(record => record.period === this.selectedPeriod())
            .reduce((total, record) => total + record.amount, 0)
    );

    readonly disposalPreview = computed(() => {
        const asset = this.selectedAsset();

        if (!asset) {
            return null;
        }

        const netBookValue = this.getNetBookValue(asset);
        const proceeds = Number(this.disposalForm.proceeds) || 0;

        return {
            netBookValue,
            proceeds,
            gain: Math.max(0, proceeds - netBookValue),
            loss: Math.max(0, netBookValue - proceeds)
        };
    });

    private today(): string {
        return new Date().toISOString().slice(0, 10);
    }

    private currentPeriod(): string {
        return this.today().slice(0, 7);
    }

    private formatPeriod(date: Date): string {
        return `${date.getFullYear()}-${String(
            date.getMonth() + 1
        ).padStart(2, '0')}`;
    }

    private loadAssets(): FixedAsset[] {
        try {
            const stored = localStorage.getItem(this.assetStorageKey);
            return stored ? JSON.parse(stored) as FixedAsset[] : [];
        } catch {
            return [];
        }
    }

    private loadDepreciationRecords(): DepreciationRecord[] {
        try {
            const stored = localStorage.getItem(
                this.depreciationStorageKey
            );

            return stored
                ? JSON.parse(stored) as DepreciationRecord[]
                : [];
        } catch {
            return [];
        }
    }

    private persistAssets(): void {
        localStorage.setItem(
            this.assetStorageKey,
            JSON.stringify(this.assets())
        );
    }

    private persistDepreciation(): void {
        localStorage.setItem(
            this.depreciationStorageKey,
            JSON.stringify(this.depreciationRecords())
        );
    }

    private money(value: number): number {
        return Math.round((value + Number.EPSILON) * 100) / 100;
    }

    private nextAssetNumber(): string {
        const highest = this.workspaceAssets().reduce((max, asset) => {
            const number = Number(asset.assetNumber.replace('FA-', ''));
            return Number.isFinite(number) ? Math.max(max, number) : max;
        }, 0);

        return `FA-${String(highest + 1).padStart(5, '0')}`;
    }

    addAsset(): void {
        const scope = this.requireWorkspace();

        if (!scope) {
            return;
        }

        const name = this.assetForm.name.trim();
        const cost = Number(this.assetForm.purchaseCost);
        const residual = Number(this.assetForm.residualValue);
        const life = Number(this.assetForm.usefulLifeMonths);

        if (!name || !this.assetForm.purchaseDate) {
            alert('Enter the asset name and purchase date.');
            return;
        }

        if (
            !Number.isFinite(cost) ||
            cost <= 0 ||
            !Number.isFinite(residual) ||
            residual < 0 ||
            residual >= cost
        ) {
            alert('Enter a valid cost and a residual value below the cost.');
            return;
        }

        if (!Number.isInteger(life) || life <= 0 || life > 600) {
            alert('Useful life must be between 1 and 600 months.');
            return;
        }

        if (this.assetForm.purchaseDate > this.today()) {
            alert('Purchase date cannot be in the future.');
            return;
        }

        const paymentAccount = this.accounting.getAccount(
            this.assetForm.paymentAccount
        );

        if (!paymentAccount) {
            alert('The selected payment account does not exist.');
            return;
        }

        if (
            !this.accounting.getAccount('1501') ||
            !this.accounting.getAccount('1591') ||
            !this.accounting.getAccount('5101')
        ) {
            alert('Required fixed asset accounts are missing.');
            return;
        }

        const id = crypto.randomUUID();
        const assetNumber = this.nextAssetNumber();

        try {
            const journal = this.accounting.saveEntry({
                date: this.assetForm.purchaseDate,
                reference: `FA-PUR-${assetNumber}`,
                description: `Acquisition of ${name}`,
                status: 'Posted',
                lines: [
                    {
                        accountCode: '1501',
                        description: `Capitalise asset ${assetNumber}`,
                        debit: this.money(cost),
                        credit: 0
                    },
                    {
                        accountCode: paymentAccount.code,
                        description: `Payment for asset ${assetNumber}`,
                        debit: 0,
                        credit: this.money(cost)
                    }
                ]
            });

            const asset: FixedAsset = {
                id,
                assetNumber,
                name,
                category: this.assetForm.category,
                description: this.assetForm.description.trim(),
                purchaseDate: this.assetForm.purchaseDate,
                purchaseCost: this.money(cost),
                residualValue: this.money(residual),
                usefulLifeMonths: life,
                paymentAccount: paymentAccount.code,
                status: 'Active',
                createdAt: new Date().toISOString(),
                ...scope
            };

            this.assets.update(items => [asset, ...items]);

            try {
                this.persistAssets();
            } catch (error) {
                this.assets.update(items =>
                    items.filter(item => item.id !== id)
                );
                throw error;
            }

            this.resetAssetForm();
            alert(
                `Asset ${assetNumber} saved and acquisition journal ${journal.id} posted.`
            );
        } catch (error) {
            console.error(error);
            alert(
                'Unable to save the asset. Check local storage and accounting data. If the journal was already posted, verify it before retrying.'
            );
        }
    }

    private resetAssetForm(): void {
        this.assetForm.name = '';
        this.assetForm.category = 'Equipment';
        this.assetForm.description = '';
        this.assetForm.purchaseDate = this.today();
        this.assetForm.purchaseCost = 0;
        this.assetForm.residualValue = 0;
        this.assetForm.usefulLifeMonths = 60;
        this.assetForm.paymentAccount = '1010';
    }

    getAccumulatedDepreciation(assetId: string): number {
        return this.money(
            this.workspaceDepreciationRecords()
                .filter(record => record.assetId === assetId)
                .reduce((total, record) => total + record.amount, 0)
        );
    }

    getNetBookValue(asset: FixedAsset): number {
        return Math.max(
            asset.residualValue,
            this.money(
                asset.purchaseCost -
                this.getAccumulatedDepreciation(asset.id)
            )
        );
    }

    getMonthlyDepreciation(asset: FixedAsset): number {
        return this.money(
            (asset.purchaseCost - asset.residualValue) /
            asset.usefulLifeMonths
        );
    }

    private getDepreciationForPeriod(
        asset: FixedAsset,
        period: string
    ): number {
        const records = this.workspaceDepreciationRecords();

        if (
            asset.status !== 'Active' ||
            period < asset.purchaseDate.slice(0, 7) ||
            records.some(
                record =>
                    record.assetId === asset.id &&
                    record.period === period
            )
        ) {
            return 0;
        }

        const alreadyPosted = records
            .filter(record => record.assetId === asset.id)
            .reduce((total, record) => total + record.amount, 0);

        const remaining = Math.max(
            0,
            asset.purchaseCost - asset.residualValue - alreadyPosted
        );

        return this.money(
            Math.min(this.getMonthlyDepreciation(asset), remaining)
        );
    }

    postMonthlyDepreciation(): void {
        const scope = this.requireWorkspace();

        if (!scope) {
            return;
        }

        const period = this.selectedPeriod();

        if (period > this.currentPeriod()) {
            alert('You cannot post depreciation for a future period.');
            return;
        }

        if (!/^\d{4}-(0[1-9]|1[0-2])$/.test(period)) {
            alert('Select a valid depreciation period.');
            return;
        }

        if (
            !this.accounting.getAccount('5101') ||
            !this.accounting.getAccount('1591')
        ) {
            alert('Depreciation accounts 5101 and 1591 are required.');
            return;
        }

        const eligible = this.activeAssets()
            .map(asset => ({
                asset,
                amount: this.getDepreciationForPeriod(asset, period)
            }))
            .filter(item => item.amount > 0);

        if (!eligible.length) {
            alert('There is no unposted depreciation for this period.');
            return;
        }

        const lines = eligible.flatMap(({ asset, amount }) => [
            {
                accountCode: '5101',
                description: `Depreciation - ${asset.assetNumber}`,
                debit: amount,
                credit: 0
            },
            {
                accountCode: '1591',
                description: `Accumulated depreciation - ${asset.assetNumber}`,
                debit: 0,
                credit: amount
            }
        ]);

        const total = this.money(
            eligible.reduce((sum, item) => sum + item.amount, 0)
        );

        const previousRecords = this.depreciationRecords();

        try {
            const journal = this.accounting.saveEntry({
                date: new Date(
                    Number(period.slice(0, 4)),
                    Number(period.slice(5, 7)),
                    0
                ).toISOString().slice(0, 10),
                reference: `FA-DEP-${period}`,
                description: `Fixed asset depreciation for ${period}`,
                status: 'Posted',
                lines
            });

            const records: DepreciationRecord[] = eligible.map(
                ({ asset, amount }) => ({
                    id: crypto.randomUUID(),
                    assetId: asset.id,
                    period,
                    amount,
                    journalEntryId: journal.id,
                    createdAt: new Date().toISOString(),
                    ...scope
                })
            );

            this.depreciationRecords.update(items => [
                ...items,
                ...records
            ]);

            try {
                this.persistDepreciation();
            } catch (error) {
                this.depreciationRecords.set(previousRecords);
                throw error;
            }

            alert(
                `Depreciation of ${total.toFixed(2)} posted for ${period}. Journal: ${journal.id}`
            );
        } catch (error) {
            console.error(error);
            alert(
                'Unable to post depreciation. Check accounting data and local storage. If the journal was already posted, verify it before retrying.'
            );
        }
    }

    selectAsset(assetId: string): void {
        this.selectedAssetId.set(assetId);
        this.disposalForm.date = this.today();
        this.disposalForm.proceeds = 0;
        this.disposalForm.notes = '';
    }

    disposeAsset(): void {
        const scope = this.requireWorkspace();

        if (!scope) {
            return;
        }

        const asset = this.selectedAsset();

        if (!asset || asset.status !== 'Active') {
            alert('Select an active asset to dispose.');
            return;
        }

        const proceeds = Number(this.disposalForm.proceeds);
        const date = this.disposalForm.date;

        if (
            !Number.isFinite(proceeds) ||
            proceeds < 0 ||
            !date ||
            date > this.today() ||
            date < asset.purchaseDate
        ) {
            alert('Enter a valid disposal date and proceeds amount.');
            return;
        }

        const updatedAssets = this.assets().map(item =>
            item.id === asset.id &&
            this.belongsToWorkspace(item, scope)
                ? {
                    ...item,
                    status: 'Disposed' as const,
                    disposalDate: date,
                    disposalProceeds: this.money(proceeds),
                    disposalNotes: this.disposalForm.notes.trim()
                }
                : item
        );

        const previousAssets = this.assets();
        this.assets.set(updatedAssets);

        try {
            this.persistAssets();
            alert(
                'Asset marked as disposed. Review the disposal gain/loss calculation before recording the disposal journal.'
            );
        } catch (error) {
            this.assets.set(previousAssets);
            console.error(error);
            alert('Unable to save the disposal.');
        }
    }

    exportCsv(): void {
        const headers = [
            'Asset Number',
            'Name',
            'Category',
            'Purchase Date',
            'Cost',
            'Residual Value',
            'Useful Life (Months)',
            'Accumulated Depreciation',
            'Net Book Value',
            'Status',
            'Disposal Date',
            'Disposal Proceeds'
        ];

        const rows = this.workspaceAssets().map(asset => [
            asset.assetNumber,
            asset.name,
            asset.category,
            asset.purchaseDate,
            asset.purchaseCost,
            asset.residualValue,
            asset.usefulLifeMonths,
            this.getAccumulatedDepreciation(asset.id),
            this.getNetBookValue(asset),
            asset.status,
            asset.disposalDate ?? '',
            asset.disposalProceeds ?? ''
        ]);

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
        link.download = 'fixed-assets.csv';
        link.click();
        URL.revokeObjectURL(url);
    }

    updateSearch(value: string): void {
        this.searchTerm.set(value);
    }

    updateStatusFilter(value: string): void {
        this.statusFilter.set(value);
    }

    updateSelectedPeriod(value: string): void {
        this.selectedPeriod.set(value);
    }
}
