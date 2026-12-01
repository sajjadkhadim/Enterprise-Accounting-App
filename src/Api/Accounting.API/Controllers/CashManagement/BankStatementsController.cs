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
    private readonly IgnoreBankStatementLineService _ignoreBankStatementLineService;
    private readonly ReinstateBankStatementLineService _reinstateBankStatementLineService;
    private readonly BankStatementExceptionInquiryService _exceptionInquiryService;
    private readonly ReconcileBankStatementService _reconcileBankStatementService;
    private readonly AutomatedBankReconciliationService _automatedReconciliationService;
    private readonly ConfirmAutomatedBankReconciliationService _confirmAutomatedReconciliationService;
    private readonly AutomatedBankReconciliationAuditHistoryService _automatedAuditHistoryService;
    private readonly RejectAutomatedBankReconciliationService _rejectAutomatedReconciliationService;
    private readonly BankReconciliationAuditHistoryService _auditHistoryService;
    private readonly BankReconciliationReportService _reconciliationReportService;
    private readonly BankReconciliationDashboardService _dashboardService;
    private readonly BankStatementExceptionDashboardService _exceptionDashboardService;
    private readonly CashFlowReportService _cashFlowReportService;
    private readonly MonthlyCashFlowReportService _monthlyCashFlowReportService;
    private readonly CashFlowComparisonReportService _cashFlowComparisonReportService;
    private readonly CashPositionReportService _cashPositionReportService;
    private readonly CashForecastReportService _cashForecastReportService;
    private readonly BankStatementExceptionAgingSettingsService _agingSettingsService;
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
        IgnoreBankStatementLineService ignoreBankStatementLineService,
        ReinstateBankStatementLineService reinstateBankStatementLineService,
        BankStatementExceptionInquiryService exceptionInquiryService,
        ReconcileBankStatementService reconcileBankStatementService,
        AutomatedBankReconciliationService automatedReconciliationService,
        ConfirmAutomatedBankReconciliationService confirmAutomatedReconciliationService,
        AutomatedBankReconciliationAuditHistoryService automatedAuditHistoryService,
        RejectAutomatedBankReconciliationService rejectAutomatedReconciliationService,
        BankReconciliationAuditHistoryService auditHistoryService,
        BankReconciliationReportService reconciliationReportService,
        BankReconciliationDashboardService dashboardService,
        BankStatementExceptionDashboardService exceptionDashboardService,
        CashFlowReportService cashFlowReportService,
        MonthlyCashFlowReportService monthlyCashFlowReportService,
        CashFlowComparisonReportService cashFlowComparisonReportService,
        CashPositionReportService cashPositionReportService,
        CashForecastReportService cashForecastReportService,
        BankStatementExceptionAgingSettingsService agingSettingsService,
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
        _ignoreBankStatementLineService = ignoreBankStatementLineService;
        _reinstateBankStatementLineService = reinstateBankStatementLineService;
        _exceptionInquiryService = exceptionInquiryService;
        _reconcileBankStatementService = reconcileBankStatementService;
        _automatedReconciliationService = automatedReconciliationService;
        _confirmAutomatedReconciliationService = confirmAutomatedReconciliationService;
        _automatedAuditHistoryService = automatedAuditHistoryService;
        _rejectAutomatedReconciliationService = rejectAutomatedReconciliationService;
        _auditHistoryService = auditHistoryService;
        _reconciliationReportService = reconciliationReportService;
        _dashboardService = dashboardService;
        _exceptionDashboardService = exceptionDashboardService;
        _cashFlowReportService = cashFlowReportService;
        _monthlyCashFlowReportService = monthlyCashFlowReportService;
        _cashFlowComparisonReportService = cashFlowComparisonReportService;
        _cashPositionReportService = cashPositionReportService;
        _cashForecastReportService = cashForecastReportService;
        _agingSettingsService = agingSettingsService;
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
            accountingBookId, request, cancellationToken);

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
            statementId, request, cancellationToken);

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
            statementId, lineId, request, cancellationToken);

        return Ok(response);
    }

    [HttpPost("{statementId:guid}/automated-matching")]
    public async Task<IActionResult> GenerateAutomatedMatchingProposals(
    Guid statementId,
    [FromBody] AutomatedBankReconciliationRequest request,
    CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return Forbid();

        var response = await _automatedReconciliationService.ExecuteAsync(
            statementId,
            request,
            cancellationToken);

        return Ok(response);
    }

    [HttpPost("{statementId:guid}/lines/{lineId:guid}/automated-matching/confirm")]
    public async Task<IActionResult> ConfirmAutomatedMatching(
    Guid statementId,
    Guid lineId,
    [FromBody] ConfirmAutomatedBankReconciliationRequest request,
    CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return Forbid();

        var userId = User.FindFirst(
            System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userId, out var performedByUserId))
            return Forbid();

        var response = await _confirmAutomatedReconciliationService.ExecuteAsync(
            statementId,
            lineId,
            request,
            performedByUserId,
            cancellationToken);

        return Ok(response);
    }

    [HttpPost("{statementId:guid}/lines/{lineId:guid}/automated-matching/reject")]
    public async Task<IActionResult> RejectAutomatedMatching(
    Guid statementId,
    Guid lineId,
    [FromBody] RejectAutomatedBankReconciliationRequest request,
    CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return Forbid();

        var userIdValue =
            User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            ?? User.FindFirst("sub")?.Value;

        if (!Guid.TryParse(userIdValue, out var performedByUserId))
            return Forbid();

        var response = await _rejectAutomatedReconciliationService.ExecuteAsync(
            statementId,
            lineId,
            request,
            performedByUserId,
            cancellationToken);

        return Ok(response);
    }

    [HttpGet("lines/{lineId:guid}/automated-reconciliation-history")]
    public async Task<IActionResult> GetAutomatedReconciliationHistory(
    Guid lineId,
    CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return Forbid();

        var response = await _automatedAuditHistoryService.ExecuteAsync(
            lineId,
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
            statementId, cancellationToken);

        return NoContent();
    }

    [HttpPost("{statementId:guid}/cancel")]
    public async Task<IActionResult> Cancel(
        Guid statementId,
        CancellationToken cancellationToken)
    {
        await _cancelBankStatementService.ExecuteAsync(
            statementId, cancellationToken);

        return NoContent();
    }

    [HttpPost("{statementId:guid}/lines/{lineId:guid}/ignore")]
    public async Task<IActionResult> IgnoreLine(
        Guid statementId,
        Guid lineId,
        [FromBody] IgnoreBankStatementLineRequest request,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return Forbid();

        var userIdValue =
            User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            ?? User.FindFirst("sub")?.Value;

        if (!Guid.TryParse(userIdValue, out var userId))
            return Forbid();

        var response = await _ignoreBankStatementLineService.ExecuteAsync(
            statementId, lineId, request, userId, cancellationToken);

        return Ok(response);
    }

    [HttpPost("{statementId:guid}/lines/{lineId:guid}/reinstate")]
    public async Task<IActionResult> ReinstateLine(
        Guid statementId,
        Guid lineId,
        [FromBody] ReinstateBankStatementLineRequest request,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return Forbid();

        var userIdValue =
            User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            ?? User.FindFirst("sub")?.Value;

        if (!Guid.TryParse(userIdValue, out var userId))
            return Forbid();

        var response = await _reinstateBankStatementLineService.ExecuteAsync(
            statementId, lineId, request, userId, cancellationToken);

        return Ok(response);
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
            statementId, request, userId, cancellationToken);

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
            statementId, cancellationToken);

        return Ok(response);
    }

    [HttpGet("exceptions")]
    public async Task<IActionResult> GetExceptions(
        [FromQuery] Guid accountingBookId,
        [FromQuery] Guid? bankAccountId,
        [FromQuery] DateOnly? periodStartDate,
        [FromQuery] DateOnly? periodEndDate,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return Forbid();

        var result = await _exceptionInquiryService.ExecuteAsync(
            accountingBookId,
            bankAccountId,
            periodStartDate,
            periodEndDate,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("lines/{lineId:guid}/exception-history")]
    public async Task<IActionResult> GetExceptionHistory(
        Guid lineId,
        [FromServices] BankStatementExceptionHistoryService historyService,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return Forbid();

        var result = await historyService.ExecuteAsync(
            lineId,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("exception-dashboard")]
    public async Task<IActionResult> GetExceptionDashboard(
        [FromQuery] Guid accountingBookId,
        [FromQuery] Guid? bankAccountId,
        [FromQuery] DateOnly? periodStartDate,
        [FromQuery] DateOnly? periodEndDate,
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return Forbid();

        var response = await _exceptionDashboardService.ExecuteAsync(
            accountingBookId,
            bankAccountId,
            periodStartDate,
            periodEndDate,
            status,
            cancellationToken);

        return Ok(response);
    }

    [HttpGet("exception-aging-settings")]
    public async Task<IActionResult> GetExceptionAgingSettings(
    [FromQuery] Guid accountingBookId,
    CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return Forbid();

        var response = await _agingSettingsService.GetAsync(
            accountingBookId,
            cancellationToken);

        return Ok(response);
    }

    [HttpPut("exception-aging-settings")]
    public async Task<IActionResult> UpdateExceptionAgingSettings(
        [FromQuery] Guid accountingBookId,
        [FromBody] UpdateBankStatementExceptionAgingSettingsRequest request,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return Forbid();

        var response = await _agingSettingsService.UpdateAsync(
            accountingBookId,
            request,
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
            accountingBookId, bankAccountId, periodStartDate,
            periodEndDate, cancellationToken);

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
            accountingBookId, bankAccountId, periodStartDate,
            periodEndDate, cancellationToken);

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
            accountingBookId, periodStartDate, periodEndDate,
            bankAccountId, cancellationToken);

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
            accountingBookId, periodStartDate, periodEndDate,
            bankAccountId, cancellationToken);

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
            accountingBookId, currentPeriodStartDate, currentPeriodEndDate,
            comparisonPeriodStartDate, comparisonPeriodEndDate,
            bankAccountId, cancellationToken);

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
            accountingBookId, asOfDate, bankAccountId, cancellationToken);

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
            accountingBookId, asOfDate, forecastEndDate,
            cancellationToken, granularity);

        return Ok(result);
    }
}