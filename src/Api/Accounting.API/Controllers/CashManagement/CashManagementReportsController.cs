
using Accounting.CashManagement.Application.Reconciliation.DTOs;
using Accounting.CashManagement.Application.Reconciliation.Services;
using Accounting.CashManagement.Application.Statements.Services;
using Accounting.Domain.Common.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.CashManagement;

[ApiController]
[Authorize]
[Route("api/cash-management/reports")]
public sealed class CashManagementReportsController : ControllerBase
{
    private readonly CashFlowReportService _cashFlowReportService;
    private readonly MonthlyCashFlowReportService _monthlyCashFlowReportService;
    private readonly CashFlowComparisonReportService _cashFlowComparisonReportService;
    private readonly CashPositionReportService _cashPositionReportService;
    private readonly CashForecastReportService _cashForecastReportService;
    private readonly BankReconciliationReportService _reconciliationReportService;
    private readonly ExportBankReconciliationReportPdfService _reconciliationPdfService;
    private readonly BankAccountReconciliationSummaryService _bankAccountReconciliationSummaryService;
    private readonly BankReconciliationPeriodComparisonService _periodComparisonService;
    private readonly BankReconciliationMonthlyTrendService _monthlyTrendService;
    private readonly BankAccountMonthlyReconciliationTrendService _bankAccountMonthlyTrendService;
    private readonly BankReconciliationPerformanceDashboardService _performanceDashboardService;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public CashManagementReportsController(
        CashFlowReportService cashFlowReportService,
        MonthlyCashFlowReportService monthlyCashFlowReportService,
        CashFlowComparisonReportService cashFlowComparisonReportService,
        CashPositionReportService cashPositionReportService,
        CashForecastReportService cashForecastReportService,
        BankReconciliationReportService reconciliationReportService,
        ExportBankReconciliationReportPdfService reconciliationPdfService,
        BankAccountReconciliationSummaryService bankAccountReconciliationSummaryService,
        BankReconciliationPeriodComparisonService periodComparisonService,
        BankReconciliationMonthlyTrendService monthlyTrendService,
        BankAccountMonthlyReconciliationTrendService bankAccountMonthlyTrendService,
        BankReconciliationPerformanceDashboardService performanceDashboardService,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _cashFlowReportService = cashFlowReportService;
        _monthlyCashFlowReportService = monthlyCashFlowReportService;
        _cashFlowComparisonReportService = cashFlowComparisonReportService;
        _cashPositionReportService = cashPositionReportService;
        _cashForecastReportService = cashForecastReportService;
        _reconciliationReportService = reconciliationReportService;
        _reconciliationPdfService = reconciliationPdfService;
        _bankAccountReconciliationSummaryService = bankAccountReconciliationSummaryService;
        _periodComparisonService = periodComparisonService;
        _monthlyTrendService = monthlyTrendService;
        _bankAccountMonthlyTrendService = bankAccountMonthlyTrendService;
        _performanceDashboardService = performanceDashboardService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpGet("cash-flow")]
    public async Task<IActionResult> GetCashFlowReport(
        [FromQuery] Guid accountingBookId,
        [FromQuery] DateOnly periodStartDate,
        [FromQuery] DateOnly periodEndDate,
        [FromQuery] Guid? bankAccountId,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return Forbid();

        var response = await _cashFlowReportService.ExecuteAsync(
            accountingBookId,
            periodStartDate,
            periodEndDate,
            bankAccountId,
            cancellationToken);

        return Ok(response);
    }

    [HttpGet("monthly-cash-flow")]
    public async Task<IActionResult> GetMonthlyCashFlowReport(
        [FromQuery] Guid accountingBookId,
        [FromQuery] DateOnly periodStartDate,
        [FromQuery] DateOnly periodEndDate,
        [FromQuery] Guid? bankAccountId,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return Forbid();

        var response = await _monthlyCashFlowReportService.ExecuteAsync(
            accountingBookId,
            periodStartDate,
            periodEndDate,
            bankAccountId,
            cancellationToken);

        return Ok(response);
    }

    [HttpGet("cash-flow-comparison")]
    public async Task<IActionResult> GetCashFlowComparisonReport(
        [FromQuery] Guid accountingBookId,
        [FromQuery] DateOnly currentPeriodStartDate,
        [FromQuery] DateOnly currentPeriodEndDate,
        [FromQuery] DateOnly comparisonPeriodStartDate,
        [FromQuery] DateOnly comparisonPeriodEndDate,
        [FromQuery] Guid? bankAccountId,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return Forbid();

        var response = await _cashFlowComparisonReportService.ExecuteAsync(
            accountingBookId,
            currentPeriodStartDate,
            currentPeriodEndDate,
            comparisonPeriodStartDate,
            comparisonPeriodEndDate,
            bankAccountId,
            cancellationToken);

        return Ok(response);
    }

