
import { Component } from '@angular/core';
import { NgxEchartsDirective, provideEchartsCore } from 'ngx-echarts';
import * as echarts from 'echarts/core';
import { BarChart, LineChart } from 'echarts/charts';
import {
  GridComponent,
  TooltipComponent,
  LegendComponent
} from 'echarts/components';
import { CanvasRenderer } from 'echarts/renderers';

import {
  LucideTrendingUp,
  LucideTrendingDown,
  LucideWallet,
  LucideReceipt,
  LucideUsers,
  LucideBuilding2
} from '@lucide/angular';

echarts.use([
  BarChart,
  LineChart,
  GridComponent,
  TooltipComponent,
  LegendComponent,
  CanvasRenderer
]);

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    NgxEchartsDirective,
    LucideTrendingUp,
    LucideTrendingDown,
    LucideWallet,
    LucideReceipt,
    LucideUsers,
    LucideBuilding2
  ],
  providers: [provideEchartsCore({ echarts })],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss'
})
export class DashboardComponent {
  readonly summaryCards = [
    {
      title: 'Total Revenue',
      amount: '$248,500',
      change: '+12.8%',
      description: 'Compared to last month',
      icon: LucideTrendingUp,
      positive: true
    },
    {
      title: 'Total Expenses',
      amount: '$126,800',
      change: '+4.2%',
      description: 'Compared to last month',
      icon: LucideReceipt,
      positive: false
    },
    {
      title: 'Net Profit',
      amount: '$121,700',
      change: '+18.6%',
      description: 'Compared to last month',
      icon: LucideWallet,
      positive: true
    },
    {
      title: 'Receivables',
      amount: '$84,250',
      change: '-3.5%',
      description: 'Compared to last month',
      icon: LucideUsers,
      positive: true
    }
  ];

  readonly chartOptions = {
    tooltip: {
      trigger: 'axis'
    },
    legend: {
      data: ['Revenue', 'Expenses'],
      bottom: 0
    },
    grid: {
      left: 12,
      right: 20,
      top: 20,
      bottom: 45,
      containLabel: true
    },
    xAxis: {
      type: 'category',
      boundaryGap: false,
      data: ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec']
    },
    yAxis: {
      type: 'value',
      axisLabel: {
        formatter: (value: number) => `$${value / 1000}k`
      }
    },
    series: [
      {
        name: 'Revenue',
        type: 'line',
        smooth: true,
        data: [150000, 175000, 165000, 190000, 205000, 198000, 220000, 215000, 235000, 225000, 240000, 248500],
        areaStyle: {
          opacity: 0.08
        }
      },
      {
        name: 'Expenses',
        type: 'line',
        smooth: true,
        data: [95000, 102000, 98000, 110000, 115000, 112000, 120000, 118000, 125000, 122000, 124000, 126800]
      }
    ]
  };

  readonly transactions = [
    {
      reference: 'INV-2026-001',
      customer: 'Global Trading LLC',
      date: '05 Dec 2026',
      amount: '$12,500.00',
      status: 'Paid'
    },
    {
      reference: 'BILL-2026-034',
      customer: 'Office Supplies Co.',
      date: '04 Dec 2026',
      amount: '$2,850.00',
      status: 'Pending'
    },
    {
      reference: 'INV-2026-002',
      customer: 'Al Noor Services',
      date: '03 Dec 2026',
      amount: '$8,750.00',
      status: 'Paid'
    },
    {
      reference: 'BILL-2026-035',
      customer: 'Technology Solutions',
      date: '02 Dec 2026',
      amount: '$4,200.00',
      status: 'Overdue'
    }
  ];
}
