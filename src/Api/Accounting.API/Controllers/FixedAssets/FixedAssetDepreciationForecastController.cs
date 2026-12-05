
using System.Security.Claims;
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Budgets.DTOs;
using Accounting.FixedAssets.Application.Budgets.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.FixedAssets;

[ApiController]
[Authorize]
[Route("api/fixed-assets/budgets")]
public sealed class FixedAssetDepreciationForecastController : ControllerBase
{
    private readonly GetFixedAssetDepreciationForecastService _forecastService;
    private readonly ExportFixedAssetDepreciationForecastService _exportService;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public FixedAssetDepreciationForecastController(
        GetFixedAssetDepreciationForecastService forecastService,
        ExportFixedAssetDepreciationForecastService exportService,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _forecastService = forecastService;
        _exportService = exportService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpGet("{accountingBookId:guid}/depreciation-forecast")]
    [ProducesResponseType(
        typeof(FixedAssetDepreciationForecastResponse),
        StatusCodes.Status200OK)]
    public async Task<IActionResult> GetForecast(
        Guid accountingBookId,
        [FromQuery] DateOnly startDate,
        [FromQuery] DateOnly endDate,
        [FromQuery] Guid? categoryId,
        [FromQuery] Guid? fixedAssetId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("A tenant and company must be selected.");

        var query = new FixedAssetDepreciationForecastQuery(
            startDate,
            endDate,
            categoryId,
            fixedAssetId);

        try
        {
            var result = await _forecastService.ExecuteAsync(
                tenantId,
                companyId,
                accountingBookId,
                query,
                cancellationToken);

            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (NotSupportedException ex)
        {
            return BadRequest(new { message = ex.Message });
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

    [HttpGet("{accountingBookId:guid}/depreciation-forecast/export")]
    public async Task<IActionResult> ExportForecast(
        Guid accountingBookId,
        [FromQuery] DateOnly startDate,
        [FromQuery] DateOnly endDate,
        [FromQuery] Guid? categoryId,
        [FromQuery] Guid? fixedAssetId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("A tenant and company must be selected.");

        var query = new FixedAssetDepreciationForecastQuery(
            startDate,
            endDate,
            categoryId,
            fixedAssetId);

        try
        {
            var file = await _exportService.ExecuteAsync(
                tenantId,
                companyId,
                accountingBookId,
                query,
                cancellationToken);

            var fileName =
                $"fixed-asset-depreciation-forecast-{startDate:yyyyMMdd}-{endDate:yyyyMMdd}.xlsx";

            return File(
                file,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (NotSupportedException ex)
        {
            return BadRequest(new { message = ex.Message });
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

    private bool TryGetContext(
        out Guid tenantId,
        out Guid companyId)
    {
        tenantId = Guid.Empty;
        companyId = Guid.Empty;

        if (!_tenantContext.HasTenant ||
            !_companyContext.HasCompany)
            return false;

        var userIdClaim =
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdClaim, out var userId) ||
            userId == Guid.Empty)
            return false;

        tenantId = _tenantContext.TenantId!.Value;
        companyId = _companyContext.CompanyId!.Value;

        return true;
    }
}
