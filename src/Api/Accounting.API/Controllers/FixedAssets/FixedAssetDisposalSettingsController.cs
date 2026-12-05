
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Disposal.DTOs;
using Accounting.FixedAssets.Application.Disposal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.FixedAssets;

[ApiController]
[Authorize]
[Route("api/fixed-assets/disposal-settings")]
public sealed class FixedAssetDisposalSettingsController : ControllerBase
{
    private readonly SaveFixedAssetDisposalSettingsService _saveService;
    private readonly GetFixedAssetDisposalSettingsService _getService;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public FixedAssetDisposalSettingsController(
        SaveFixedAssetDisposalSettingsService saveService,
        GetFixedAssetDisposalSettingsService getService,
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
            return BadRequest("A tenant and company must be selected.");

        var result = await _getService.ExecuteAsync(
            _tenantContext.TenantId!.Value,
            _companyContext.CompanyId!.Value,
            accountingBookId,
            cancellationToken);

        return result is null ? NotFound() : Ok(result);
    }

    [HttpPut("{accountingBookId:guid}")]
    public async Task<IActionResult> Save(
        Guid accountingBookId,
        [FromBody] UpdateFixedAssetDisposalSettingsRequest request,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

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
