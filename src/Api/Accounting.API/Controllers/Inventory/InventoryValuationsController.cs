
using Accounting.Domain.Common.Interfaces;
using Accounting.Inventory.Application.Valuation.DTOs;
using Accounting.Inventory.Application.Valuation.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.Inventory;

[ApiController]
[Authorize]
[Route("api/inventory/valuations")]
public sealed class InventoryValuationsController : ControllerBase
{
    private readonly IInventoryValuationService _valuationService;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public InventoryValuationsController(
        IInventoryValuationService valuationService,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _valuationService = valuationService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpPost("calculate")]
    public async Task<IActionResult> Calculate(
        [FromBody] CalculateInventoryValuationRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return Unauthorized();

        var result = await _valuationService.CalculateAsync(
            tenantId,
            companyId,
            request,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] Guid? warehouseId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return Unauthorized();

        var result = await _valuationService.GetAllAsync(
            tenantId,
            companyId,
            warehouseId,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{valuationId:guid}")]
    public async Task<IActionResult> GetById(
        Guid valuationId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return Unauthorized();

        var result = await _valuationService.GetByIdAsync(
            tenantId,
            companyId,
            valuationId,
            cancellationToken);

        return result is null ? NotFound() : Ok(result);
    }

    private bool TryGetContext(
        out Guid tenantId,
        out Guid companyId)
    {
        tenantId = _tenantContext.TenantId ?? Guid.Empty;
        companyId = _companyContext.CompanyId ?? Guid.Empty;

        return tenantId != Guid.Empty &&
               companyId != Guid.Empty;
    }
}
