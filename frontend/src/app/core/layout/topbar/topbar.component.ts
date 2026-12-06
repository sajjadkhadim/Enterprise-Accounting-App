
import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';

import {
  LucideBell,
  LucideSearch,
  LucideChevronDown,
  LucideHelpCircle,
  LucideBuilding2,
  LucideBookOpen
} from '@lucide/angular';

import { WorkspaceContextService } from '../../services/workspace-context.service';

@Component({
  selector: 'app-topbar',
  standalone: true,
  imports: [
    CommonModule,
    LucideBell,
    LucideSearch,
    LucideChevronDown,
    LucideHelpCircle,
    LucideBuilding2,
    LucideBookOpen
  ],
  templateUrl: './topbar.component.html',
  styleUrl: './topbar.component.scss'
})
export class TopbarComponent {
  private readonly router = inject(Router);
  readonly workspace = inject(WorkspaceContextService);

  readonly currentUser = {
    name: 'Administrator',
    role: 'System Administrator',
    initials: 'AD'
  };

  goToCompanies(): void {
    this.router.navigate(['/companies']);
  }

  goToAccountingBooks(): void {
    this.router.navigate(['/accounting-books']);
  }
}
