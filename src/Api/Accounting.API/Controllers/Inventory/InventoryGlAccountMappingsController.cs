using System.Security.Claims;
using Accounting.Domain.Common.Interfaces;
using Accounting.Inventory.Application.Accounting.DTOs;
using Accounting.Inventory.Application.Accounting.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.Inventory;

[ApiController]
[Authorize]
[Route("api/inventory/gl-account-mappings")]
public class InventoryGlAccountMappingsController : ControllerBase
{
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IInventoryGlAccountMappingService _mappingService;

    public InventoryGlAccountMappingsController(
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        IInventoryGlAccountMappingService mappingService)
    {
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _mappingService = mappingService;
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

        return true;
    }

    private bool TryGetUser(out Guid userId)
    {
        userId = Guid.Empty;

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        return Guid.TryParse(userIdClaim, out userId);
    }

    [HttpPost]
    public async Task<IActionResult> Save(
        [FromBody] SaveInventoryGlAccountMappingRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        try
        {
            var result = await _mappingService.SaveAsync(
                tenantId, companyId, request, cancellationToken);

            return Ok(result);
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

    [HttpGet("{accountingBookId:guid}")]
    public async Task<IActionResult> Get(
        Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        var result = await _mappingService.GetAsync(
            tenantId, companyId, accountingBookId, cancellationToken);

        return result is null ? NotFound() : Ok(result);
    }

    [HttpPatch("{accountingBookId:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(
        Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        try
        {
            await _mappingService.DeactivateAsync(
                tenantId, companyId, accountingBookId, cancellationToken);

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }
}