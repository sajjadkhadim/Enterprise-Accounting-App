using System.Security.Claims;
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Disposal.DTOs;
using Accounting.FixedAssets.Application.Disposal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.FixedAssets;

[ApiController]
[Authorize]
[Route("api/fixed-assets/disposals")]
public sealed class FixedAssetDisposalsController : ControllerBase
{
    private readonly CreateFixedAssetDisposalService _createService;
    private readonly GetFixedAssetDisposalService _getService;
    private readonly CreateFixedAssetDisposalJournalService _createJournalService;
    private readonly PostFixedAssetDisposalService _postService;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public FixedAssetDisposalsController(
        CreateFixedAssetDisposalService createService,
        GetFixedAssetDisposalService getService,
        CreateFixedAssetDisposalJournalService createJournalService,
        PostFixedAssetDisposalService postService,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _createService = createService;
        _getService = getService;
        _createJournalService = createJournalService;
        _postService = postService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromQuery] Guid accountingBookId,
        [FromBody] CreateFixedAssetDisposalRequest request,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        try
        {
            var result = await _createService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                request,
                cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { accountingBookId, disposalId = result.Id },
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

    [HttpGet("{accountingBookId:guid}/{disposalId:guid}")]
    public async Task<IActionResult> GetById(
        Guid accountingBookId,
        Guid disposalId,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        try
        {
            var result = await _getService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                disposalId,
                cancellationToken);

            return Ok(result);
        }
        catch (InvalidOperationException)
        {
            return NotFound();
        }
    }

    [HttpPost("{accountingBookId:guid}/{disposalId:guid}/journal")]
    public async Task<IActionResult> CreateJournal(
    Guid accountingBookId,
    Guid disposalId,
    CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        try
        {
            var result = await _createJournalService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                new CreateFixedAssetDisposalJournalRequest(disposalId),
                userId,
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


    [HttpPost("{accountingBookId:guid}/{disposalId:guid}/post")]
    public async Task<IActionResult> Post(
        Guid accountingBookId,
        Guid disposalId,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        try
        {
            var result = await _postService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                disposalId,
                userId,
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

}