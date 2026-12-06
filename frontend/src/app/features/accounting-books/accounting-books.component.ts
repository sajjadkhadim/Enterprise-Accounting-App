
import { CommonModule } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { Router } from '@angular/router';

import {
  LucideBookOpen,
  LucideRefreshCw,
  LucideArrowLeft,
  LucideCheckCircle,
  LucideAlertCircle
} from '@lucide/angular';

import { CompanyService } from '../companies/company.service';
// import { AccountingBook } from '../../core/models/tenant.models';
import { WorkspaceContextService } from '../../core/services/workspace-context.service';
import { AccountingBook } from '../../core/auth/tenant.models';

@Component({
  selector: 'app-accounting-books',
  standalone: true,
  imports: [
    CommonModule,
    LucideBookOpen,
    LucideRefreshCw,
    LucideArrowLeft,
    LucideCheckCircle,
    LucideAlertCircle
  ],
  templateUrl: './accounting-books.component.html',
  styleUrl: './accounting-books.component.scss'
})
export class AccountingBooksComponent implements OnInit {
  private readonly companyService = inject(CompanyService);
  private readonly workspace = inject(WorkspaceContextService);
  private readonly router = inject(Router);

  readonly books = signal<AccountingBook[]>([]);
  readonly loading = signal(false);
  readonly errorMessage = signal('');

  readonly selectedCompany = this.workspace.selectedCompany;

  ngOnInit(): void {
    this.loadBooks();
  }

  loadBooks(): void {
    const company = this.selectedCompany();

    if (!company) {
      this.errorMessage.set('Please select a company first.');
      return;
    }

    this.loading.set(true);
    this.errorMessage.set('');

    this.companyService.getAccountingBooks(company.id).subscribe({
      next: (books) => {
        this.books.set(books);
        this.loading.set(false);
      },
      error: () => {
        this.errorMessage.set('Unable to load accounting books. Please try again.');
        this.loading.set(false);
      }
    });
  }

  selectBook(book: AccountingBook): void {
    if (!book.isActive) {
      return;
    }

    this.workspace.selectAccountingBook(book);
    this.router.navigate(['/dashboard']);
  }

  goToCompanies(): void {
    this.router.navigate(['/companies']);
  }
}
