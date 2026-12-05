
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Assets.DTOs;
using Accounting.FixedAssets.Application.Assets.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.FixedAssets;

[ApiController]
[Authorize]
[Route("api/fixed-assets/register")]
public sealed class FixedAssetRegisterController : ControllerBase
{
    private readonly GetFixedAssetRegisterService _registerService;
    private readonly ExportFixedAssetRegisterService _exportService;
    private readonly ExportFixedAssetRegisterPdfService _pdfExportService;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public FixedAssetRegisterController(
        GetFixedAssetRegisterService registerService,
        ExportFixedAssetRegisterService exportService,
        ExportFixedAssetRegisterPdfService pdfExportService,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _registerService = registerService;
        _exportService = exportService;
        _pdfExportService = pdfExportService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpGet]
    public async Task<IActionResult> GetRegister(
        [FromQuery] Guid accountingBookId,
        [FromQuery] FixedAssetRegisterQuery query,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        if (accountingBookId == Guid.Empty)
            return BadRequest("Accounting book ID is required.");

        try
        {
            var result = await _registerService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                query,
                cancellationToken);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("export")]
    public async Task<IActionResult> ExportRegister(
        [FromQuery] Guid accountingBookId,
        [FromQuery] FixedAssetRegisterQuery query,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        if (accountingBookId == Guid.Empty)
            return BadRequest("Accounting book ID is required.");

        try
        {
            var file = await _exportService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                query,
                cancellationToken);

            return File(
                file,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"FixedAssetRegister_{DateTime.UtcNow:yyyyMMdd_HHmmss}.xlsx");
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("export/pdf")]
    public async Task<IActionResult> ExportRegisterPdf(
    [FromQuery] Guid accountingBookId,
    [FromQuery] FixedAssetRegisterQuery query,
    CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        if (accountingBookId == Guid.Empty)
            return BadRequest("Accounting book ID is required.");

        try
        {
            var file = await _pdfExportService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                query,
                cancellationToken);

            return File(
                file,
                "application/pdf",
                $"FixedAssetRegister_{DateTime.UtcNow:yyyyMMdd_HHmmss}.pdf");
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
