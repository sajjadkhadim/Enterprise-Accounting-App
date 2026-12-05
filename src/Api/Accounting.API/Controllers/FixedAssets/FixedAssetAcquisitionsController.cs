
using System.Security.Claims;
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Assets.DTOs;
using Accounting.FixedAssets.Application.Assets.Interfaces;
using Accounting.FixedAssets.Application.Assets.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.FixedAssets;

[ApiController]
[Authorize]
[Route("api/fixed-assets/{accountingBookId:guid}/acquisitions")]
public sealed class FixedAssetAcquisitionsController : ControllerBase
{
    private readonly IFixedAssetAcquisitionService _acquisitionService;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public FixedAssetAcquisitionsController(
        IFixedAssetAcquisitionService acquisitionService,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _acquisitionService = acquisitionService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpPost("journal")]
    public async Task<ActionResult<FixedAssetAcquisitionJournalResponse>>
        CreateAcquisitionJournal(
            Guid accountingBookId,
            [FromBody] CreateFixedAssetAcquisitionJournalRequest request,
            CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant ||
            !_companyContext.HasCompany)
        {
            return BadRequest(
                "A tenant and company must be selected.");
        }

        var userIdClaim =
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        try
        {
            var journalEntryId =
                await _acquisitionService.CreateAcquisitionJournalAsync(
                    _tenantContext.TenantId!.Value,
                    _companyContext.CompanyId!.Value,
                    accountingBookId,
                    userId,
                    request,
                    cancellationToken);

            return Ok(new FixedAssetAcquisitionJournalResponse(
                request.AssetId,
                journalEntryId,
                "Fixed asset acquisition journal created successfully. The journal is awaiting submission for approval."));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{assetId:guid}/post")]
public async Task<IActionResult> PostAcquisition(
    Guid accountingBookId,
    Guid assetId,
    CancellationToken cancellationToken)
{
    if (!_tenantContext.HasTenant ||
        !_companyContext.HasCompany)
    {
        return BadRequest(
            "A tenant and company must be selected.");
    }

    var userIdClaim =
        User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

    if (!Guid.TryParse(userIdClaim, out var userId))
        return Unauthorized();

    try
    {
        var service = HttpContext.RequestServices
            .GetRequiredService<PostFixedAssetAcquisitionService>();

        await service.ExecuteAsync(
            _tenantContext.TenantId!.Value,
            _companyContext.CompanyId!.Value,
            accountingBookId,
            assetId,
            userId,
            cancellationToken);

        return Ok(new
        {
            assetId,
            message = "Acquisition journal posted and fixed asset capitalized successfully."
        });
    }
    catch (KeyNotFoundException ex)
    {
        return NotFound(new { message = ex.Message });
    }
    catch (InvalidOperationException ex)
    {
        return BadRequest(new { message = ex.Message });
    }
    catch (ArgumentException ex)
    {
        return BadRequest(new { message = ex.Message });
    }
}
}
