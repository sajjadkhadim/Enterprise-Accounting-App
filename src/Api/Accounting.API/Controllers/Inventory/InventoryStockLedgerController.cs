
using System;
using System.Threading;
using System.Threading.Tasks;
using Accounting.Domain.Common.Interfaces;
using Accounting.Inventory.Application.StockLedger.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.Inventory;

[ApiController]
[Authorize]
[Route("api/inventory/stock-ledger")]
public class InventoryStockLedgerController : ControllerBase
{
    private readonly IInventoryStockLedgerService _stockLedgerService;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public InventoryStockLedgerController(
        IInventoryStockLedgerService stockLedgerService,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _stockLedgerService = stockLedgerService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpGet("items/{inventoryItemId:guid}/history")]
    public async Task<IActionResult> GetItemHistory(
        Guid inventoryItemId,
        [FromQuery] Guid? warehouseId,
        [FromQuery] Guid? warehouseLocationId,
        CancellationToken ct)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is unavailable.");

        var result = await _stockLedgerService.GetItemHistoryAsync(
            tenantId,
            companyId,
            inventoryItemId,
            warehouseId,
            warehouseLocationId,
            ct);

        return Ok(result);
    }

    [HttpGet("balances")]
    public async Task<IActionResult> GetStockBalances(
        [FromQuery] Guid? warehouseId,
        CancellationToken ct)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is unavailable.");

        var result = await _stockLedgerService.GetStockBalancesAsync(
            tenantId,
            companyId,
            warehouseId,
            ct);

        return Ok(result);
    }

    [HttpGet("items/{inventoryItemId:guid}/warehouses/{warehouseId:guid}/on-hand")]
    public async Task<IActionResult> GetOnHandQuantity(
        Guid inventoryItemId,
        Guid warehouseId,
        [FromQuery] Guid? warehouseLocationId,
        CancellationToken ct)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is unavailable.");

        var quantity = await _stockLedgerService.GetOnHandQuantityAsync(
            tenantId,
            companyId,
            inventoryItemId,
            warehouseId,
            warehouseLocationId,
            ct);

        return Ok(new { inventoryItemId, warehouseId, warehouseLocationId, onHandQuantity = quantity });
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
