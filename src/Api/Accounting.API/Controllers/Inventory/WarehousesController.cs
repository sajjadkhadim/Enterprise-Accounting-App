

using Accounting.Domain.Common.Interfaces;
using Accounting.Inventory.Application.Warehouse.DTOs;
using Accounting.Inventory.Application.Warehouse.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.Inventory;

[ApiController]
[Authorize]
[Route("api/inventory/warehouses")]
public sealed class WarehousesController : ControllerBase
{
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IWarehouseService _warehouseService;

    public WarehousesController(
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        IWarehouseService warehouseService)
    {
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _warehouseService = warehouseService;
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
        [FromBody] CreateWarehouseRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        try
        {
            var result = await _warehouseService.CreateAsync(
                tenantId,
                companyId,
                request.WarehouseCode,
                request.WarehouseName,
                request.Description,
                request.Address,
                request.ContactPerson,
                request.ContactNumber,
                cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { warehouseId = result.Id },
                result);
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
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        var result = await _warehouseService.GetAllAsync(
            tenantId, companyId, cancellationToken);

        return Ok(result);
    }

    [HttpGet("{warehouseId:guid}")]
    public async Task<IActionResult> GetById(
        Guid warehouseId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        try
        {
            var result = await _warehouseService.GetByIdAsync(
                tenantId, companyId, warehouseId, cancellationToken);

            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpPut("{warehouseId:guid}")]
    public async Task<IActionResult> Update(
        Guid warehouseId,
        [FromBody] UpdateWarehouseRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        try
        {
            var result = await _warehouseService.UpdateAsync(
                tenantId, 
                companyId, 
                warehouseId, 
                request.WarehouseName,
                request.Description,
                request.Address,
                request.ContactPerson,
                request.ContactNumber,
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

    [HttpPatch("{warehouseId:guid}/activate")]
    public async Task<IActionResult> Activate(
        Guid warehouseId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        try
        {
            await _warehouseService.ActivateAsync(
                tenantId, companyId, warehouseId, cancellationToken);

            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpPatch("{warehouseId:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(
        Guid warehouseId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        try
        {
            await _warehouseService.DeactivateAsync(
                tenantId, companyId, warehouseId, cancellationToken);

            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
}
