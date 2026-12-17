
using Accounting.Domain.Common.Interfaces;
using Accounting.Inventory.Application.StockLedger.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.Inventory;

[ApiController]
[Authorize(Roles = "CompanyAdmin")]
[Route("api/inventory/stock-ledger/backfill")]
public sealed class StockLedgerBackfillController : ControllerBase
{
    private readonly IStockLedgerBackfillService _backfillService;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public StockLedgerBackfillController(
        IStockLedgerBackfillService backfillService,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _backfillService = backfillService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpPost]
    public async Task<IActionResult> Execute(
        CancellationToken cancellationToken)
    {
         if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        var result = await _backfillService.ExecuteAsync(
            tenantId,
            companyId,
            cancellationToken);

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
