
using System.Security.Claims;
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Revaluations.DTOs;
using Accounting.FixedAssets.Application.Revaluations.Services;
using Accounting.FixedAssets.Domain.Revaluations.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.FixedAssets;

[ApiController]
[Authorize]
[Route("api/fixed-assets/revaluations")]
public sealed class AssetRevaluationsController : ControllerBase
{
    private readonly CreateAssetRevaluationService _createService;
    private readonly SubmitAssetRevaluationForApprovalService _submitService;
    private readonly ApproveAssetRevaluationService _approveService;
    private readonly RejectAssetRevaluationService _rejectService;
    private readonly ReviseAssetRevaluationService _reviseService;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public AssetRevaluationsController(
        CreateAssetRevaluationService createService,
        SubmitAssetRevaluationForApprovalService submitService,
        ApproveAssetRevaluationService approveService,
        RejectAssetRevaluationService rejectService,
        ReviseAssetRevaluationService reviseService,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _createService = createService;
        _submitService = submitService;
        _approveService = approveService;
        _rejectService = rejectService;
        _reviseService = reviseService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromQuery] Guid accountingBookId,
        [FromBody] CreateAssetRevaluationRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("A tenant and company must be selected.");

        if (!TryGetUserId(out var userId))
            return Unauthorized();

        if (accountingBookId == Guid.Empty)
            return BadRequest("A valid accounting book is required.");

        var revaluationId = await _createService.ExecuteAsync(
            tenantId,
            companyId,
            accountingBookId,
            userId,
            request,
            cancellationToken);