    [HttpGet("cash-position")]
    public async Task<IActionResult> GetCashPositionReport(
        [FromQuery] Guid accountingBookId,
        [FromQuery] DateOnly asOfDate,
        [FromQuery] Guid? bankAccountId,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return Forbid();

        var response = await _cashPositionReportService.ExecuteAsync(
            accountingBookId,
            asOfDate,
            bankAccountId,
            cancellationToken);

        return Ok(response);
    }

    [HttpGet("cash-forecast")]
    public async Task<IActionResult> GetCashForecastReport(
        [FromQuery] Guid accountingBookId,
        [FromQuery] DateOnly asOfDate,
        [FromQuery] DateOnly forecastEndDate,
        [FromQuery] CashForecastGranularity granularity = CashForecastGranularity.Monthly,
        CancellationToken cancellationToken = default)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return Forbid();

        var response = await _cashForecastReportService.ExecuteAsync(
            accountingBookId,
            asOfDate,
            forecastEndDate,
            cancellationToken,
            granularity);

        return Ok(response);
    }

    [HttpGet("reconciliation-report")]
    public async Task<IActionResult> GetReconciliationReport(
        [FromQuery] Guid accountingBookId,
        [FromQuery] Guid? bankAccountId,
        [FromQuery] DateOnly? periodStartDate,
        [FromQuery] DateOnly? periodEndDate,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return Forbid();

        var response = await _reconciliationReportService.ExecuteAsync(
            accountingBookId, bankAccountId, periodStartDate,
            periodEndDate, cancellationToken);

        return Ok(response);
    }

    [HttpGet("reconciliation-report/pdf")]
    public async Task<IActionResult> ExportReconciliationReportPdf(
        [FromQuery] Guid accountingBookId,
        [FromQuery] Guid? bankAccountId,
        [FromQuery] DateOnly? periodStartDate,
        [FromQuery] DateOnly? periodEndDate,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return Forbid();

        var pdf = await _reconciliationPdfService.ExecuteAsync(
            accountingBookId,
            bankAccountId,
            periodStartDate,
            periodEndDate,
            cancellationToken);

        return File(
            pdf,
            "application/pdf",
            $"Bank-Reconciliation-Report-{DateTime.UtcNow:yyyyMMddHHmmss}.pdf");
    }

    [HttpGet("bank-reconciliation-summary")]
    public async Task<IActionResult> GetBankReconciliationSummary(
    [FromQuery] Guid accountingBookId,
    [FromQuery] DateOnly? periodStartDate,
    [FromQuery] DateOnly? periodEndDate,
    CancellationToken cancellationToken)
    {
        var result = await _bankAccountReconciliationSummaryService.ExecuteAsync(
            accountingBookId,
            periodStartDate,
            periodEndDate,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("bank-reconciliation-period-comparison")]
    public async Task<IActionResult> GetBankReconciliationPeriodComparison(
        [FromQuery] Guid accountingBookId,
        [FromQuery] DateOnly currentPeriodStart,
        [FromQuery] DateOnly currentPeriodEnd,
        CancellationToken cancellationToken)
    {
        var result = await _periodComparisonService.ExecuteAsync(
            accountingBookId,
            currentPeriodStart,
            currentPeriodEnd,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("bank-reconciliation-monthly-trend")]
    public async Task<IActionResult> GetBankReconciliationMonthlyTrend(
        [FromQuery] Guid accountingBookId,
        [FromQuery] DateOnly fromDate,
        [FromQuery] DateOnly toDate,
        CancellationToken cancellationToken)
    {
        var result = await _monthlyTrendService.ExecuteAsync(
            accountingBookId,
            fromDate,
            toDate,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("bank-account-monthly-reconciliation-trend")]
    public async Task<IActionResult> GetBankAccountMonthlyReconciliationTrend(
        [FromQuery] Guid accountingBookId,
        [FromQuery] DateOnly fromDate,
        [FromQuery] DateOnly toDate,
        CancellationToken cancellationToken)
    {
        var result = await _bankAccountMonthlyTrendService.ExecuteAsync(
            accountingBookId,
            fromDate,
            toDate,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("bank-reconciliation-performance-dashboard")]
    public async Task<IActionResult> GetBankReconciliationPerformanceDashboard(
        [FromQuery] Guid accountingBookId,
        [FromQuery] DateOnly fromDate,
        [FromQuery] DateOnly toDate,
        CancellationToken cancellationToken)
    {
        var result = await _performanceDashboardService.ExecuteAsync(
            accountingBookId,
            fromDate,
            toDate,
            cancellationToken);

        return Ok(result);
    }
}
