
using System.Security.Claims;
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Revaluations.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.FixedAssets;

[ApiController]
[Authorize]
[Route("api/fixed-assets/revaluations/{revaluationId:guid}/posting")]
public sealed class AssetRevaluationPostingController : ControllerBase
{
    private readonly PostAssetRevaluationService _postRevaluationService;
    private readonly SubmitAssetRevaluationJournalForApprovalService _submitJournalService;
    private readonly ApproveAssetRevaluationJournalService _approveJournalService;
    private readonly FinalizeAssetRevaluationPostingService _finalizePostingService;

    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public AssetRevaluationPostingController(
        PostAssetRevaluationService postRevaluationService,
        SubmitAssetRevaluationJournalForApprovalService submitJournalService,
        ApproveAssetRevaluationJournalService approveJournalService,
        FinalizeAssetRevaluationPostingService finalizePostingService,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _postRevaluationService = postRevaluationService;
        _submitJournalService = submitJournalService;
        _approveJournalService = approveJournalService;
        _finalizePostingService = finalizePostingService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpPost("journal")]
    public async Task<IActionResult> CreateJournal(
        Guid revaluationId,
        [FromQuery] Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!TryGetIdentity(out var userId))
            return Unauthorized();

        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("A tenant and company must be selected.");

        if (accountingBookId == Guid.Empty)
            return BadRequest("A valid accounting book ID is required.");

        var journalEntryId = await _postRevaluationService.ExecuteAsync(
            tenantId,
            companyId,
            accountingBookId,
            revaluationId,
            userId,
            cancellationToken);

        return Ok(new { journalEntryId });
    }

    [HttpPost("journal/submit")]
    public async Task<IActionResult> SubmitJournal(
        Guid revaluationId,
        [FromQuery] Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!TryGetIdentity(out var userId))
            return Unauthorized();

        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("A tenant and company must be selected.");

        if (accountingBookId == Guid.Empty)
            return BadRequest("A valid accounting book ID is required.");

        await _submitJournalService.ExecuteAsync(
            tenantId,
            companyId,
            accountingBookId,
            revaluationId,
            userId,
            cancellationToken);

        return NoContent();
    }

    [HttpPost("journal/approve")]
    public async Task<IActionResult> ApproveJournal(
        Guid revaluationId,
        [FromQuery] Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!TryGetIdentity(out var userId))
            return Unauthorized();

        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("A tenant and company must be selected.");

        if (accountingBookId == Guid.Empty)
            return BadRequest("A valid accounting book ID is required.");

        await _approveJournalService.ExecuteAsync(
            tenantId,
            companyId,
            accountingBookId,
            revaluationId,
            userId,
            cancellationToken);

        return NoContent();
    }

    [HttpPost]
    public async Task<IActionResult> FinalizePosting(
        Guid revaluationId,
        [FromQuery] Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!TryGetIdentity(out var userId))
            return Unauthorized();

        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("A tenant and company must be selected.");

        if (accountingBookId == Guid.Empty)
            return BadRequest("A valid accounting book ID is required.");

        var journalEntryId = await _finalizePostingService.ExecuteAsync(
            tenantId,
            companyId,
            accountingBookId,
            revaluationId,
            userId,
            cancellationToken);

        return Ok(new { journalEntryId });
    }

    private bool TryGetContext(
        out Guid tenantId,
        out Guid companyId)
    {
        tenantId = Guid.Empty;
        companyId = Guid.Empty;

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return false;

        tenantId = _tenantContext.TenantId!.Value;
        companyId = _companyContext.CompanyId!.Value;

        return tenantId != Guid.Empty && companyId != Guid.Empty;
    }

    private bool TryGetIdentity(out Guid userId)
    {
        userId = Guid.Empty;

        var userIdClaim = User.FindFirst(
            ClaimTypes.NameIdentifier)?.Value;

        return Guid.TryParse(userIdClaim, out userId);
    }
}