        return Created(
            $"api/fixed-assets/revaluations/{revaluationId}",
            new { revaluationId });
    }


    [HttpGet("{revaluationId:guid}")]
    public async Task<IActionResult> GetById(
        Guid revaluationId,
        [FromQuery] Guid accountingBookId,
        [FromServices] GetAssetRevaluationService getService,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("A tenant and company must be selected.");

        if (accountingBookId == Guid.Empty || revaluationId == Guid.Empty)
            return BadRequest("Valid revaluation and accounting book IDs are required.");

        var revaluation = await getService.ExecuteAsync(
            tenantId,
            companyId,
            accountingBookId,
            revaluationId,
            cancellationToken);

        if (revaluation is null)
            return NotFound("Asset revaluation was not found.");

        return Ok(revaluation);
    }


    [HttpPost("{revaluationId:guid}/submit-for-approval")]
    public async Task<IActionResult> SubmitForApproval(
        Guid revaluationId,
        [FromQuery] Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("A tenant and company must be selected.");

        if (!TryGetUserId(out var userId))
            return Unauthorized();

        if (accountingBookId == Guid.Empty || revaluationId == Guid.Empty)
            return BadRequest("Valid revaluation and accounting book IDs are required.");

        await _submitService.ExecuteAsync(
            tenantId, companyId, accountingBookId,
            revaluationId, userId, cancellationToken);

        return Ok(new { revaluationId, status = "PendingApproval" });
    }

    [HttpPost("{revaluationId:guid}/approve")]
    public async Task<IActionResult> Approve(
        Guid revaluationId,
        [FromQuery] Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("A tenant and company must be selected.");

        if (!TryGetUserId(out var userId))
            return Unauthorized();

        if (accountingBookId == Guid.Empty || revaluationId == Guid.Empty)
            return BadRequest("Valid revaluation and accounting book IDs are required.");

        await _approveService.ExecuteAsync(
            tenantId, companyId, accountingBookId,
            revaluationId, userId, cancellationToken);

        return Ok(new { revaluationId, status = "Approved" });
    }

    [HttpPost("{revaluationId:guid}/reject")]
    public async Task<IActionResult> Reject(
        Guid revaluationId,
        [FromQuery] Guid accountingBookId,
        [FromBody] RejectAssetRevaluationRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("A tenant and company must be selected.");

        if (!TryGetUserId(out var userId))
            return Unauthorized();

        if (accountingBookId == Guid.Empty || revaluationId == Guid.Empty)
            return BadRequest("Valid revaluation and accounting book IDs are required.");

        if (request is null || string.IsNullOrWhiteSpace(request.RejectionReason))
            return BadRequest("A rejection reason is required.");

        await _rejectService.ExecuteAsync(
            tenantId,
            companyId,
            accountingBookId,
            revaluationId,
            userId,
            request.RejectionReason,
            cancellationToken);

        return Ok(new { revaluationId, status = "Rejected" });
    }

    [HttpPut("{revaluationId:guid}/revise")]
    public async Task<IActionResult> Revise(
        Guid revaluationId,
        [FromQuery] Guid accountingBookId,
        [FromBody] ReviseAssetRevaluationRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("A tenant and company must be selected.");

        if (!TryGetUserId(out var userId))
            return Unauthorized();

        if (accountingBookId == Guid.Empty || revaluationId == Guid.Empty)
            return BadRequest("Valid revaluation and accounting book IDs are required.");

        await _reviseService.ExecuteAsync(
            tenantId,
            companyId,
            accountingBookId,
            revaluationId,
            userId,
            request,
            cancellationToken);

        return Ok(new { revaluationId, status = "Draft" });
    }


    [HttpPost("{revaluationId:guid}/reverse")]
    public async Task<IActionResult> Reverse(
        Guid revaluationId,
        [FromQuery] Guid accountingBookId,
        [FromBody] ReverseAssetRevaluationRequest request,
        [FromServices] ReverseAssetRevaluationService reverseService,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("A tenant and company must be selected.");

        if (!TryGetUserId(out var userId))
            return Unauthorized();

        if (accountingBookId == Guid.Empty || revaluationId == Guid.Empty)
            return BadRequest("Valid revaluation and accounting book IDs are required.");

        try
        {
            var reversalJournalId = await reverseService.ExecuteAsync(
                tenantId,
                companyId,
                accountingBookId,
                revaluationId,
                userId,
                request,
                cancellationToken);

            return Ok(new
            {
                reversalJournalEntryId = reversalJournalId
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }



    [HttpGet("{revaluationId:guid}/audit-history")]
    public async Task<IActionResult> GetAuditHistory(
        Guid revaluationId,
        [FromQuery] Guid accountingBookId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] AssetRevaluationAuditAction? operation = null,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null,
        [FromServices] GetAssetRevaluationAuditHistoryService historyService = null!,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("A tenant and company must be selected.");

        if (!TryGetUserId(out _))
            return Unauthorized();

        if (accountingBookId == Guid.Empty || revaluationId == Guid.Empty)
            return BadRequest("Valid revaluation and accounting book IDs are required.");

        var result = await historyService.ExecuteAsync(
            tenantId,
            companyId,
            accountingBookId,
            revaluationId,
            page,
            pageSize,
            operation,
            fromDate,
            toDate,
            cancellationToken);

        return Ok(result);
    }


    [HttpGet("{revaluationId:guid}/audit-history/export")]
    public async Task<IActionResult> ExportAuditHistory(
        Guid revaluationId,
        [FromQuery] Guid accountingBookId,
        [FromQuery] AssetRevaluationAuditAction? action,
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate,
        [FromServices] ExportAssetRevaluationAuditHistoryService exportService,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("A tenant and company must be selected.");

        if (accountingBookId == Guid.Empty || revaluationId == Guid.Empty)
            return BadRequest("Valid revaluation and accounting book IDs are required.");

        if (!TryGetUserId(out _))
            return Unauthorized();

        if (fromDate.HasValue && toDate.HasValue && fromDate > toDate)
            return BadRequest("From date cannot be later than to date.");

        var file = await exportService.ExecuteAsync(
            tenantId,
            companyId,
            accountingBookId,
            revaluationId,
            action,
            fromDate,
            toDate,
            cancellationToken);

        return File(
            file,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"Revaluation-Audit-History-{revaluationId}.xlsx");
    }

    private bool TryGetContext(out Guid tenantId, out Guid companyId)
    {
        tenantId = Guid.Empty;
        companyId = Guid.Empty;

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return false;

        tenantId = _tenantContext.TenantId!.Value;
        companyId = _companyContext.CompanyId!.Value;

        return tenantId != Guid.Empty && companyId != Guid.Empty;
    }

    private bool TryGetUserId(out Guid userId)
    {
        userId = Guid.Empty;

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        return Guid.TryParse(userIdClaim, out userId);
    }
}
