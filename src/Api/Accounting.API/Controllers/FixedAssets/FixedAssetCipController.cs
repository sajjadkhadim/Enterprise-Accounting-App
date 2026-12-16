
using System.Security.Claims;
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Assets.DTOs;
using Accounting.FixedAssets.Application.Capitalization.DTOs;
using Accounting.FixedAssets.Application.Capitalization.Interfaces;
using Accounting.FixedAssets.Application.Capitalization.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.FixedAssets;

[ApiController]
[Authorize]
[Route("api/fixed-assets/cip")]
public class FixedAssetCipController : ControllerBase
{
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    private readonly CreateFixedAssetCipProjectService _createProjectService;
    private readonly GetFixedAssetCipProjectsService _getProjectsService;
    private readonly CreateFixedAssetCipCostService _createCostService;
    private readonly GetFixedAssetCipCostsService _getCostsService;
    private readonly CompleteFixedAssetCipProjectService _completeProjectService;
    private readonly CancelFixedAssetCipProjectService _cancelProjectService;
    private readonly CapitalizeFixedAssetCipProjectService _capitalizeFixedAssetCipProjectService;
    private readonly IFixedAssetCipReportingService _cipReportingService;
    private readonly IFixedAssetCipCapitalizationApprovalService _cipApprovalService;
    private readonly IFixedAssetCipCapitalizationAuditReportingService _cipAuditReportingService;
    private readonly IFixedAssetCipFinancialReconciliationService _cipFinancialReconciliationService;
    private readonly IFixedAssetCipReconciliationDashboardService _cipReconciliationDashboardService;
    private readonly IFixedAssetCipPeriodCloseValidationService _cipPeriodCloseValidationService;
    private readonly IFixedAssetCipPeriodCloseService _cipPeriodCloseService;
    private readonly IFixedAssetCipPeriodCloseAuditService _cipPeriodCloseAuditService;
    private readonly IFixedAssetCipPeriodReopeningService _reopeningService;
    private readonly IFixedAssetCipPeriodRecloseService _recloseService;
    private readonly IFixedAssetCipPeriodCloseReportingService _periodCloseReportingService;
    private readonly ExportFixedAssetCipPeriodClosePdfService _periodClosePdfService;
    private readonly ExportFixedAssetCipPeriodCloseExcelService _periodCloseExcelService;
    private readonly IFixedAssetCipPeriodCloseDashboardService _periodCloseDashboardService;
    private readonly ExportFixedAssetCipPeriodCloseDashboardPdfService _periodCloseDashboardPdfService;
    private readonly ExportFixedAssetCipPeriodCloseDashboardExcelService _periodCloseDashboardExcelService;
    private readonly IFixedAssetCipProjectBudgetService _budgetService;
    private readonly IFixedAssetCipBudgetDashboardService _budgetDashboardService;
    private readonly IFixedAssetCipBudgetAlertService _budgetAlertService;
    private readonly IFixedAssetCipBudgetAlertDashboardService _budgetAlertDashboardService;
    private readonly ExportFixedAssetCipBudgetAlertDashboardPdfService _budgetAlertDashboardPdfService;
    private readonly ExportFixedAssetCipBudgetAlertDashboardExcelService _budgetAlertDashboardExcelService;
    private readonly IFixedAssetCipBudgetAlertEscalationService _budgetAlertEscalationService;
    private readonly IFixedAssetCipBudgetNotificationSettingsService _budgetNotificationSettingsService;
    private readonly IFixedAssetCipBudgetAlertNotificationHistoryService _budgetAlertNotificationHistoryService;
    private readonly IFixedAssetCipBudgetAlertNotificationDashboardService _notificationDashboardService;
    private readonly ExportFixedAssetCipBudgetAlertNotificationDashboardPdfService _notificationDashboardPdfExportService;
    private readonly ExportFixedAssetCipBudgetAlertNotificationDashboardExcelService _notificationDashboardExcelExportService;
    private readonly IFixedAssetCipBudgetForecastService _budgetForecastService;
    private readonly IFixedAssetCipBudgetForecastDashboardService _budgetForecastDashboardService;
    private readonly ExportFixedAssetCipBudgetForecastDashboardPdfService _budgetForecastDashboardPdfExportService;
    private readonly ExportFixedAssetCipBudgetForecastDashboardExcelService _budgetForecastDashboardExcelExportService;
    private readonly IFixedAssetCipBudgetForecastAccuracyService _budgetForecastAccuracyService;
    private readonly IFixedAssetCipBudgetForecastAccuracyDashboardService _forecastAccuracyDashboardService;
    private readonly ExportFixedAssetCipBudgetForecastAccuracyDashboardPdfService _forecastAccuracyDashboardPdfExportService;
    private readonly ExportFixedAssetCipBudgetForecastAccuracyDashboardExcelService _forecastAccuracyDashboardExcelExportService;
    private readonly IFixedAssetCipBudgetForecastTrendService _budgetForecastTrendService;
    private readonly IFixedAssetCipBudgetForecastRiskService _budgetForecastRiskService;
    private readonly IFixedAssetCipBudgetForecastRiskDashboardService _budgetForecastRiskDashboardService;
    private readonly ExportFixedAssetCipBudgetForecastRiskDashboardPdfService _budgetForecastRiskDashboardPdfExportService;
    private readonly ExportFixedAssetCipBudgetForecastRiskDashboardExcelService _budgetForecastRiskDashboardExcelExportService;
    private readonly IFixedAssetCipPortfolioDashboardService _portfolioDashboardService;
    private readonly ExportFixedAssetCipPortfolioDashboardPdfService _portfolioDashboardPdfExportService;
    private readonly ExportFixedAssetCipPortfolioDashboardExcelService _portfolioDashboardExcelExportService;
    private readonly IFixedAssetCipProjectDocumentService _projectDocumentService;

