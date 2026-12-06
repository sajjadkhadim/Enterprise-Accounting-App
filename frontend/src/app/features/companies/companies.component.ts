
import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import {
    LucideBuilding2,
    LucideRefreshCw,
    LucideArrowRight
} from '@lucide/angular';

import { Company } from '../../core/auth/tenant.models';
import { WorkspaceContextService } from '../../core/services/workspace-context.service';
import { CompanyService } from './company.service';

@Component({
    selector: 'app-companies',
    standalone: true,
    imports: [
        CommonModule,
        LucideBuilding2,
        LucideRefreshCw,
        LucideArrowRight
    ],
    templateUrl: './companies.component.html',
    styleUrl: './companies.component.scss'
})
export class CompaniesComponent implements OnInit {
    private readonly companyService = inject(CompanyService);
    private readonly workspace = inject(WorkspaceContextService);
    private readonly router = inject(Router);

    readonly companies = signal<Company[]>([]);
    readonly loading = signal(false);
    readonly errorMessage = signal('');

    ngOnInit(): void {
        this.loadCompanies();
    }

    loadCompanies(): void {
        this.loading.set(true);
        this.errorMessage.set('');

        this.companyService.getCompanies().subscribe({
            next: companies => {
                this.companies.set(companies);
                this.loading.set(false);
            },
            error: error => {
                this.errorMessage.set(
                    error.userMessage || 'Unable to load companies.'
                );
                this.loading.set(false);
            }
        });
    }

    selectCompany(company: Company): void {
        if (!company.isActive) {
            return;
        }

        this.workspace.selectCompany(company);
        this.router.navigate(['/accounting-books']);
    }
}
