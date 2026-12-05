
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
public sealed class FixedAssetDepreciationForecastPdfController : ControllerBase
{
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly GetFixedAssetDepreciationForecastService _forecastService;
    private readonly ExportFixedAssetDepreciationForecastPdfService _pdfService;

    public FixedAssetDepreciationForecastPdfController(
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        GetFixedAssetDepreciationForecastService forecastService,
        ExportFixedAssetDepreciationForecastPdfService pdfService)
    {
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _forecastService = forecastService;
        _pdfService = pdfService;
    }

    [HttpGet("{accountingBookId:guid}/depreciation-forecast/export/pdf")]
    [Produces("application/pdf")]
    public async Task<IActionResult> ExportPdf(
        Guid accountingBookId,
        [FromQuery] DateOnly startDate,
        [FromQuery] DateOnly endDate,
        [FromQuery] Guid? categoryId,
        [FromQuery] Guid? fixedAssetId,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
        {
            return BadRequest(
                "A tenant and company must be selected.");
        }

        var userIdClaim =
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        if (userId == Guid.Empty)
            return Unauthorized();

        try
        {
            var query = new FixedAssetDepreciationForecastQuery(
                startDate,
                endDate,
                categoryId,
                fixedAssetId);

            var response = await _forecastService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                query,
                cancellationToken);

            var pdfBytes = _pdfService.Execute(response);

            var fileName =
                $"Fixed-Asset-Depreciation-Forecast-{startDate:yyyyMMdd}-{endDate:yyyyMMdd}.pdf";

            return File(
                pdfBytes,
                "application/pdf",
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
}
