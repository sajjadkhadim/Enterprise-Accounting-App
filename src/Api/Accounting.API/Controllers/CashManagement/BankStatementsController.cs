
using Accounting.CashManagement.Application.Reconciliation.DTOs;
using Accounting.CashManagement.Application.Reconciliation.Services;
using Accounting.CashManagement.Application.Statements.DTOs;
using Accounting.CashManagement.Application.Statements.Services;
using Accounting.Domain.Common.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.CashManagement;

[ApiController]
[Authorize]
[Route("api/cash-management/statements")]
public sealed class BankStatementsController : ControllerBase
{
    private readonly CreateBankStatementService _createService;
    private readonly BankStatementInquiryService _inquiryService;
    private readonly BankStatementListService _listService;
    private readonly AddBankStatementLineService _addLineService;
    private readonly MatchBankStatementLineService _matchBankStatementLineService;
    private readonly ImportBankStatementService _importBankStatementService;
    private readonly CancelBankStatementService _cancelBankStatementService;
    private readonly ReconcileBankStatementService _reconcileBankStatementService;
    private readonly BankReconciliationAuditHistoryService _auditHistoryService;
    private readonly BankReconciliationReportService _reconciliationReportService;
    private readonly BankReconciliationDashboardService _dashboardService;
    private readonly CashFlowReportService _cashFlowReportService;
    private readonly MonthlyCashFlowReportService _monthlyCashFlowReportService;
    private readonly CashFlowComparisonReportService _cashFlowComparisonReportService;
    private readonly CashPositionReportService _cashPositionReportService;
    private readonly CashForecastReportService _cashForecastReportService;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public BankStatementsController(
        CreateBankStatementService createService,
        BankStatementInquiryService inquiryService,
        BankStatementListService listService,
        AddBankStatementLineService addLineService,
        MatchBankStatementLineService matchBankStatementLineService,
        ImportBankStatementService importBankStatementService,
        CancelBankStatementService cancelBankStatementService,
        ReconcileBankStatementService reconcileBankStatementService,
        BankReconciliationAuditHistoryService auditHistoryService,
        BankReconciliationReportService reconciliationReportService,
        BankReconciliationDashboardService dashboardService,
        CashFlowReportService cashFlowReportService,
        MonthlyCashFlowReportService monthlyCashFlowReportService,
        CashFlowComparisonReportService cashFlowComparisonReportService,
        CashPositionReportService cashPositionReportService,
        CashForecastReportService cashForecastReportService,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _createService = createService;
        _inquiryService = inquiryService;
        _listService = listService;
        _addLineService = addLineService;
        _matchBankStatementLineService = matchBankStatementLineService;
        _importBankStatementService = importBankStatementService;
        _cancelBankStatementService = cancelBankStatementService;
        _reconcileBankStatementService = reconcileBankStatementService;
        _auditHistoryService = auditHistoryService;
        _reconciliationReportService = reconciliationReportService;
        _dashboardService = dashboardService;
        _cashFlowReportService = cashFlowReportService;
        _monthlyCashFlowReportService = monthlyCashFlowReportService;
        _cashFlowComparisonReportService = cashFlowComparisonReportService;
        _cashPositionReportService = cashPositionReportService;
        _cashForecastReportService = cashForecastReportService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromQuery] Guid accountingBookId,
        [FromBody] CreateBankStatementRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _createService.ExecuteAsync(
            accountingBookId,
            request,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { statementId = result.Id },
            result);
    }

    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] Guid accountingBookId,
        [FromQuery] Guid? bankAccountId,
        [FromQuery] DateOnly? periodStartDate,
        [FromQuery] DateOnly? periodEndDate,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return Forbid();

        var result = await _listService.ExecuteAsync(
            _tenantContext.TenantId!.Value,
            _companyContext.CompanyId!.Value,
            accountingBookId,
            bankAccountId,
            periodStartDate,
            periodEndDate,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{statementId:guid}")]
    public async Task<IActionResult> GetById(
        Guid statementId,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return Forbid();

        var result = await _inquiryService.ExecuteAsync(
            statementId,
            _tenantContext.TenantId!.Value,
            _companyContext.CompanyId!.Value,
            cancellationToken);

        return Ok(result);
    }

    [HttpPost("{statementId:guid}/lines")]
    public async Task<IActionResult> AddLine(
        Guid statementId,
        [FromBody] AddBankStatementLineRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _addLineService.ExecuteAsync(
            statementId,
            request,
            cancellationToken);

        return Ok(result);
    }

    [HttpPost("{statementId:guid}/lines/{lineId:guid}/match")]
    public async Task<IActionResult> MatchLine(
        Guid statementId,
        Guid lineId,
        [FromBody] MatchBankStatementLineRequest request,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return Forbid();

        var response = await _matchBankStatementLineService.ExecuteAsync(
            statementId,
            lineId,
            request,
            cancellationToken);

        return Ok(response);
    }

    [HttpPost("{statementId:guid}/import")]
    public async Task<IActionResult> ImportStatement(
        Guid statementId,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return Forbid();

        await _importBankStatementService.ExecuteAsync(
            statementId,
            cancellationToken);

        return NoContent();
    }

    [HttpPost("{statementId:guid}/cancel")]
    public async Task<IActionResult> Cancel(
    Guid statementId,
    CancellationToken cancellationToken)
    {
        await _cancelBankStatementService.ExecuteAsync(
            statementId,
            cancellationToken);

        return NoContent();
    }

    [HttpPost("{statementId:guid}/reconcile")]
    public async Task<IActionResult> ReconcileStatement(
        Guid statementId,
        [FromBody] ReconcileBankStatementRequest request,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return Forbid();

        var userIdValue =
            User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            ?? User.FindFirst("sub")?.Value;

        if (!Guid.TryParse(userIdValue, out var userId))
            return Forbid();

        var response = await _reconcileBankStatementService.ExecuteAsync(
            statementId,
            request,
            userId,
            cancellationToken);

        return Ok(response);
    }

    [HttpGet("{statementId:guid}/audit-history")]
    public async Task<IActionResult> GetReconciliationAuditHistory(
        Guid statementId,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return Forbid();

        var response = await _auditHistoryService.ExecuteAsync(
            statementId,
            cancellationToken);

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
            accountingBookId,
            bankAccountId,
            periodStartDate,
            periodEndDate,
            cancellationToken);

        return Ok(response);
    }

    [HttpGet("reconciliation-dashboard")]
    public async Task<IActionResult> GetReconciliationDashboard(
        [FromQuery] Guid accountingBookId,
        [FromQuery] Guid? bankAccountId,
        [FromQuery] DateOnly? periodStartDate,
        [FromQuery] DateOnly? periodEndDate,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return Forbid();

        var response = await _dashboardService.ExecuteAsync(
            accountingBookId,
            bankAccountId,
            periodStartDate,
            periodEndDate,
            cancellationToken);

        return Ok(response);
    }

    [HttpGet("cash-flow-report")]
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

    [HttpGet("monthly-cash-flow-report")]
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

    [HttpGet("cash-flow-comparison-report")]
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


    [HttpGet("cash-position-report")]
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

    [HttpGet("cash-forecast-report")]
    public async Task<IActionResult> GetCashForecastReport(
        [FromQuery] Guid accountingBookId,
        [FromQuery] DateOnly asOfDate,
        [FromQuery] DateOnly forecastEndDate,
        [FromQuery] CashForecastGranularity granularity = CashForecastGranularity.Monthly,
        CancellationToken cancellationToken = default)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return Unauthorized();

        var result = await _cashForecastReportService.ExecuteAsync(
            accountingBookId,
            asOfDate,
            forecastEndDate,
            cancellationToken,
            granularity);

        return Ok(result);
    }

}
