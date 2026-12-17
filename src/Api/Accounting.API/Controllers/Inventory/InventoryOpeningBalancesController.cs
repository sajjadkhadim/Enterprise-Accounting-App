
using System.Security.Claims;
using Accounting.Domain.Common.Interfaces;
using Accounting.Inventory.Application.OpeningBalances.DTOs;
using Accounting.Inventory.Application.OpeningBalances.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.Inventory;

[ApiController]
[Authorize]
[Route("api/inventory/opening-balances")]
public sealed class InventoryOpeningBalancesController : ControllerBase
{
    private readonly IInventoryOpeningBalanceService _service;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public InventoryOpeningBalancesController(
        IInventoryOpeningBalanceService service,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _service = service;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateInventoryOpeningBalanceRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("Tenant or company context is unavailable.");

        var result = await _service.CreateAsync(
            tenantId,
            companyId,
            request.InventoryItemId,
            request.WarehouseId,
            request.ReferenceNumber,
            request.OpeningDateUtc,
            request.OpeningQuantity,
            request.UnitCost,
            request.CurrencyCode,
            request.WarehouseLocationId,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { openingBalanceId = result.Id },
            result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("Tenant or company context is unavailable.");

        var result = await _service.GetAllAsync(
            tenantId, companyId, cancellationToken);

        return Ok(result);
    }

    [HttpGet("{openingBalanceId:guid}")]
    public async Task<IActionResult> GetById(
        Guid openingBalanceId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("Tenant or company context is unavailable.");

        var result = await _service.GetByIdAsync(
            tenantId, companyId, openingBalanceId, cancellationToken);

        return Ok(result);
    }

    [HttpPost("{openingBalanceId:guid}/post")]
    public async Task<IActionResult> Post(
        Guid openingBalanceId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("Tenant or company context is unavailable.");

        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdValue, out var userId))
            return Unauthorized("A valid authenticated user ID is required.");

        await _service.PostAsync(
            tenantId,
            companyId,
            openingBalanceId,
            userId,
            cancellationToken);

        return NoContent();
    }

    private bool TryGetContext(
           out Guid tenantId,
           out Guid companyId,
           out Guid userId)
    {
        tenantId = Guid.Empty;
        companyId = Guid.Empty;
        userId = Guid.Empty;

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return false;

        tenantId = _tenantContext.TenantId!.Value;
        companyId = _companyContext.CompanyId!.Value;

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        return Guid.TryParse(userIdClaim, out userId);
    }
}
