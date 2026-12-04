using System.Security.Claims;
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Transfers.DTOs;
using Accounting.FixedAssets.Application.Transfers.Services;
using Accounting.FixedAssets.Domain.Transfers.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.FixedAssets;

[ApiController]
[Authorize]
[Route("api/fixed-assets/transfers")]
public sealed class FixedAssetTransfersController : ControllerBase
{
    private readonly CreateFixedAssetTransferService _createService;
    private readonly GetFixedAssetTransferService _getService;
    private readonly CancelFixedAssetTransferService _cancelService;
    private readonly PostFixedAssetTransferService _postService;
    private readonly UpdateFixedAssetTransferService _updateService;
    private readonly UpdateFixedAssetTransferValuationService _updateValuationService;
    private readonly ReverseFixedAssetTransferService _reverseService;
    private readonly GetFixedAssetTransferAuditHistoryService _auditHistoryService;
    private readonly ExportFixedAssetTransferAuditHistoryService _exportAuditHistoryService;
    private readonly SubmitFixedAssetTransferForApprovalService _submitApprovalService;
    private readonly ApproveFixedAssetTransferService _approveService;
    private readonly RejectFixedAssetTransferService _rejectService;

    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public FixedAssetTransfersController(
        CreateFixedAssetTransferService createService,
        GetFixedAssetTransferService getService,
        CancelFixedAssetTransferService cancelService,
        PostFixedAssetTransferService postService,
        UpdateFixedAssetTransferService updateService,
        UpdateFixedAssetTransferValuationService updateValuationService,
        ReverseFixedAssetTransferService reverseService,
        GetFixedAssetTransferAuditHistoryService auditHistoryService,
        ExportFixedAssetTransferAuditHistoryService exportAuditHistoryService,
        SubmitFixedAssetTransferForApprovalService submitApprovalService,
        ApproveFixedAssetTransferService approveService,
        RejectFixedAssetTransferService rejectService,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _createService = createService;
        _getService = getService;
        _cancelService = cancelService;
        _postService = postService;
        _updateService = updateService;
        _updateValuationService = updateValuationService;
        _reverseService = reverseService;
        _auditHistoryService = auditHistoryService;
        _exportAuditHistoryService = exportAuditHistoryService;
        _submitApprovalService = submitApprovalService;
        _approveService = approveService;
        _rejectService = rejectService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    private bool HasSelectedContext =>
        _tenantContext.HasTenant && _companyContext.HasCompany;

    private bool TryGetUserId(out Guid userId)
    {
        return Guid.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out userId);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromQuery] Guid accountingBookId,
        [FromBody] CreateFixedAssetTransferRequest request,
        CancellationToken cancellationToken)
    {
        if (!HasSelectedContext)
            return BadRequest("A tenant and company must be selected.");

        if (!TryGetUserId(out var userId))
            return Unauthorized("The authenticated user ID is missing or invalid.");

        try
        {
            var result = await _createService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                userId,
                request,
                cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { accountingBookId, transferId = result.Id },
                result);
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

    [HttpGet("{accountingBookId:guid}/{transferId:guid}")]
    public async Task<IActionResult> GetById(
        Guid accountingBookId,
        Guid transferId,
        CancellationToken cancellationToken)
    {
        if (!HasSelectedContext)
            return BadRequest("A tenant and company must be selected.");

        try
        {
            var result = await _getService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                transferId,
                cancellationToken);

            return Ok(result);
        }
        catch (InvalidOperationException)
        {
            return NotFound();
        }
    }

    [HttpPut("{accountingBookId:guid}/{transferId:guid}")]
    public async Task<IActionResult> Update(
        Guid accountingBookId,
        Guid transferId,
        [FromBody] UpdateFixedAssetTransferRequest request,
        CancellationToken cancellationToken)
    {
        if (!HasSelectedContext)
            return BadRequest("A tenant and company must be selected.");

        if (!TryGetUserId(out var userId))
            return Unauthorized("The authenticated user ID is missing or invalid.");

        try
        {
            await _updateService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                transferId,
                userId,
                request,
                cancellationToken);

            return NoContent();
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

    [HttpPut("{accountingBookId:guid}/{transferId:guid}/valuation")]
    public async Task<IActionResult> UpdateValuation(
        Guid accountingBookId,
        Guid transferId,
        [FromBody] UpdateFixedAssetTransferValuationRequest request,
        CancellationToken cancellationToken)
    {
        if (!HasSelectedContext)
            return BadRequest("A tenant and company must be selected.");

        if (!TryGetUserId(out var userId))
            return Unauthorized("The authenticated user ID is missing or invalid.");

        try
        {
            await _updateValuationService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                transferId,
                userId,
                request,
                cancellationToken);

            return NoContent();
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

    [HttpPost("{accountingBookId:guid}/{transferId:guid}/submit-for-approval")]
    public async Task<IActionResult> SubmitForApproval(
        Guid accountingBookId,
        Guid transferId,
        CancellationToken cancellationToken)
    {
        if (!HasSelectedContext)
            return BadRequest("A tenant and company must be selected.");

        if (!TryGetUserId(out var userId))
            return Unauthorized("The authenticated user ID is missing or invalid.");

        try
        {
            await _submitApprovalService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                transferId,
                userId,
                cancellationToken);

            return Ok(new
            {
                TransferId = transferId,
                Status = FixedAssetTransferStatus.PendingApproval,
                Message = "Fixed asset transfer submitted for approval."
            });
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

    [HttpPost("{accountingBookId:guid}/{transferId:guid}/approve")]
    public async Task<IActionResult> Approve(
        Guid accountingBookId,
        Guid transferId,
        CancellationToken cancellationToken)
    {
        if (!HasSelectedContext)
            return BadRequest("A tenant and company must be selected.");

        if (!TryGetUserId(out var userId))
            return Unauthorized("The authenticated user ID is missing or invalid.");

        try
        {
            await _approveService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                transferId,
                userId,
                cancellationToken);

            return Ok(new
            {
                TransferId = transferId,
                Status = FixedAssetTransferStatus.Approved,
                Message = "Fixed asset transfer approved successfully."
            });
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

    [HttpPost("{accountingBookId:guid}/{transferId:guid}/reject")]
    public async Task<IActionResult> Reject(
        Guid accountingBookId,
        Guid transferId,
        [FromBody] RejectFixedAssetTransferRequest request,
        CancellationToken cancellationToken)
    {
        if (!HasSelectedContext)
            return BadRequest("A tenant and company must be selected.");

        if (!TryGetUserId(out var userId))
            return Unauthorized("The authenticated user ID is missing or invalid.");

        try
        {
            await _rejectService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                transferId,
                userId,
                request.RejectionReason,
                cancellationToken);

            return Ok(new
            {
                TransferId = transferId,
                Status = FixedAssetTransferStatus.Rejected,
                Message = "Fixed asset transfer rejected."
            });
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

    [HttpPost("{accountingBookId:guid}/{transferId:guid}/cancel")]
    public async Task<IActionResult> Cancel(
        Guid accountingBookId,
        Guid transferId,
        CancellationToken cancellationToken)
    {
        if (!HasSelectedContext)
            return BadRequest("A tenant and company must be selected.");

        if (!TryGetUserId(out var userId))
            return Unauthorized("The authenticated user ID is missing or invalid.");

        try
        {
            await _cancelService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                transferId,
                userId,
                cancellationToken);

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{accountingBookId:guid}/{transferId:guid}/post")]
    public async Task<IActionResult> Post(
        Guid accountingBookId,
        Guid transferId,
        [FromBody] PostFixedAssetTransferRequest request,
        CancellationToken cancellationToken)
    {
        if (!HasSelectedContext)
            return BadRequest("A tenant and company must be selected.");

        if (!TryGetUserId(out var userId))
            return Unauthorized("The authenticated user ID is missing or invalid.");

        try
        {
            var result = await _postService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                transferId,
                userId,
                request.PostingDate,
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

    [HttpPost("{accountingBookId:guid}/{transferId:guid}/reverse")]
    public async Task<IActionResult> Reverse(
        Guid accountingBookId,
        Guid transferId,
        [FromBody] ReverseFixedAssetTransferRequest request,
        CancellationToken cancellationToken)
    {
        if (!HasSelectedContext)
            return BadRequest("A tenant and company must be selected.");

        if (!TryGetUserId(out var userId))
            return Unauthorized("The authenticated user ID is missing or invalid.");

        try
        {
            var result = await _reverseService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                transferId,
                userId,
                request,
                cancellationToken);

            return Ok(new
            {
                TransferId = result,
                Message = "Fixed asset transfer reversed successfully."
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { ex.Message });
        }
    }

    [HttpGet("{accountingBookId:guid}/{transferId:guid}/audit-history")]
    public async Task<IActionResult> GetAuditHistory(
        Guid accountingBookId,
        Guid transferId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] FixedAssetTransferAuditAction? action = null,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null,
        CancellationToken cancellationToken = default)
    {
        if (!HasSelectedContext)
            return BadRequest("A tenant and company must be selected.");

        try
        {
            var result = await _auditHistoryService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                transferId,
                page,
                pageSize,
                action,
                fromDate,
                toDate,
                cancellationToken);

            return Ok(result);
        }
        catch (InvalidOperationException)
        {
            return NotFound();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{accountingBookId:guid}/{transferId:guid}/audit-history/export")]
    public async Task<IActionResult> ExportAuditHistory(
        Guid accountingBookId,
        Guid transferId,
        [FromQuery] FixedAssetTransferAuditAction? action = null,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null,
        CancellationToken cancellationToken = default)
    {
        if (!HasSelectedContext)
            return BadRequest("A tenant and company must be selected.");

        try
        {
            var fileBytes = await _exportAuditHistoryService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                transferId,
                action,
                fromDate,
                toDate,
                cancellationToken);

            var fileName =
                $"fixed-asset-transfer-{transferId}-audit-history.xlsx";

            return File(
                fileBytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName);
        }
        catch (InvalidOperationException)
        {
            return NotFound();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}