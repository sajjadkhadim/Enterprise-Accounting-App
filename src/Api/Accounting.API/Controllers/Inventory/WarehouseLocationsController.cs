

using Accounting.Domain.Common.Interfaces;
using Accounting.Inventory.Application.Warehouse.DTOs;
using Accounting.Inventory.Application.Warehouse.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.Inventory;

[ApiController]
[Authorize]
[Route("api/inventory/warehouses/{warehouseId:guid}/locations")]
public sealed class WarehouseLocationsController : ControllerBase
{
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IWarehouseLocationService _locationService;

    public WarehouseLocationsController(
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        IWarehouseLocationService locationService)
    {
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _locationService = locationService;
    }

    private bool TryGetContext(out Guid tenantId, out Guid companyId)
    {
        tenantId = Guid.Empty;
        companyId = Guid.Empty;

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return false;

        tenantId = _tenantContext.TenantId!.Value;
        companyId = _companyContext.CompanyId!.Value;

        return true;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        Guid warehouseId,
        [FromBody] CreateWarehouseLocationRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        try
        {
            var result = await _locationService.CreateAsync(
                tenantId,
                companyId,
                warehouseId,
                request.LocationCode,
                request.LocationName,
                request.Description,
                request.Aisle,
                request.Rack,
                request.Shelf,
                request.Bin,
                cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { warehouseId, locationId = result.Id },
                result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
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

    [HttpGet]
    public async Task<IActionResult> GetAll(
        Guid warehouseId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        try
        {
            var result = await _locationService.GetAllByWarehouseAsync(
                tenantId, companyId, warehouseId, cancellationToken);

            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpGet("{locationId:guid}")]
    public async Task<IActionResult> GetById(
        Guid warehouseId,
        Guid locationId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        try
        {
            var result = await _locationService.GetByIdAsync(
                tenantId, companyId, warehouseId, locationId, cancellationToken);

            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpPut("{locationId:guid}")]
    public async Task<IActionResult> Update(
        Guid warehouseId,
        Guid locationId,
        [FromBody] UpdateWarehouseLocationRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        try
        {
            var result = await _locationService.UpdateAsync(
                tenantId,
                companyId,
                warehouseId,
                locationId,
                request.LocationName,
                request.Description,
                request.Aisle,
                request.Rack,
                request.Shelf,
                request.Bin,
                cancellationToken);

            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPatch("{locationId:guid}/activate")]
    public async Task<IActionResult> Activate(
        Guid warehouseId,
        Guid locationId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        try
        {
            await _locationService.ActivateAsync(
                tenantId, companyId, warehouseId, locationId, cancellationToken);

            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpPatch("{locationId:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(
        Guid warehouseId,
        Guid locationId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        try
        {
            await _locationService.DeactivateAsync(
                tenantId, companyId, warehouseId, locationId, cancellationToken);

            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
}
