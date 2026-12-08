using System.Security.Claims;
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Reconciliation.DTOs;
using Accounting.FixedAssets.Application.Reconciliation.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.FixedAssets;

[ApiController]
[Authorize]
[Route("api/fixed-assets/{accountingBookId:guid}/opening-balances")]
public sealed class FixedAssetOpeningBalancesController : ControllerBase
{
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly RecordFixedAssetOpeningBalanceService _service;

    public FixedAssetOpeningBalancesController(
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        RecordFixedAssetOpeningBalanceService service)
    {
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Record(
        Guid accountingBookId,
        [FromBody] RecordFixedAssetOpeningBalanceRequest request,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdClaim, out _))
            return Unauthorized();

        var tenantId = _tenantContext.TenantId!.Value;
        var companyId = _companyContext.CompanyId!.Value;

        await _service.ExecuteAsync(
            tenantId,
            companyId,
            accountingBookId,
            request.FixedAssetId,
            request.EffectiveDate,
            cancellationToken);

        return NoContent();
    }
}