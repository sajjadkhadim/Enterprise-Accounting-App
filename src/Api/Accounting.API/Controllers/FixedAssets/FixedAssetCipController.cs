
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
        ExportFixedAssetCipPeriodCloseDashboardExcelService periodCloseDashboardExcelService)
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
}
