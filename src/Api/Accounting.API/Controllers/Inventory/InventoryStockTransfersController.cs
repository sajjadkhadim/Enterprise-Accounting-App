
using Accounting.Domain.Common.Interfaces;
using Accounting.Inventory.Application.StockTransfers.DTOs;
using Accounting.Inventory.Application.StockTransfers.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Accounting.API.Controllers.Inventory;

[ApiController]
[Authorize]
[Route("api/inventory/stock-transfers")]
public sealed class InventoryStockTransfersController : ControllerBase
{
    private readonly IInventoryStockTransferService _transferService;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public InventoryStockTransfersController(
        IInventoryStockTransferService transferService,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _transferService = transferService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateInventoryStockTransferRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        var result = await _transferService.CreateAsync(
            tenantId, companyId, request, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { transferId = result.Id },
            result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        var result = await _transferService.GetAllAsync(
            tenantId, companyId, cancellationToken);

        return Ok(result);
    }

    [HttpGet("{transferId:guid}")]
    public async Task<IActionResult> GetById(
        Guid transferId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        var result = await _transferService.GetByIdAsync(
            tenantId, companyId, transferId, cancellationToken);

        return result == null ? NotFound() : Ok(result);
    }

    [HttpPost("{transferId:guid}/post")]
    public async Task<IActionResult> Post(
        Guid transferId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdValue, out var userId))
            return Unauthorized("Valid user identity is required.");

        var result = await _transferService.PostAsync(
            tenantId, companyId, transferId, userId, cancellationToken);

        return Ok(result);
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
}
