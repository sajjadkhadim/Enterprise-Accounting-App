
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Assets.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.FixedAssets;

[ApiController]
[Authorize]
[Route("api/fixed-assets/dashboard")]
public sealed class FixedAssetDashboardController : ControllerBase
{
    private readonly GetFixedAssetDashboardService _dashboardService;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public FixedAssetDashboardController(
        GetFixedAssetDashboardService dashboardService,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _dashboardService = dashboardService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpGet]
    public async Task<IActionResult> GetDashboard(
        [FromQuery] Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        if (accountingBookId == Guid.Empty)
            return BadRequest("Accounting book ID is required.");

        try
        {
            var result = await _dashboardService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                cancellationToken);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
