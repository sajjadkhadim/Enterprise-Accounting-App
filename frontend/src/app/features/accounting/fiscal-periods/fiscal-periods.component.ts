
import { CommonModule } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import {
    AccountingDataService,
    FiscalPeriod,
    FiscalPeriodStatus
} from '../services/accounting-data.service';
import { AuthService } from '../../../core/auth/auth.service';
import { WorkspaceContextService } from '../../../core/services/workspace-context.service';

type PeriodFrequency = 'Monthly' | 'Quarterly';

@Component({
    selector: 'app-fiscal-periods',
    standalone: true,
    imports: [CommonModule, FormsModule],
    templateUrl: './fiscal-periods.component.html'
})
export class FiscalPeriodsComponent {
    private readonly accountingService =
        inject(AccountingDataService);

    private readonly authService = inject(AuthService);
    private readonly workspaceContext = inject(WorkspaceContextService);

    readonly periods = this.accountingService.fiscalPeriods;

    fiscalYear = signal(String(new Date().getFullYear()));
    fiscalYearName = signal(`FY ${new Date().getFullYear()}`);
    startDate = signal(`${new Date().getFullYear()}-01-01`);
    endDate = signal(`${new Date().getFullYear()}-12-31`);
    frequency = signal<PeriodFrequency>('Monthly');

    statusFilter = signal('All');
    yearFilter = signal('All');

    message = signal('');
    errorMessage = signal('');

    readonly filteredPeriods = computed(() => {
        return [...this.periods()]
            .filter(period =>
                this.statusFilter() === 'All' ||
                period.status === this.statusFilter()
            )
            .filter(period =>
                this.yearFilter() === 'All' ||
                period.fiscalYear === this.yearFilter()
            )
            .sort((a, b) =>
                a.startDate.localeCompare(b.startDate)
            );
    });

    readonly fiscalYears = computed(() =>
        [...new Set(this.periods().map(period => period.fiscalYear))]
            .sort((a, b) => b.localeCompare(a))
    );

    readonly totalPeriods = computed(() => this.periods().length);

    readonly openPeriods = computed(() =>
        this.periods().filter(period => period.status === 'Open').length
    );

    readonly closedPeriods = computed(() =>
        this.periods().filter(period => period.status === 'Closed').length
    );

    readonly lockedPeriods = computed(() =>
        this.periods().filter(period => period.status === 'Locked').length
    );

    readonly currentPeriod = computed(() => {
        const today = new Date().toISOString().slice(0, 10);

        return this.periods().find(period =>
            period.startDate <= today &&
            period.endDate >= today
        ) ?? null;
    });

    generatePeriods(): void {
        this.message.set('');
        this.errorMessage.set('');

        const yearName = this.fiscalYearName().trim();
        const start = this.startDate();
        const end = this.endDate();

        if (!yearName || !this.isValidDate(start) || !this.isValidDate(end)) {
            this.errorMessage.set('Enter a valid fiscal year name and date range.');
            return;
        }

        if (start > end) {
            this.errorMessage.set('The end date must be after the start date.');
            return;
        }

        const generated: Omit<FiscalPeriod, 'id' | 'createdAt'>[] = [];

        let cursor = this.parseDate(start);
        const finalDate = this.parseDate(end);

        let index = 1;

        while (cursor <= finalDate) {
            const periodStart = new Date(cursor);
            const periodEnd = new Date(cursor);

            if (this.frequency() === 'Monthly') {
                periodEnd.setUTCMonth(periodEnd.getUTCMonth() + 1);
                periodEnd.setUTCDate(0);
            } else {
                periodEnd.setUTCMonth(periodEnd.getUTCMonth() + 3);
                periodEnd.setUTCDate(0);
            }

            if (periodEnd > finalDate) {
                periodEnd.setTime(finalDate.getTime());
            }

            const startText = this.formatDate(periodStart);
            const endText = this.formatDate(periodEnd);

            const user = this.authService.user();
            const company = this.workspaceContext.selectedCompany();
            const book = this.workspaceContext.selectedAccountingBook();

            if (!user?.tenantId) {
                throw new Error('No authenticated tenant was found.');
            }

            if (!company) {
                throw new Error('Please select a company first.');
            }

            if (!book) {
                throw new Error('Please select an accounting book first.');
            }

            if (book.companyId !== company.id) {
                throw new Error(
                    'The selected accounting book does not belong to the selected company.'
                );
            }

            const tenantId = String(user.tenantId);
            const companyId = String(company.id);
            const accountingBookId = String(book.id);

            generated.push({
                tenantId,
                companyId,
                accountingBookId,
                fiscalYear: yearName,
                name: this.frequency() === 'Monthly'
                    ? `Period ${index} - ${this.monthName(periodStart)}`
                    : `Period ${index} - Q${index}`,
                startDate: startText,
                endDate: endText,
                status: 'Open'
            });

            cursor = new Date(periodEnd);
            cursor.setUTCDate(cursor.getUTCDate() + 1);
            index++;
        }

        try {
            this.accountingService.createFiscalPeriods(generated);
            this.message.set(`${generated.length} fiscal periods created successfully.`);
            this.yearFilter.set(yearName);
        } catch (error) {
            this.errorMessage.set(
                error instanceof Error
                    ? error.message
                    : 'Unable to create fiscal periods.'
            );
        }
    }

    changeStatus(
        period: FiscalPeriod,
        status: FiscalPeriodStatus
    ): void {
        this.message.set('');
        this.errorMessage.set('');

        try {
            const updated =
                this.accountingService.updateFiscalPeriodStatus(
                    period.id,
                    status
                );

            if (updated) {
                this.message.set(
                    `${period.name} is now ${status}.`
                );
            }
        } catch (error) {
            this.errorMessage.set(
                error instanceof Error
                    ? error.message
                    : 'Unable to update fiscal period.'
            );
        }
    }

    updateFrequency(value: PeriodFrequency): void {
        this.frequency.set(value);
    }

    updateStatusFilter(value: string): void {
        this.statusFilter.set(value);
    }

    updateYearFilter(value: string): void {
        this.yearFilter.set(value);
    }

    updateFiscalYear(value: string): void {
        this.fiscalYear.set(value);
    }

    updateFiscalYearName(value: string): void {
        this.fiscalYearName.set(value);
    }

    updateStartDate(value: string): void {
        this.startDate.set(value);
    }

    updateEndDate(value: string): void {
        this.endDate.set(value);
    }


    statusClass(status: FiscalPeriodStatus): string {
        switch (status) {
            case 'Future':
                return 'bg-blue-100 text-blue-700';

            case 'Open':
                return 'bg-green-100 text-green-700';

            case 'Closed':
                return 'bg-orange-100 text-orange-700';

            case 'Locked':
                return 'bg-red-100 text-red-700';

            default:
                return 'bg-gray-100 text-gray-700';
        }
    }


    private parseDate(value: string): Date {
        return new Date(`${value}T00:00:00Z`);
    }

    private formatDate(value: Date): string {
        return value.toISOString().slice(0, 10);
    }

    private monthName(value: Date): string {
        return new Intl.DateTimeFormat('en', {
            month: 'long',
            timeZone: 'UTC'
        }).format(value);
    }

    private isValidDate(value: string): boolean {
        return /^\d{4}-\d{2}-\d{2}$/.test(value) &&
            !Number.isNaN(Date.parse(`${value}T00:00:00Z`)) &&
            this.formatDate(this.parseDate(value)) === value;
    }
}
