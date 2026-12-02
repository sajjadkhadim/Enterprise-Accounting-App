
using System.Security.Claims;
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Depreciation.DTOs;
using Accounting.FixedAssets.Application.Depreciation.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.FixedAssets;

[ApiController]
[Authorize]
[Route("api/fixed-assets/depreciations")]
public sealed class FixedAssetDepreciationsController : ControllerBase
{
    private readonly CreateFixedAssetDepreciationService _createService;
    private readonly GetFixedAssetDepreciationService _getService;
    private readonly PostFixedAssetDepreciationService _postService;
    private readonly ReverseFixedAssetDepreciationService _reverseService;
    private readonly CalculateFixedAssetDepreciationService _calculateService;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public FixedAssetDepreciationsController(
        CreateFixedAssetDepreciationService createService,
        GetFixedAssetDepreciationService getService,
        PostFixedAssetDepreciationService postService,
        ReverseFixedAssetDepreciationService reverseService,
        CalculateFixedAssetDepreciationService calculateService,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _createService = createService;
        _getService = getService;
        _postService = postService;
        _reverseService = reverseService;
        _calculateService = calculateService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromQuery] Guid accountingBookId,
        [FromBody] CreateFixedAssetDepreciationRequest request,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier)
                    ?? User.FindFirstValue("sub");

        if (!Guid.TryParse(userIdValue, out var userId))
            return Unauthorized("Authenticated user ID is missing.");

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
                new { accountingBookId, depreciationId = result.Id },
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

    [HttpGet("{accountingBookId:guid}/{depreciationId:guid}")]
    public async Task<IActionResult> GetById(
        Guid accountingBookId,
        Guid depreciationId,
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
                depreciationId,
                cancellationToken);

            return Ok(result);
        }
        catch (InvalidOperationException)
        {
            return NotFound();
        }
    }

    [HttpGet("{accountingBookId:guid}/calculate/{assetId:guid}")]
    public async Task<IActionResult> Calculate(
        Guid accountingBookId,
        Guid assetId,
        [FromQuery] DateOnly periodStartDate,
        [FromQuery] DateOnly periodEndDate,
        [FromQuery] decimal? unitsProduced,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        try
        {
            var result = await _calculateService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                assetId,
                periodStartDate,
                periodEndDate,
                cancellationToken,
                unitsProduced);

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
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{accountingBookId:guid}/{depreciationId:guid}/post")]
    public async Task<IActionResult> Post(
        Guid accountingBookId,
        Guid depreciationId,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        var userIdValue =
            User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        if (!Guid.TryParse(userIdValue, out var userId))
            return Unauthorized("Authenticated user ID is missing.");

        try
        {
            var result = await _postService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                depreciationId,
                userId,
                cancellationToken);

            return Ok(result);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{accountingBookId:guid}/{depreciationId:guid}/reverse")]
    public async Task<IActionResult> Reverse(
        Guid accountingBookId,
        Guid depreciationId,
        [FromBody] DateOnly reversalDate,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return Unauthorized();

        var userIdValue =
            User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        if (!Guid.TryParse(userIdValue, out var userId))
            return Unauthorized();

        try
        {
            var result = await _reverseService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                depreciationId,
                userId,
                reversalDate,
                cancellationToken);

            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
