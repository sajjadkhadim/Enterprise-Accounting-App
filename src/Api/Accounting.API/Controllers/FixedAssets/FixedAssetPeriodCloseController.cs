using System.Security.Claims;
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Periods.DTOs;
using Accounting.FixedAssets.Application.Periods.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.FixedAssets;

[ApiController]
[Authorize]
[Route("api/fixed-assets/period-close")]
public sealed class FixedAssetPeriodCloseController : ControllerBase
{
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly GetFixedAssetPeriodCloseReadinessService _service;

    public FixedAssetPeriodCloseController(
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        GetFixedAssetPeriodCloseReadinessService service)
    {
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _service = service;
    }

    [HttpGet("{accountingBookId:guid}/readiness")]
    public async Task<IActionResult> GetReadiness(
        Guid accountingBookId,
        [FromQuery] DateOnly periodStartDate,
        [FromQuery] DateOnly periodEndDate,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdClaim, out _))
            return Unauthorized();

        try
        {
            var result = await _service.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                new FixedAssetPeriodCloseReadinessQuery(
                    periodStartDate,
                    periodEndDate),
                cancellationToken);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
}