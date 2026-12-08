using System.Security.Claims;
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.PhysicalVerification.DTOs;
using Accounting.FixedAssets.Application.PhysicalVerification.Services;
using Accounting.FixedAssets.Domain.PhysicalVerification.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.FixedAssets;

[ApiController]
[Authorize]
[Route("api/fixed-assets/physical-verifications")]
public sealed class FixedAssetPhysicalVerificationController : ControllerBase
{
    private readonly CreateFixedAssetPhysicalVerificationService _createService;
    private readonly StartFixedAssetPhysicalVerificationService _startService;
    private readonly RecordFixedAssetPhysicalVerificationService _recordInspectionService;
    private readonly SubmitFixedAssetPhysicalVerificationForReviewService _submitForReviewService;
    private readonly CompleteFixedAssetPhysicalVerificationService _completeService;
    private readonly GetFixedAssetPhysicalVerificationAuditHistoryService _auditHistoryService;
    private readonly GetFixedAssetPhysicalVerificationReportService _reportService;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public FixedAssetPhysicalVerificationController(
        CreateFixedAssetPhysicalVerificationService createService,
        StartFixedAssetPhysicalVerificationService startService,
        RecordFixedAssetPhysicalVerificationService recordInspectionService,
        SubmitFixedAssetPhysicalVerificationForReviewService submitForReviewService,
        CompleteFixedAssetPhysicalVerificationService completeService,
        GetFixedAssetPhysicalVerificationAuditHistoryService auditHistoryService,
        GetFixedAssetPhysicalVerificationReportService reportService,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _createService = createService;
        _startService = startService;
        _recordInspectionService = recordInspectionService;
        _submitForReviewService = submitForReviewService;
        _completeService = completeService;
        _auditHistoryService = auditHistoryService;
        _reportService = reportService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpPost("{accountingBookId:guid}")]
    public async Task<IActionResult> Create(
        Guid accountingBookId,
        [FromBody] CreateFixedAssetPhysicalVerificationRequest request,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdClaim, out var userId) || userId == Guid.Empty)
            return Unauthorized();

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
                nameof(Create),
                new { accountingBookId },
                result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPost("{accountingBookId:guid}/{verificationId:guid}/start")]
    public async Task<IActionResult> Start(
     Guid accountingBookId,
     Guid verificationId,
     CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        try
        {
            var count = await _startService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                verificationId,
                userId,
                cancellationToken);

            return Ok(new
            {
                verificationId,
                registeredAssetsAdded = count,
                message = "Physical verification campaign started successfully."
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPost("{accountingBookId:guid}/{verificationId:guid}/items/{itemId:guid}/inspect")]
    public async Task<IActionResult> RecordInspection(
    Guid accountingBookId,
    Guid verificationId,
    Guid itemId,
    [FromBody] RecordFixedAssetPhysicalVerificationRequest request,
    CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        try
        {
            var result = await _recordInspectionService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                verificationId,
                itemId,
                userId,
                request,
                cancellationToken);

            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPost("{accountingBookId:guid}/{verificationId:guid}/submit-for-review")]
    public async Task<IActionResult> SubmitForReview(
    Guid accountingBookId,
    Guid verificationId,
    CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        try
        {
            var itemCount = await _submitForReviewService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                verificationId,
                userId,
                cancellationToken);

            return Ok(new
            {
                verificationId,
                submittedItems = itemCount,
                message = "Physical verification submitted for review."
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPost("{accountingBookId:guid}/{verificationId:guid}/complete")]
    public async Task<IActionResult> Complete(
    Guid accountingBookId,
    Guid verificationId,
    CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdClaim, out var reviewerUserId))
            return Unauthorized();

        try
        {
            await _completeService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                verificationId,
                reviewerUserId,
                cancellationToken);

            return Ok(new
            {
                verificationId,
                status = PhysicalVerificationStatus.Completed,
                message = "Physical verification campaign completed successfully."
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpGet("{accountingBookId:guid}/{verificationId:guid}/audit-history")]
    public async Task<IActionResult> GetAuditHistory(
    Guid accountingBookId,
    Guid verificationId,
    CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        var tenantId = _tenantContext.TenantId!.Value;
        var companyId = _companyContext.CompanyId!.Value;
        try
        {
            var history = await _auditHistoryService.ExecuteAsync(
                tenantId,
                companyId,
                accountingBookId,
                verificationId,
                cancellationToken);

            return Ok(history);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{accountingBookId:guid}/{verificationId:guid}/report")]
    public async Task<IActionResult> GetReport(
    Guid accountingBookId,
    Guid verificationId,
    CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        try
        {
            var report = await _reportService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                verificationId,
                cancellationToken);

            return Ok(report);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}