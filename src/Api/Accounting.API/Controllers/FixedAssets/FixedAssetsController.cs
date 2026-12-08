
using System.Security.Claims;
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Assets.DTOs;
using Accounting.FixedAssets.Application.Assets.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.FixedAssets;

[ApiController]
[Authorize]
[Route("api/fixed-assets")]
public sealed class FixedAssetsController : ControllerBase
{
    private readonly CreateFixedAssetService _createService;
    private readonly GetFixedAssetService _getService;
    private readonly CapitalizeFixedAssetService _capitalizeService;
    private readonly PostFixedAssetAcquisitionService _postAcquisitionService;
    private readonly GetFixedAssetMovementHistoryService _movementHistoryService;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public FixedAssetsController(
        CreateFixedAssetService createService,
        GetFixedAssetService getService,
        CapitalizeFixedAssetService capitalizeService,
        PostFixedAssetAcquisitionService postAcquisitionService,
        GetFixedAssetMovementHistoryService movementHistoryService,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _createService = createService;
        _getService = getService;
        _capitalizeService = capitalizeService;
        _postAcquisitionService = postAcquisitionService;
        _movementHistoryService = movementHistoryService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromQuery] Guid accountingBookId,
        [FromBody] CreateFixedAssetRequest request,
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
                new { accountingBookId, assetId = result.Id },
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

    [HttpGet("{accountingBookId:guid}/{assetId:guid}")]
    public async Task<IActionResult> GetById(
        Guid accountingBookId,
        Guid assetId,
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
                assetId,
                cancellationToken);

            return Ok(result);
        }
        catch (InvalidOperationException)
        {
            return NotFound();
        }
    }

    [HttpGet("{accountingBookId:guid}/{assetId:guid}/movements")]
    public async Task<IActionResult> GetMovementHistory(
        Guid accountingBookId,
        Guid assetId,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        try
        {
            var result = await _movementHistoryService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                assetId,
                cancellationToken);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{accountingBookId:guid}/{assetId:guid}/capitalize")]
    public async Task<IActionResult> Capitalize(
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
            await _postAcquisitionService.ExecuteAsync(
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
