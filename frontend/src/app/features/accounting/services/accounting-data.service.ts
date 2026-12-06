
import { Injectable, computed, signal } from '@angular/core';

export type JournalStatus = 'Draft' | 'Posted';

export interface AccountingAccount {
  code: string;
  name: string;
}

export interface JournalLine {
  accountCode: string;
  description: string;
  debit: number;
  credit: number;
}

export interface JournalEntry {
  id: number;
  date: string;
  reference: string;
  description: string;
  status: JournalStatus;
  lines: JournalLine[];
  createdAt: string;
}

@Injectable({
  providedIn: 'root'
})
export class AccountingDataService {

  private readonly storageKey = 'accounting_journal_entries';

  private nextId = 1;

  readonly accounts = signal<AccountingAccount[]>([
    { code: '1001', name: 'Cash' },
    { code: '1101', name: 'Accounts Receivable' },
    { code: '2001', name: 'Accounts Payable' },
    { code: '3001', name: 'Owner Equity' },
    { code: '4001', name: 'Sales Revenue' },
    { code: '5001', name: 'Office Expenses' }
  ]);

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

  constructor() {
    this.updateNextId();
  }

  private loadEntries(): JournalEntry[] {
    try {
      const stored = localStorage.getItem(this.storageKey);

      if (!stored) {
        return [];
      }

      const parsed: unknown = JSON.parse(stored);

      if (!Array.isArray(parsed)) {
        return [];
      }

      return parsed as JournalEntry[];
    } catch (error) {
      console.error('Unable to load journal entries:', error);
      return [];
    }
  }

  private persistEntries(): void {
    try {
      localStorage.setItem(
        this.storageKey,
        JSON.stringify(this.journalEntries())
      );
    } catch (error) {
      console.error('Unable to save journal entries:', error);
      throw new Error('Could not save accounting data to local storage.');
    }
  }

  private updateNextId(): void {
    const highestId = this.journalEntries().reduce(
      (highest, entry) => Math.max(highest, entry.id),
      0
    );

    this.nextId = highestId + 1;
  }

  saveEntry(
    entry: Omit<JournalEntry, 'id' | 'createdAt'>
  ): JournalEntry {

    const savedEntry: JournalEntry = {
      ...entry,
      id: this.nextId++,
      createdAt: new Date().toISOString(),
      lines: entry.lines.map(line => ({ ...line }))
    };

    this.journalEntries.update(entries => [
      ...entries,
      savedEntry
    ]);

    try {
      this.persistEntries();
    } catch (error) {
      this.journalEntries.update(entries =>
        entries.filter(item => item.id !== savedEntry.id)
      );

      this.nextId--;
      throw error;
    }

    return savedEntry;
  }

  updateEntryStatus(
    id: number,
    status: JournalStatus
  ): boolean {

    const entry = this.journalEntries().find(
      item => item.id === id
    );

    if (!entry) {
      return false;
    }

    if (entry.status === 'Posted' && status === 'Draft') {
      return false;
    }

    const previousEntries = this.journalEntries();

    this.journalEntries.update(entries =>
      entries.map(item =>
        item.id === id
          ? { ...item, status }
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

  getAccount(code: string): AccountingAccount | undefined {
    return this.accounts().find(
      account => account.code === code
    );
  }

  getNextReference(): string {
    return `JV-${String(this.nextId).padStart(4, '0')}`;
  }
}
