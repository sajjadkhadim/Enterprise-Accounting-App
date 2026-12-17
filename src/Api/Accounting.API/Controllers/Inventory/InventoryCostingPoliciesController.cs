
using System.Security.Claims;
using Accounting.Inventory.Application.Valuation.DTOs;
using Accounting.Inventory.Application.Valuation.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.API.Controllers.Inventory;

[ApiController]
[Authorize]
[Route("api/inventory/costing-policies")]
public sealed class InventoryCostingPoliciesController : ControllerBase
{
    private readonly IInventoryCostingPolicyService _service;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public InventoryCostingPoliciesController(
        IInventoryCostingPolicyService service,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _service = service;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpGet("{accountingBookId:guid}")]
    public async Task<IActionResult> Get(
        Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return Unauthorized();

        var result = await _service.GetAsync(
            tenantId,
            companyId,
            accountingBookId,
            cancellationToken);

        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Save(
        [FromBody] SaveInventoryCostingPolicyRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return Unauthorized();

        var result = await _service.SaveAsync(
            tenantId,
            companyId,
            request,
            cancellationToken);

        return Ok(result);
    }

    [HttpPatch("{accountingBookId:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(
        Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return Unauthorized();

        await _service.DeactivateAsync(
            tenantId,
            companyId,
            accountingBookId,
            cancellationToken);

        return NoContent();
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
}