    public FixedAssetCipController(
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        CreateFixedAssetCipProjectService createProjectService,
        GetFixedAssetCipProjectsService getProjectsService,
        CreateFixedAssetCipCostService createCostService,
        GetFixedAssetCipCostsService getCostsService,
        CompleteFixedAssetCipProjectService completeProjectService,
        CancelFixedAssetCipProjectService cancelProjectService,
        CapitalizeFixedAssetCipProjectService capitalizeFixedAssetCipProjectService,
        IFixedAssetCipReportingService cipReportingService,
        IFixedAssetCipCapitalizationApprovalService cipApprovalService,
        IFixedAssetCipCapitalizationAuditReportingService cipAuditReportingService,
        IFixedAssetCipFinancialReconciliationService cipFinancialReconciliationService,
        IFixedAssetCipReconciliationDashboardService cipReconciliationDashboardService,
        IFixedAssetCipPeriodCloseValidationService cipPeriodCloseValidationService,
        IFixedAssetCipPeriodCloseService cipPeriodCloseService,
        IFixedAssetCipPeriodCloseAuditService cipPeriodCloseAuditService,
        IFixedAssetCipPeriodReopeningService reopeningService,
        IFixedAssetCipPeriodRecloseService recloseService,
        IFixedAssetCipPeriodCloseReportingService periodCloseReportingService,
        ExportFixedAssetCipPeriodClosePdfService periodClosePdfService,
        ExportFixedAssetCipPeriodCloseExcelService periodCloseExcelService,
        IFixedAssetCipPeriodCloseDashboardService periodCloseDashboardService,
        ExportFixedAssetCipPeriodCloseDashboardPdfService periodCloseDashboardPdfService,
        ExportFixedAssetCipPeriodCloseDashboardExcelService periodCloseDashboardExcelService,
        IFixedAssetCipProjectBudgetService budgetService,
        IFixedAssetCipBudgetDashboardService budgetDashboardService,
        IFixedAssetCipBudgetAlertService budgetAlertService,
        IFixedAssetCipBudgetAlertDashboardService budgetAlertDashboardService,
        ExportFixedAssetCipBudgetAlertDashboardPdfService budgetAlertDashboardPdfService,
        ExportFixedAssetCipBudgetAlertDashboardExcelService budgetAlertDashboardExcelService,
        IFixedAssetCipBudgetAlertEscalationService budgetAlertEscalationService,
        IFixedAssetCipBudgetNotificationSettingsService budgetNotificationSettingsService,
        IFixedAssetCipBudgetAlertNotificationHistoryService budgetAlertNotificationHistoryService,
        IFixedAssetCipBudgetAlertNotificationDashboardService notificationDashboardService,
        ExportFixedAssetCipBudgetAlertNotificationDashboardPdfService notificationDashboardPdfExportService,
        ExportFixedAssetCipBudgetAlertNotificationDashboardExcelService notificationDashboardExcelExportService,
        IFixedAssetCipBudgetForecastService budgetForecastService,
        IFixedAssetCipBudgetForecastDashboardService budgetForecastDashboardService,
        ExportFixedAssetCipBudgetForecastDashboardPdfService budgetForecastDashboardPdfExportService,
        ExportFixedAssetCipBudgetForecastDashboardExcelService budgetForecastDashboardExcelExportService,
        IFixedAssetCipBudgetForecastAccuracyService budgetForecastAccuracyService,
        IFixedAssetCipBudgetForecastAccuracyDashboardService forecastAccuracyDashboardService,
        ExportFixedAssetCipBudgetForecastAccuracyDashboardPdfService forecastAccuracyDashboardPdfExportService,
        ExportFixedAssetCipBudgetForecastAccuracyDashboardExcelService forecastAccuracyDashboardExcelExportService,
        IFixedAssetCipBudgetForecastTrendService budgetForecastTrendService,
        IFixedAssetCipBudgetForecastRiskService budgetForecastRiskService,
        IFixedAssetCipBudgetForecastRiskDashboardService budgetForecastRiskDashboardService,
        ExportFixedAssetCipBudgetForecastRiskDashboardPdfService budgetForecastRiskDashboardPdfExportService,
        ExportFixedAssetCipBudgetForecastRiskDashboardExcelService budgetForecastRiskDashboardExcelExportService,
        IFixedAssetCipPortfolioDashboardService portfolioDashboardService,
        ExportFixedAssetCipPortfolioDashboardPdfService portfolioDashboardPdfExportService,
        ExportFixedAssetCipPortfolioDashboardExcelService portfolioDashboardExcelExportService,
        IFixedAssetCipProjectDocumentService projectDocumentService
    )
    {
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _createProjectService = createProjectService;
        _getProjectsService = getProjectsService;
        _createCostService = createCostService;
        _getCostsService = getCostsService;
        _completeProjectService = completeProjectService;
        _cancelProjectService = cancelProjectService;
        _capitalizeFixedAssetCipProjectService = capitalizeFixedAssetCipProjectService;
        _cipReportingService = cipReportingService;
        _cipApprovalService = cipApprovalService;
        _cipAuditReportingService = cipAuditReportingService;
        _cipFinancialReconciliationService = cipFinancialReconciliationService;
        _cipReconciliationDashboardService = cipReconciliationDashboardService;
        _cipPeriodCloseValidationService = cipPeriodCloseValidationService;
        _cipPeriodCloseService = cipPeriodCloseService;
        _cipPeriodCloseAuditService = cipPeriodCloseAuditService;
        _reopeningService = reopeningService;
        _recloseService = recloseService;
        _periodCloseReportingService = periodCloseReportingService;
        _periodClosePdfService = periodClosePdfService;
        _periodCloseExcelService = periodCloseExcelService;
        _periodCloseDashboardService = periodCloseDashboardService;
        _periodCloseDashboardPdfService = periodCloseDashboardPdfService;
        _periodCloseDashboardExcelService = periodCloseDashboardExcelService;
        _budgetService = budgetService;
        _budgetDashboardService = budgetDashboardService;
        _budgetAlertService = budgetAlertService;
        _budgetAlertDashboardService = budgetAlertDashboardService;
        _budgetAlertDashboardPdfService = budgetAlertDashboardPdfService;
        _budgetAlertDashboardExcelService = budgetAlertDashboardExcelService;
        _budgetAlertEscalationService = budgetAlertEscalationService;
        _budgetNotificationSettingsService = budgetNotificationSettingsService;
        _budgetAlertNotificationHistoryService = budgetAlertNotificationHistoryService;
        _notificationDashboardService = notificationDashboardService;
        _notificationDashboardPdfExportService = notificationDashboardPdfExportService;
        _notificationDashboardExcelExportService = notificationDashboardExcelExportService;
        _budgetForecastService = budgetForecastService;
        _budgetForecastDashboardService = budgetForecastDashboardService;
        _budgetForecastDashboardPdfExportService = budgetForecastDashboardPdfExportService;
        _budgetForecastDashboardExcelExportService = budgetForecastDashboardExcelExportService;
        _budgetForecastAccuracyService = budgetForecastAccuracyService;
        _forecastAccuracyDashboardService = forecastAccuracyDashboardService;
        _forecastAccuracyDashboardPdfExportService = forecastAccuracyDashboardPdfExportService;
        _forecastAccuracyDashboardExcelExportService = forecastAccuracyDashboardExcelExportService;
        _budgetForecastTrendService = budgetForecastTrendService;
        _budgetForecastRiskService = budgetForecastRiskService;
        _budgetForecastRiskDashboardService = budgetForecastRiskDashboardService;
        _budgetForecastRiskDashboardPdfExportService = budgetForecastRiskDashboardPdfExportService;
        _budgetForecastRiskDashboardExcelExportService = budgetForecastRiskDashboardExcelExportService;
        _portfolioDashboardService = portfolioDashboardService;
        _portfolioDashboardPdfExportService = portfolioDashboardPdfExportService;
        _portfolioDashboardExcelExportService = portfolioDashboardExcelExportService;
        _projectDocumentService = projectDocumentService;
    }

