
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Transfers.DTOs;
using Accounting.FixedAssets.Application.Transfers.Services;
using Accounting.Infrastructure.Persistence.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.FixedAssets;

[ApiController]
[Route("api/fixed-assets/intercompany-settings")]
[Authorize]
public sealed class FixedAssetIntercompanySettingsController : ControllerBase
{
    private readonly SaveFixedAssetIntercompanySettingsService _saveService;
    private readonly GetFixedAssetIntercompanySettingsService _getService;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public FixedAssetIntercompanySettingsController(
        SaveFixedAssetIntercompanySettingsService saveService,
        GetFixedAssetIntercompanySettingsService getService,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _saveService = saveService;
        _getService = getService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpGet("{accountingBookId:guid}")]
    public async Task<IActionResult> Get(
        Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return Unauthorized();

        var result = await _getService.ExecuteAsync(
            _tenantContext.TenantId!.Value,
            _companyContext.CompanyId!.Value,
            accountingBookId,
            cancellationToken);

        if (result is null)
            return NotFound();

        return Ok(result);
    }

    [HttpPut("{accountingBookId:guid}")]
    public async Task<IActionResult> Save(
        Guid accountingBookId,
        [FromBody] FixedAssetIntercompanySettingsRequest request,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return Unauthorized();

        try
        {
            var result = await _saveService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                request,
                cancellationToken);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
