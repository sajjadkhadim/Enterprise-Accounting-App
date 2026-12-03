
using System.Security.Claims;
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Transfers.DTOs;
using Accounting.FixedAssets.Application.Transfers.Services;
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
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public FixedAssetTransfersController(
        CreateFixedAssetTransferService createService,
        GetFixedAssetTransferService getService,
        CancelFixedAssetTransferService cancelService,
        PostFixedAssetTransferService postService,
        UpdateFixedAssetTransferService updateService,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _createService = createService;
        _getService = getService;
        _cancelService = cancelService;
        _postService = postService;
        _updateService = updateService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromQuery] Guid accountingBookId,
        [FromBody] CreateFixedAssetTransferRequest request,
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
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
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
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        try
        {
            await _updateService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                transferId,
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

    [HttpPost("{accountingBookId:guid}/{transferId:guid}/cancel")]
    public async Task<IActionResult> Cancel(
        Guid accountingBookId,
        Guid transferId,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        try
        {
            await _cancelService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                transferId,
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
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdValue, out var userId))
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
}
