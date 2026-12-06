
import { CommonModule } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';

import {
  AccountingDataService,
  JournalLine,
  JournalStatus
} from '../services/accounting-data.service';

@Component({
  selector: 'app-journal-entry',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './journal-entry.component.html',
  styleUrl: './journal-entry.component.scss'
})
export class JournalEntryComponent {

  private accountingService = inject(AccountingDataService);

  accounts = this.accountingService.accounts;

  entryDate = signal(new Date().toISOString().slice(0, 10));
  reference = signal('');
  description = signal('');
  status = signal<JournalStatus>('Draft');

  lines = signal<JournalLine[]>([
    {
      accountCode: '',
      description: '',
      debit: 0,
      credit: 0
    },
    {
      accountCode: '',
      description: '',
      debit: 0,
      credit: 0
    }
  ]);

  totalDebit = computed(() =>
    this.lines().reduce(
      (total, line) => total + Number(line.debit || 0),
      0
    )
  );

  totalCredit = computed(() =>
    this.lines().reduce(
      (total, line) => total + Number(line.credit || 0),
      0
    )
  );

  difference = computed(() =>
    this.totalDebit() - this.totalCredit()
  );

  isBalanced = computed(() =>
    this.totalDebit() > 0 &&
    Math.abs(this.difference()) < 0.001
  );

  canSave = computed(() =>
    !!this.entryDate() &&
    !!this.description().trim() &&
    this.lines().length >= 2 &&
    this.lines().every(line => {
      const debit = Number(line.debit);
      const credit = Number(line.credit);

      return !!line.accountCode &&
        Number.isFinite(debit) &&
        Number.isFinite(credit) &&
        debit >= 0 &&
        credit >= 0 &&
        (
          (debit > 0 && credit === 0) ||
          (credit > 0 && debit === 0)
        );
    })
  );

  updateLine(
    index: number,
    field: keyof JournalLine,
    value: string | number
  ): void {
    this.lines.update(current => {
      const updated = [...current];

      updated[index] = {
        ...updated[index],
        [field]: value
      };

      if (field === 'debit' && Number(value) > 0) {
        updated[index].credit = 0;
      }

      if (field === 'credit' && Number(value) > 0) {
        updated[index].debit = 0;
      }

      return updated;
    });
  }

  addLine(): void {
    this.lines.update(current => [
      ...current,
      {
        accountCode: '',
        description: '',
        debit: 0,
        credit: 0
      }
    ]);
  }

  removeLine(index: number): void {
    if (this.lines().length <= 2) {
      return;
    }

    this.lines.update(current =>
      current.filter((_, i) => i !== index)
    );
  }

  saveDraft(): void {
    this.saveEntry('Draft');
  }

  postEntry(): void {
    this.saveEntry('Posted');
  }

  private saveEntry(status: JournalStatus): void {
    if (!this.canSave()) {
      alert('Please complete all journal lines correctly.');
      return;
    }

    if (status === 'Posted' && !this.isBalanced()) {
      alert('Debit and credit totals must be equal before posting.');
      return;
    }

    const reference = this.reference().trim() ||
      this.accountingService.getNextReference();

    const savedEntry = this.accountingService.saveEntry({
      date: this.entryDate(),
      reference,
      description: this.description().trim(),
      status,
      lines: this.lines().map(line => ({
        ...line,
        debit: Number(line.debit),
        credit: Number(line.credit)
      }))
    });

    this.reference.set(savedEntry.reference);
    this.status.set(savedEntry.status);

    alert(
      `Journal entry ${savedEntry.reference} saved as ${savedEntry.status}.`
    );

    this.resetForm();
  }

  resetForm(): void {
    this.entryDate.set(new Date().toISOString().slice(0, 10));
    this.reference.set('');
    this.description.set('');
    this.status.set('Draft');

    this.lines.set([
      {
        accountCode: '',
        description: '',
        debit: 0,
        credit: 0
      },
      {
        accountCode: '',
        description: '',
        debit: 0,
        credit: 0
      }
    ]);
  }
}