    private bool TryGetContext(
           out Guid tenantId,
           out Guid companyId,
           out Guid userId)
    {
        tenantId = Guid.Empty;
        companyId = Guid.Empty;
        userId = Guid.Empty;

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return false;

        tenantId = _tenantContext.TenantId!.Value;
        companyId = _companyContext.CompanyId!.Value;

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        return Guid.TryParse(userIdClaim, out userId);
    }

    [HttpPost("projects")]
    public async Task<IActionResult> CreateProject(
        [FromBody] CreateFixedAssetCipProjectRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("Tenant or company context is missing.");

        var result = await _createProjectService.ExecuteAsync(
            tenantId,
            companyId,
            request,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetProjectById),
            new { projectId = result.Id },
            result);
    }

    [HttpGet("projects")]
    public async Task<IActionResult> GetProjects(
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("Tenant or company context is missing.");

        var result = await _getProjectsService.GetAllAsync(
            tenantId,
            companyId,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("projects/{projectId:guid}")]
    public async Task<IActionResult> GetProjectById(
        Guid projectId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("Tenant or company context is missing.");

        var result = await _getProjectsService.GetByIdAsync(
            tenantId,
            companyId,
            projectId,
            cancellationToken);

        if (result is null)
            return NotFound("CIP project was not found.");

        return Ok(result);
    }

    [HttpPost("projects/{projectId:guid}/costs")]
    public async Task<IActionResult> AddCost(
        Guid projectId,
        [FromBody] CreateFixedAssetCipCostRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("Tenant or company context is missing.");

        var result = await _createCostService.ExecuteAsync(
            tenantId,
            companyId,
            projectId,
            request,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("projects/{projectId:guid}/costs")]
    public async Task<IActionResult> GetProjectCosts(
        Guid projectId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("Tenant or company context is missing.");

        var result = await _getCostsService.ExecuteAsync(
            tenantId,
            companyId,
            projectId,
            cancellationToken);

        return Ok(result);
    }

    [HttpPost("projects/{projectId:guid}/complete")]
    public async Task<IActionResult> CompleteProject(
        Guid projectId,
        [FromQuery] DateTime actualCompletionDateUtc,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("Tenant or company context is missing.");

        var result = await _completeProjectService.ExecuteAsync(
            tenantId,
            companyId,
            projectId,
            actualCompletionDateUtc,
            cancellationToken);

        return Ok(result);
    }

    [HttpPost("projects/{projectId:guid}/cancel")]
    public async Task<IActionResult> CancelProject(
        Guid projectId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("Tenant or company context is missing.");

        var result = await _cancelProjectService.ExecuteAsync(
            tenantId,
            companyId,
            projectId,
            cancellationToken);

        return Ok(result);
    }


    [HttpPost("projects/{projectId:guid}/capitalize")]
    public async Task<ActionResult<FixedAssetResponse>> CapitalizeProject(
        Guid projectId,
        [FromBody] CapitalizeFixedAssetCipProjectRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return Unauthorized();

        var capitalizationRequest = request with
        {
            ProjectId = projectId
        };

        var result = await _capitalizeFixedAssetCipProjectService.ExecuteAsync(
            tenantId,
            companyId,
            userId,
            capitalizationRequest,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("reports/projects")]
    public async Task<IActionResult> GetCipProjectReports(
    [FromQuery] string? status,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("Tenant or company context is missing.");

        var result = await _cipReportingService.GetProjectsAsync(
            tenantId,
            companyId,
            status,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("reports/projects/{projectId:guid}/costs")]
    public async Task<IActionResult> GetCipProjectCostReport(
        Guid projectId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("Tenant or company context is missing.");

        try
        {
            var result = await _cipReportingService.GetProjectCostsAsync(
                tenantId,
                companyId,
                projectId,
                cancellationToken);

            return Ok(result);
        }
        catch (InvalidOperationException)
        {
            return NotFound("CIP project was not found.");
        }
    }

    [HttpPost("projects/{projectId:guid}/capitalization-approval")]
    public async Task<IActionResult> RequestCapitalizationApproval(
    Guid projectId,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return BadRequest("Tenant, company, or user context is missing.");

        try
        {
            var request = new RequestFixedAssetCipCapitalizationApprovalRequest(projectId);

            var result = await _cipApprovalService.RequestApprovalAsync(
                tenantId,
                companyId,
                userId,
                request,
                cancellationToken);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("capitalization-approvals/{approvalId:guid}/approve")]
    public async Task<IActionResult> ApproveCapitalization(
    Guid approvalId,
    [FromBody] ReviewFixedAssetCipCapitalizationApprovalRequest request,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return BadRequest("Tenant, company, or user context is missing.");

        try
        {
            var result = await _cipApprovalService.ApproveAsync(
                tenantId,
                companyId,
                userId,
                approvalId,
                request,
                cancellationToken);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("capitalization-approvals/{approvalId:guid}/reject")]
    public async Task<IActionResult> RejectCapitalization(
    Guid approvalId,
    [FromBody] ReviewFixedAssetCipCapitalizationApprovalRequest request,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return BadRequest("Tenant, company, or user context is missing.");

        try
        {
            var result = await _cipApprovalService.RejectAsync(
                tenantId,
                companyId,
                userId,
                approvalId,
                request,
                cancellationToken);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("projects/{projectId:guid}/capitalization-approvals")]
    public async Task<IActionResult> GetCapitalizationApprovals(
    Guid projectId,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("Tenant or company context is missing.");

        try
        {
            var result = await _cipApprovalService.GetByProjectAsync(
                tenantId,
                companyId,
                projectId,
                cancellationToken);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpGet("projects/{projectId:guid}/capitalization-audit")]
    public async Task<IActionResult> GetCapitalizationAudit(
    Guid projectId,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("Tenant or company context is missing.");

        try
        {
            var result = await _cipAuditReportingService.GetProjectAuditAsync(
                tenantId,
                companyId,
                projectId,
                cancellationToken);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }


    [HttpGet("projects/{projectId:guid}/financial-reconciliation")]
    public async Task<IActionResult> GetFinancialReconciliation(
        Guid projectId,
        [FromQuery] Guid accountingBookId,
        [FromQuery] Guid fiscalPeriodId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(
            out var tenantId,
            out var companyId,
            out _))
        {
            return BadRequest(
                "Tenant or company context is missing.");
        }

        if (accountingBookId == Guid.Empty ||
            fiscalPeriodId == Guid.Empty)
        {
            return BadRequest(
                "Accounting book ID and fiscal period ID are required.");
        }

        try
        {
            var result =
                await _cipFinancialReconciliationService.ReconcileProjectAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    fiscalPeriodId,
                    projectId,
                    cancellationToken);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }


    [HttpGet("reports/reconciliation-dashboard")]
    public async Task<IActionResult> GetReconciliationDashboard(
        [FromQuery] Guid accountingBookId,
        [FromQuery] Guid fiscalPeriodId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(
            out var tenantId,
            out var companyId,
            out _))
        {
            return BadRequest(
                "Tenant or company context is missing.");
        }

        if (accountingBookId == Guid.Empty ||
            fiscalPeriodId == Guid.Empty)
        {
            return BadRequest(
                "Accounting book ID and fiscal period ID are required.");
        }

        var result =
            await _cipReconciliationDashboardService.GetDashboardAsync(
                tenantId,
                companyId,
                accountingBookId,
                fiscalPeriodId,
                cancellationToken);

        return Ok(result);
    }


    [HttpGet("period-close/validate")]
    public async Task<IActionResult> ValidatePeriodClose(
        [FromQuery] Guid accountingBookId,
        [FromQuery] Guid fiscalPeriodId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(
            out var tenantId,
            out var companyId,
            out _))
        {
            return BadRequest(
                "Tenant or company context is missing.");
        }

        if (accountingBookId == Guid.Empty ||
            fiscalPeriodId == Guid.Empty)
        {
            return BadRequest(
                "Accounting book ID and fiscal period ID are required.");
        }

        try
        {
            var result =
                await _cipPeriodCloseValidationService.ValidatePeriodCloseAsync(
                    tenantId,
                    companyId,
                    accountingBookId,
                    fiscalPeriodId,
                    cancellationToken);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    [HttpPost("period-close")]
    public async Task<IActionResult> ClosePeriod(
        [FromBody] CloseFixedAssetCipPeriodRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return BadRequest("Tenant or company context is missing.");

        try
        {
            var result = await _cipPeriodCloseService.ClosePeriodAsync(
                tenantId,
                companyId,
                userId,
                request,
                cancellationToken);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("period-close")]
    public async Task<IActionResult> GetPeriodClose(
        [FromQuery] Guid accountingBookId,
        [FromQuery] Guid fiscalPeriodId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("Tenant or company context is missing.");

        var result = await _cipPeriodCloseService.GetCloseAsync(
            tenantId,
            companyId,
            accountingBookId,
            fiscalPeriodId,
            cancellationToken);

        if (result is null)
            return NotFound("No CIP period close record was found.");

        return Ok(result);
    }

    [HttpGet("period-close/audit")]
    public async Task<IActionResult> GetPeriodCloseAudit(
        [FromQuery] Guid accountingBookId,
        [FromQuery] Guid fiscalPeriodId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("Tenant or company context is missing.");

        var result = await _cipPeriodCloseAuditService.GetHistoryAsync(
            tenantId,
            companyId,
            accountingBookId,
            fiscalPeriodId,
            cancellationToken);

        return Ok(result);
    }

    [HttpPost("period-close/reopening-requests")]
    public async Task<IActionResult> RequestPeriodReopening(
    [FromBody] RequestFixedAssetCipPeriodReopeningRequest request,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return BadRequest("Tenant or company context is missing.");

        try
        {
            var result = await _reopeningService.RequestReopeningAsync(
                tenantId,
                companyId,
                userId,
                request,
                cancellationToken);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [Authorize(Roles = "CompanyAdmin")]
    [HttpPost("period-close/reopening-requests/{requestId:guid}/approve")]
    public async Task<IActionResult> ApprovePeriodReopening(
        Guid requestId,
        [FromBody] ReviewFixedAssetCipPeriodReopeningRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return BadRequest("Tenant or company context is missing.");

        try
        {
            var result = await _reopeningService.ApproveRequestAsync(
                tenantId,
                companyId,
                userId,
                requestId,
                request,
                cancellationToken);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [Authorize(Roles = "CompanyAdmin")]
    [HttpPost("period-close/reopening-requests/{requestId:guid}/reject")]
    public async Task<IActionResult> RejectPeriodReopening(
        Guid requestId,
        [FromBody] ReviewFixedAssetCipPeriodReopeningRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return BadRequest("Tenant or company context is missing.");

        try
        {
            var result = await _reopeningService.RejectRequestAsync(
                tenantId,
                companyId,
                userId,
                requestId,
                request,
                cancellationToken);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [Authorize(Roles = "CompanyAdmin")]
    [HttpPost("period-close/reopening-requests/{requestId:guid}/execute")]
    public async Task<IActionResult> ExecutePeriodReopening(
        Guid requestId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return BadRequest("Tenant or company context is missing.");

        try
        {
            var result = await _reopeningService.ExecuteReopeningAsync(
                tenantId,
                companyId,
                userId,
                requestId,
                cancellationToken);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [Authorize(Roles = "CompanyAdmin")]
    [HttpPost("period-close/reclose")]
    public async Task<IActionResult> ReclosePeriod(
    [FromBody] RecloseFixedAssetCipPeriodRequest request,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return BadRequest("Tenant or company context is missing.");

        try
        {
            var result = await _recloseService.ReclosePeriodAsync(
                tenantId,
                companyId,
                userId,
                request,
                cancellationToken);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("period-close/reopening-requests")]
    public async Task<IActionResult> GetPeriodReopeningRequests(
    [FromQuery] Guid accountingBookId,
    [FromQuery] Guid fiscalPeriodId,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("Tenant or company context is missing.");

        try
        {
            var result = await _reopeningService.GetRequestsAsync(
                tenantId,
                companyId,
                accountingBookId,
                fiscalPeriodId,
                cancellationToken);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("period-close/report")]
    public async Task<IActionResult> GetPeriodCloseReport(
    [FromQuery] Guid accountingBookId,
    [FromQuery] Guid fiscalPeriodId,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("Tenant or company context is missing.");

        try
        {
            var report = await _periodCloseReportingService.GetPeriodCloseReportAsync(
                tenantId,
                companyId,
                accountingBookId,
                fiscalPeriodId,
                cancellationToken);

            if (report is null)
                return NotFound("CIP period close record was not found.");

            return Ok(report);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("period-close/report/pdf")]
    public async Task<IActionResult> ExportPeriodCloseReportPdf(
    [FromQuery] Guid accountingBookId,
    [FromQuery] Guid fiscalPeriodId,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("Tenant or company context is missing.");

        try
        {
            var pdf = await _periodClosePdfService.ExecuteAsync(
                tenantId,
                companyId,
                accountingBookId,
                fiscalPeriodId,
                cancellationToken);

            var fileName =
                $"CIP-Period-Close-{fiscalPeriodId:N}.pdf";

            return File(pdf, "application/pdf", fileName);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("period-close/report/excel")]
    public async Task<IActionResult> ExportPeriodCloseReportExcel(
    [FromQuery] Guid accountingBookId,
    [FromQuery] Guid fiscalPeriodId,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("Tenant or company context is missing.");

        try
        {
            var excel = await _periodCloseExcelService.ExecuteAsync(
                tenantId,
                companyId,
                accountingBookId,
                fiscalPeriodId,
                cancellationToken);

            var fileName =
                $"CIP-Period-Close-{fiscalPeriodId:N}.xlsx";

            return File(
                excel,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("period-close/dashboard")]
    public async Task<IActionResult> GetPeriodCloseDashboard(
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("Tenant or company context is missing.");

        var dashboard = await _periodCloseDashboardService.GetDashboardAsync(
            tenantId,
            companyId,
            cancellationToken);

        return Ok(dashboard);
    }

    [HttpGet("period-close/dashboard/pdf")]
    public async Task<IActionResult> ExportPeriodCloseDashboardPdf(
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("Tenant or company context is missing.");

        var pdf = await _periodCloseDashboardPdfService.ExecuteAsync(
            tenantId,
            companyId,
            cancellationToken);

        var fileName =
            $"CIP_Period_Close_Dashboard_{DateTime.UtcNow:yyyyMMdd_HHmmss}.pdf";

        return File(pdf, "application/pdf", fileName);
    }

    [HttpGet("period-close/dashboard/excel")]
    public async Task<IActionResult> ExportPeriodCloseDashboardExcel(
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("Tenant or company context is missing.");

        var excel = await _periodCloseDashboardExcelService.ExecuteAsync(
            tenantId,
            companyId,
            cancellationToken);

        var fileName =
            $"CIP_Period_Close_Dashboard_{DateTime.UtcNow:yyyyMMdd_HHmmss}.xlsx";

        return File(
            excel,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            fileName);
    }

    [HttpPut("projects/{projectId:guid}/budget")]
    public async Task<IActionResult> SetProjectBudget(
    Guid projectId,
    [FromBody] SetFixedAssetCipProjectBudgetRequest request,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(
            out var tenantId,
            out var companyId,
            out var userId))
        {
            return BadRequest("Tenant, company, or user context is missing.");
        }

        try
        {
            var result = await _budgetService.SetBudgetAsync(
                tenantId,
                companyId,
                userId,
                projectId,
                request.ApprovedBudget,
                cancellationToken);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("projects/{projectId:guid}/budget")]
    public async Task<IActionResult> GetProjectBudget(
    Guid projectId,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(
            out var tenantId,
            out var companyId,
            out _))
        {
            return BadRequest("Tenant or company context is missing.");
        }

        try
        {
            var result = await _budgetService.GetBudgetAsync(
                tenantId,
                companyId,
                projectId,
                cancellationToken);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpGet("budget/dashboard")]
    public async Task<IActionResult> GetBudgetDashboard(
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(
            out var tenantId,
            out var companyId,
            out _))
        {
            return BadRequest("Tenant or company context is missing.");
        }

        var dashboard = await _budgetDashboardService.GetDashboardAsync(
            tenantId,
            companyId,
            cancellationToken);

        return Ok(dashboard);
    }

    [HttpPost("budget/alerts/generate")]
    public async Task<IActionResult> GenerateBudgetAlerts(
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("Tenant or company context is missing.");

        var alerts = await _budgetAlertService.GenerateAlertsAsync(
            tenantId,
            companyId,
            cancellationToken);

        return Ok(alerts);
    }

    [HttpGet("projects/{projectId:guid}/budget/alerts")]
    public async Task<IActionResult> GetProjectBudgetAlerts(
        Guid projectId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("Tenant or company context is missing.");

        var alerts = await _budgetAlertService.GetProjectAlertsAsync(
            tenantId,
            companyId,
            projectId,
            cancellationToken);

        return Ok(alerts);
    }

    [HttpPost("budget/alerts/{alertId:guid}/acknowledge")]
    public async Task<IActionResult> AcknowledgeBudgetAlert(
        Guid alertId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(
            out var tenantId,
            out var companyId,
            out var userId))
        {
            return BadRequest("Tenant, company, or user context is missing.");
        }

        try
        {
            var result = await _budgetAlertService.AcknowledgeAlertAsync(
                tenantId,
                companyId,
                userId,
                alertId,
                cancellationToken);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("budget/alerts/dashboard")]
    public async Task<IActionResult> GetBudgetAlertDashboard(
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(
            out var tenantId,
            out var companyId,
            out _))
        {
            return BadRequest("Tenant or company context is missing.");
        }

        var dashboard = await _budgetAlertDashboardService.GetDashboardAsync(
            tenantId,
            companyId,
            cancellationToken);

        return Ok(dashboard);
    }

    [HttpGet("budget/alerts/dashboard/pdf")]
    public async Task<IActionResult> ExportBudgetAlertDashboardPdf(
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(
            out var tenantId,
            out var companyId,
            out _))
        {
            return BadRequest("Tenant or company context is missing.");
        }

        var pdf = await _budgetAlertDashboardPdfService.ExecuteAsync(
            tenantId,
            companyId,
            cancellationToken);

        var fileName =
            $"CIP_Budget_Alert_Dashboard_{DateTime.UtcNow:yyyyMMdd_HHmmss}.pdf";

        return File(pdf, "application/pdf", fileName);
    }

    [HttpGet("budget/alerts/dashboard/excel")]
    public async Task<IActionResult> ExportBudgetAlertDashboardExcel(
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return Unauthorized();

        var excel = await _budgetAlertDashboardExcelService.ExecuteAsync(
            tenantId,
            companyId,
            cancellationToken);

        var fileName = $"CIP-Budget-Alert-Dashboard-{DateTime.UtcNow:yyyyMMddHHmmss}.xlsx";

        return File(
            excel,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            fileName);
    }

    [HttpPost("budget/alerts/escalate")]
    public async Task<IActionResult> EscalateBudgetAlerts(
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return Unauthorized();

        var count = await _budgetAlertEscalationService
            .EscalateOverdueAlertsAsync(
                tenantId,
                companyId,
                TimeSpan.FromHours(24),
                cancellationToken);

        return Ok(new
        {
            EscalatedCount = count,
            EscalationIntervalHours = 24,
            GeneratedAtUtc = DateTime.UtcNow
        });
    }

    [HttpPost("budget/alerts/{alertId}/resolve")]
    public async Task<IActionResult> ResolveBudgetAlert(
    Guid alertId,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return Unauthorized();

        try
        {
            var result = await _budgetAlertService.ResolveAlertAsync(
                tenantId,
                companyId,
                userId,
                alertId,
                cancellationToken);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    [HttpGet("budget/notifications/settings")]
    public async Task<IActionResult> GetBudgetNotificationSettings(
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return Unauthorized();

        var result = await _budgetNotificationSettingsService.GetAsync(
            tenantId, companyId, cancellationToken);

        return Ok(result);
    }

    [HttpPut("budget/notifications/settings")]
    public async Task<IActionResult> UpdateBudgetNotificationSettings(
        [FromBody] UpdateCipBudgetNotificationSettingsRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return Unauthorized();

        try
        {
            var result = await _budgetNotificationSettingsService.UpdateAsync(
                tenantId,
                companyId,
                request.Enabled,
                request.RecipientUserIds,
                cancellationToken);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("budget/alerts/{alertId:guid}/notifications/history")]
    public async Task<IActionResult> GetBudgetAlertNotificationHistory(
    Guid alertId,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return Unauthorized();

        try
        {
            var result = await _budgetAlertNotificationHistoryService.GetHistoryAsync(
                tenantId,
                companyId,
                alertId,
                cancellationToken);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("budget/notifications/dashboard")]
    public async Task<IActionResult> GetBudgetNotificationDashboard(
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return Unauthorized();

        try
        {
            var result = await _notificationDashboardService.GetDashboardAsync(
                tenantId,
                companyId,
                cancellationToken);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("budget/notifications/dashboard/pdf")]
    public async Task<IActionResult> ExportBudgetNotificationDashboardPdf(
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return Unauthorized();

        var pdf = await _notificationDashboardPdfExportService.ExecuteAsync(
            tenantId,
            companyId,
            cancellationToken);

        return File(
            pdf,
            "application/pdf",
            $"CIP-Budget-Notification-Dashboard-{DateTime.UtcNow:yyyyMMddHHmmss}.pdf");
    }

    [HttpGet("budget/notifications/dashboard/excel")]
    public async Task<IActionResult> ExportBudgetNotificationDashboardExcel(
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return Unauthorized();

        var excel = await _notificationDashboardExcelExportService.ExecuteAsync(
            tenantId,
            companyId,
            cancellationToken);

        return File(
            excel,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"CIP-Budget-Notification-Dashboard-{DateTime.UtcNow:yyyyMMddHHmmss}.xlsx");
    }

    [HttpGet("projects/{projectId:guid}/budget/forecast")]
    public async Task<IActionResult> GetBudgetForecast(
    Guid projectId,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return Unauthorized();

        try
        {
            var result = await _budgetForecastService.ForecastProjectAsync(
                tenantId,
                companyId,
                projectId,
                cancellationToken);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("budget/forecast/dashboard")]
    public async Task<IActionResult> GetBudgetForecastDashboard(
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return Unauthorized();

        try
        {
            var result = await _budgetForecastDashboardService.GetDashboardAsync(
                tenantId,
                companyId,
                cancellationToken);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("budget/forecast/dashboard/pdf")]
    public async Task<IActionResult> ExportBudgetForecastDashboardPdf(
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return Unauthorized();

        var pdf = await _budgetForecastDashboardPdfExportService.ExecuteAsync(
            tenantId,
            companyId,
            cancellationToken);

        return File(
            pdf,
            "application/pdf",
            $"CIP-Budget-Forecast-Dashboard-{DateTime.UtcNow:yyyyMMddHHmmss}.pdf");
    }

    [HttpGet("budget/forecast/dashboard/excel")]
    public async Task<IActionResult> ExportBudgetForecastDashboardExcel(
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return Unauthorized();

        var excel = await _budgetForecastDashboardExcelExportService.ExecuteAsync(
            tenantId,
            companyId,
            cancellationToken);

        return File(
            excel,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"CIP-Budget-Forecast-Dashboard-{DateTime.UtcNow:yyyyMMddHHmmss}.xlsx");
    }

    [HttpGet("projects/{projectId:guid}/budget/forecast/accuracy")]
    public async Task<IActionResult> GetBudgetForecastAccuracy(
        Guid projectId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return Unauthorized();

        try
        {
            var result = await _budgetForecastAccuracyService
                .GetProjectAccuracyAsync(
                    tenantId,
                    companyId,
                    projectId,
                    cancellationToken);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("budget/forecast/accuracy/dashboard")]
    public async Task<IActionResult> GetBudgetForecastAccuracyDashboard(
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return Unauthorized();

        var result = await _forecastAccuracyDashboardService.GetDashboardAsync(
            tenantId,
            companyId,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("budget/forecast/accuracy/dashboard/pdf")]
    public async Task<IActionResult> ExportBudgetForecastAccuracyDashboardPdf(
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return Unauthorized();

        var pdf = await _forecastAccuracyDashboardPdfExportService.ExecuteAsync(
            tenantId,
            companyId,
            cancellationToken);

        return File(
            pdf,
            "application/pdf",
            $"CIP-Budget-Forecast-Accuracy-Dashboard-{DateTime.UtcNow:yyyyMMddHHmmss}.pdf");
    }

    [HttpGet("budget/forecast/accuracy/dashboard/excel")]
    public async Task<IActionResult> ExportBudgetForecastAccuracyDashboardExcel(
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return Unauthorized();

        var excel = await _forecastAccuracyDashboardExcelExportService.ExecuteAsync(
            tenantId,
            companyId,
            cancellationToken);

        return File(
            excel,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"CIP-Budget-Forecast-Accuracy-Dashboard-{DateTime.UtcNow:yyyyMMddHHmmss}.xlsx");
    }

    [HttpGet("projects/{projectId:guid}/budget/forecast/trend")]
    public async Task<IActionResult> GetBudgetForecastTrend(
        Guid projectId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return Unauthorized();

        try
        {
            var result = await _budgetForecastTrendService.GetProjectTrendAsync(
                tenantId,
                companyId,
                projectId,
                cancellationToken);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("projects/{projectId:guid}/budget/forecast/risk")]
    public async Task<IActionResult> AssessBudgetForecastRisk(
        Guid projectId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return Unauthorized();

        try
        {
            var result = await _budgetForecastRiskService.AssessProjectRiskAsync(
                tenantId,
                companyId,
                projectId,
                cancellationToken);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("budget/forecast/risk/dashboard")]
    public async Task<IActionResult> GetBudgetForecastRiskDashboard(
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return Unauthorized();

        try
        {
            var result = await _budgetForecastRiskDashboardService.GetDashboardAsync(
                tenantId,
                companyId,
                cancellationToken);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("budget/forecast/risk/dashboard/pdf")]
    public async Task<IActionResult> ExportBudgetForecastRiskDashboardPdf(
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return Unauthorized();

        var pdf = await _budgetForecastRiskDashboardPdfExportService.ExecuteAsync(
            tenantId,
            companyId,
            cancellationToken);

        return File(
            pdf,
            "application/pdf",
            $"CIP-Budget-Forecast-Risk-Dashboard-{DateTime.UtcNow:yyyyMMddHHmmss}.pdf");
    }

    [HttpGet("budget/forecast/risk/dashboard/excel")]
    public async Task<IActionResult> ExportBudgetForecastRiskDashboardExcel(
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return Unauthorized();

        var excel = await _budgetForecastRiskDashboardExcelExportService.ExecuteAsync(
            tenantId,
            companyId,
            cancellationToken);

        return File(
            excel,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"CIP-Budget-Forecast-Risk-Dashboard-{DateTime.UtcNow:yyyyMMddHHmmss}.xlsx");
    }

    [HttpGet("portfolio/dashboard")]
    public async Task<IActionResult> GetPortfolioDashboard(
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return Unauthorized();

        try
        {
            var result = await _portfolioDashboardService.GetDashboardAsync(
                tenantId,
                companyId,
                cancellationToken);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("portfolio/dashboard/pdf")]
    public async Task<IActionResult> ExportPortfolioDashboardPdf(
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return Unauthorized();

        var pdf = await _portfolioDashboardPdfExportService.ExecuteAsync(
            tenantId,
            companyId,
            cancellationToken);

        return File(
            pdf,
            "application/pdf",
            $"CIP-Portfolio-Dashboard-{DateTime.UtcNow:yyyyMMddHHmmss}.pdf");
    }

    [HttpGet("portfolio/dashboard/excel")]
    public async Task<IActionResult> ExportPortfolioDashboardExcel(
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return Unauthorized();

        var excel = await _portfolioDashboardExcelExportService.ExecuteAsync(
            tenantId,
            companyId,
            cancellationToken);

        return File(
            excel,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"CIP-Portfolio-Dashboard-{DateTime.UtcNow:yyyyMMddHHmmss}.xlsx");
    }

    [HttpPost("projects/{projectId:guid}/documents")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadProjectDocument(
    Guid projectId,
    IFormFile file,
    [FromForm] string? description,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return Unauthorized();

        if (file == null || file.Length == 0)
            return BadRequest(new { message = "A file is required." });

        await using var stream = file.OpenReadStream();

        try
        {
            var result = await _projectDocumentService.UploadAsync(
                tenantId,
                companyId,
                projectId,
                userId,
                stream,
                file.FileName,
                file.ContentType,
                description,
                cancellationToken);

            return CreatedAtAction(
                nameof(UploadProjectDocument),
                new { projectId },
                result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("projects/{projectId:guid}/documents")]
    public async Task<IActionResult> GetProjectDocuments(
    Guid projectId,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return Unauthorized();

        try
        {
            var result = await _projectDocumentService.GetByProjectAsync(
                tenantId,
                companyId,
                projectId,
                cancellationToken);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("documents/{documentId:guid}/download")]
    public async Task<IActionResult> DownloadProjectDocument(
    Guid documentId,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return Unauthorized();

        try
        {
            var result = await _projectDocumentService.DownloadAsync(
                tenantId,
                companyId,
                documentId,
                cancellationToken);

            return File(
                result.Content,
                result.ContentType,
                result.FileName);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpDelete("documents/{documentId:guid}")]
    public async Task<IActionResult> DeleteProjectDocument(
    Guid documentId,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return Unauthorized();

        try
        {
            await _projectDocumentService.DeleteAsync(
                tenantId,
                companyId,
                documentId,
                cancellationToken);

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("documents/{documentId:guid}/versions")]
    public async Task<IActionResult> GetDocumentVersionHistory(
    Guid documentId,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return Unauthorized();

        try
        {
            var result = await _projectDocumentService.GetVersionHistoryAsync(
                tenantId,
                companyId,
                documentId,
                cancellationToken);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPost("documents/{documentId:guid}/versions")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadDocumentVersion(
    Guid documentId,
    IFormFile file,
    [FromForm] string? description,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return Unauthorized();

        if (file is null || file.Length == 0)
            return BadRequest(new { message = "A file is required." });

        await using var stream = file.OpenReadStream();

        try
        {
            var result = await _projectDocumentService.UploadNewVersionAsync(
                tenantId,
                companyId,
                documentId,
                userId,
                stream,
                file.FileName,
                file.ContentType,
                cancellationToken);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("documents/{documentId:guid}/versions/{versionNumber:int}/download")]
    public async Task<IActionResult> DownloadDocumentVersion(
    Guid documentId,
    int versionNumber,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return Unauthorized();

        try
        {
            var result = await _projectDocumentService.DownloadVersionAsync(
                tenantId,
                companyId,
                documentId,
                versionNumber,
                cancellationToken);

            return File(
                result.Content,
                result.ContentType,
                result.FileName);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}

public sealed record UpdateCipBudgetNotificationSettingsRequest(
    bool Enabled,
    IReadOnlyCollection<Guid> RecipientUserIds);
