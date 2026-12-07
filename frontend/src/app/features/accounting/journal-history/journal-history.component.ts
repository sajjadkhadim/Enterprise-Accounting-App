
import { CommonModule } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';

import {
  AccountingDataService,
  JournalEntry,
  JournalStatus
} from '../services/accounting-data.service';

@Component({
  selector: 'app-journal-history',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './journal-history.component.html'
})
export class JournalHistoryComponent {
  private accountingService = inject(AccountingDataService);

  searchTerm = signal('');
  selectedStatus = signal<'All' | JournalStatus>('All');
  selectedEntry = signal<JournalEntry | null>(null);

  entries = computed(() =>
    [...this.accountingService.journalEntries()].sort(
      (a, b) =>
        new Date(b.date).getTime() - new Date(a.date).getTime()
    )
  );

  filteredEntries = computed(() => {
    const search = this.searchTerm().trim().toLowerCase();
    const status = this.selectedStatus();

    return this.entries().filter(entry => {
      const matchesSearch =
        !search ||
        entry.reference.toLowerCase().includes(search) ||
        entry.description.toLowerCase().includes(search);

      const matchesStatus =
        status === 'All' || entry.status === status;

      return matchesSearch && matchesStatus;
    });
  });

  totalEntries = computed(() => this.filteredEntries().length);

  postedEntries = computed(() =>
    this.filteredEntries().filter(entry => entry.status === 'Posted').length
  );

  draftEntries = computed(() =>
    this.filteredEntries().filter(entry => entry.status === 'Draft').length
  );

  totalDebit = computed(() =>
    this.filteredEntries().reduce(
      (total, entry) =>
        total + entry.lines.reduce(
          (sum, line) => sum + Number(line.debit || 0),
          0
        ),
      0
    )
  );

  totalCredit = computed(() =>
    this.filteredEntries().reduce(
      (total, entry) =>
        total + entry.lines.reduce(
          (sum, line) => sum + Number(line.credit || 0),
          0
        ),
      0
    )
  );

  entryDebit(entry: JournalEntry): number {
    return entry.lines.reduce(
      (total, line) => total + Number(line.debit || 0),
      0
    );
  }

  entryCredit(entry: JournalEntry): number {
    return entry.lines.reduce(
      (total, line) => total + Number(line.credit || 0),
      0
    );
  }

  selectEntry(entry: JournalEntry): void {
    this.selectedEntry.set(entry);
  }

  closeDetails(): void {
    this.selectedEntry.set(null);
  }

  updateSearch(value: string): void {
    this.searchTerm.set(value);
  }

  updateStatus(value: 'All' | JournalStatus): void {
    this.selectedStatus.set(value);
  }

  clearFilters(): void {
    this.searchTerm.set('');
    this.selectedStatus.set('All');
  }

  trackEntry(_: number, entry: JournalEntry): string {
    return entry.id;
  }
}
