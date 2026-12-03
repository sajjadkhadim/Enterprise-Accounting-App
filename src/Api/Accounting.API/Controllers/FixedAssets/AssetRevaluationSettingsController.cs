using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Revaluations.DTOs;
using Accounting.FixedAssets.Application.Revaluations.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.FixedAssets;

[ApiController]
[Authorize]
[Route("api/fixed-assets/revaluation-settings")]
public sealed class AssetRevaluationSettingsController : ControllerBase
{
    private readonly UpdateAssetRevaluationSettingsService _updateService;
    private readonly GetAssetRevaluationSettingsService _getService;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public AssetRevaluationSettingsController(
        UpdateAssetRevaluationSettingsService updateService,
        GetAssetRevaluationSettingsService getService,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _updateService = updateService;
        _getService = getService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpGet]
    public async Task<IActionResult> Get(
        [FromQuery] Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("A tenant and company must be selected.");

        var result = await _getService.ExecuteAsync(
            tenantId,
            companyId,
            accountingBookId,
            cancellationToken);

        return result is null ? NotFound() : Ok(result);
    }

    [HttpPut]
    public async Task<IActionResult> Update(
        [FromQuery] Guid accountingBookId,
        [FromBody] UpdateAssetRevaluationSettingsRequest request,
        CancellationToken cancellationToken)
    {
       if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("A tenant and company must be selected.");

        var result = await _updateService.ExecuteAsync(
            tenantId,
            companyId,
            accountingBookId,
            request,
            cancellationToken);

        return Ok(result);
    }

    private bool TryGetContext(out Guid tenantId, out Guid companyId)
    {
        tenantId = Guid.Empty;
        companyId = Guid.Empty;

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return false;

        tenantId = _tenantContext.TenantId!.Value;
        companyId = _companyContext.CompanyId!.Value;

        return tenantId != Guid.Empty && companyId != Guid.Empty;
    }
}