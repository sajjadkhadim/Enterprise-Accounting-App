
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Depreciation.DTOs;
using Accounting.FixedAssets.Application.Depreciation.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.FixedAssets;

[ApiController]
[Authorize]
[Route("api/fixed-assets/depreciation-schedule")]
public sealed class FixedAssetDepreciationScheduleController : ControllerBase
{
    private readonly ForecastFixedAssetDepreciationService _service;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public FixedAssetDepreciationScheduleController(
        ForecastFixedAssetDepreciationService service,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _service = service;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpPost("{accountingBookId:guid}/{assetId:guid}")]
    public async Task<IActionResult> Forecast(
        Guid accountingBookId,
        Guid assetId,
        [FromBody] FixedAssetDepreciationForecastRequest request,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        try
        {
            var result = await _service.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                assetId,
                request,
                cancellationToken);

            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
}
