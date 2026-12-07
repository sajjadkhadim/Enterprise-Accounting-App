
import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';

import {
  LucideLayoutDashboard,
  LucideBuilding2,
  LucideBookOpen,
  LucideNetwork,
  LucideBookMarked,
  LucideShoppingCart,
  LucideUsers,
  LucideWallet,
  LucideLandmark,
  LucideChevronDown,
  LucideSettings,
  LucidePanelLeftClose,
  LucideChartNoAxesCombined,
  LucideHistory,
  LucideFileText,
  LucideFileSpreadsheet,
  LucideTruck,
  LucideReceipt,
  LucideWalletCards,
  LucideChartNoAxesColumn
} from '@lucide/angular';

@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [
    RouterLink,
    RouterLinkActive,
    LucideLayoutDashboard,
    LucideBuilding2,
    LucideBookOpen,
    LucideNetwork,
    LucideBookMarked,
    LucideShoppingCart,
    LucideUsers,
    LucideWallet,
    LucideLandmark,
    LucideChevronDown,
    LucideSettings,
    LucidePanelLeftClose,
    LucideChartNoAxesCombined,
    LucideHistory,
    LucideFileText,
    LucideFileSpreadsheet,
    LucideTruck,
    LucideReceipt,
    LucideWalletCards,
    LucideChartNoAxesColumn
  ],
  templateUrl: './sidebar.component.html',
  styleUrl: './sidebar.component.scss'
})
export class SidebarComponent {
  isCollapsed = false;

  toggleSidebar(): void {
    this.isCollapsed = !this.isCollapsed;
  }
}
