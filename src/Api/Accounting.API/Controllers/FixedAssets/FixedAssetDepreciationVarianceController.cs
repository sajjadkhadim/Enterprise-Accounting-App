
using System.Security.Claims;
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Depreciation.DTOs;
using Accounting.FixedAssets.Application.Depreciation.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.FixedAssets;

[ApiController]
[Authorize]
[Route("api/fixed-assets/depreciation-variance")]
public sealed class FixedAssetDepreciationVarianceController : ControllerBase
{
    private readonly GetFixedAssetDepreciationVarianceService _service;
    private readonly ExportFixedAssetDepreciationVarianceService _exportService;
    private readonly ExportFixedAssetDepreciationVariancePdfService _pdfExportService;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public FixedAssetDepreciationVarianceController(
        GetFixedAssetDepreciationVarianceService service,
        ExportFixedAssetDepreciationVarianceService exportService,
        ExportFixedAssetDepreciationVariancePdfService pdfExportService,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _service = service;
        _exportService = exportService;
        _pdfExportService = pdfExportService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpGet("{accountingBookId:guid}")]
    [ProducesResponseType(
        typeof(FixedAssetDepreciationVarianceReportResponse),
        StatusCodes.Status200OK)]
    public async Task<IActionResult> GetVarianceReport(
        Guid accountingBookId,
        [FromQuery] DateOnly periodStartDate,
        [FromQuery] DateOnly periodEndDate,
        [FromQuery] Guid? categoryId,
        [FromQuery] Guid? fixedAssetId,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        var userIdClaim =
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdClaim, out var userId) ||
            userId == Guid.Empty)
            return Unauthorized();

        var query = new FixedAssetDepreciationVarianceQuery(
            periodStartDate,
            periodEndDate,
            categoryId,
            fixedAssetId);

        try
        {
            var result = await _service.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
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

    [HttpGet("{accountingBookId:guid}/export")]
    public async Task<IActionResult> ExportVarianceReport(
    Guid accountingBookId,
    [FromQuery] DateOnly periodStartDate,
    [FromQuery] DateOnly periodEndDate,
    [FromQuery] Guid? categoryId,
    [FromQuery] Guid? fixedAssetId,
    CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        var userIdClaim =
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdClaim, out var userId) ||
            userId == Guid.Empty)
            return Unauthorized();

        var query = new FixedAssetDepreciationVarianceQuery(
            periodStartDate,
            periodEndDate,
            categoryId,
            fixedAssetId);

        try
        {
            var file = await _exportService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                query,
                cancellationToken);

            return File(
                file.Content,
                file.ContentType,
                file.FileName);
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

    [HttpGet("{accountingBookId:guid}/export/pdf")]
    public async Task<IActionResult> ExportVarianceReportPdf(
    Guid accountingBookId,
    [FromQuery] DateOnly periodStartDate,
    [FromQuery] DateOnly periodEndDate,
    [FromQuery] Guid? categoryId,
    [FromQuery] Guid? fixedAssetId,
    CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        var userIdClaim =
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdClaim, out var userId) ||
            userId == Guid.Empty)
            return Unauthorized();

        var query = new FixedAssetDepreciationVarianceQuery(
            periodStartDate,
            periodEndDate,
            categoryId,
            fixedAssetId);

        try
        {
            var file = await _pdfExportService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                query,
                cancellationToken);

            return File(
                file.Content,
                file.ContentType,
                file.FileName);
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
