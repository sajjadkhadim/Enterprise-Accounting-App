
using System.Security.Claims;
using Accounting.Domain.Common.Interfaces;
using Accounting.Inventory.Application.Item.DTOs;
using Accounting.Inventory.Application.Item.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.Inventory;

[ApiController]
[Authorize]
[Route("api/inventory/items")]
public class InventoryItemsController : ControllerBase
{
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IInventoryItemService _itemService;

    public InventoryItemsController(
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        IInventoryItemService itemService)
    {
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _itemService = itemService;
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

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateInventoryItemRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("Tenant or company context is missing.");

        try
        {
            var result = await _itemService.CreateAsync(
                tenantId,
                companyId,
                request.ItemCode,
                request.ItemName,
                request.UnitOfMeasure,
                request.ItemType,
                request.Description,
                cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { itemId = result.Id },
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
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("Tenant or company context is missing.");

        var result = await _itemService.GetAllAsync(
            tenantId, companyId, cancellationToken);

        return Ok(result);
    }

    [HttpGet("{itemId:guid}")]
    public async Task<IActionResult> GetById(
        Guid itemId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("Tenant or company context is missing.");

        var result = await _itemService.GetByIdAsync(
            tenantId, companyId, itemId, cancellationToken);

        return result is null ? NotFound() : Ok(result);
    }

    [HttpPut("{itemId:guid}")]
    public async Task<IActionResult> Update(
        Guid itemId,
        [FromBody] UpdateInventoryItemRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("Tenant or company context is missing.");

        try
        {
            var result = await _itemService.UpdateAsync(
                tenantId,
                companyId,
                itemId,
                request.ItemName,
                request.UnitOfMeasure,
                request.ItemType,
                request.Description,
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

    [HttpPatch("{itemId:guid}/activate")]
    public async Task<IActionResult> Activate(
        Guid itemId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("Tenant or company context is missing.");

        try
        {
            await _itemService.ActivateAsync(
                tenantId, companyId, itemId, cancellationToken);

            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpPatch("{itemId:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(
        Guid itemId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("Tenant or company context is missing.");

        try
        {
            await _itemService.DeactivateAsync(
                tenantId, companyId, itemId, cancellationToken);

            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
}
