
using System.Security.Claims;
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Budgets.DTOs;
using Accounting.FixedAssets.Application.Budgets.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.FixedAssets;

[Route("api/fixed-assets/budgets")]
[ApiController]
[Authorize]
public sealed class FixedAssetBudgetVarianceController : ControllerBase
{
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly GetFixedAssetBudgetVarianceService _service;
    private readonly ExportFixedAssetBudgetVarianceService _exportService;

    public FixedAssetBudgetVarianceController(
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        GetFixedAssetBudgetVarianceService service,
        ExportFixedAssetBudgetVarianceService exportService)
    {
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _service = service;
        _exportService = exportService;
    }

    [HttpGet("{accountingBookId:guid}/variance")]
    public async Task<IActionResult> GetVariance(
        Guid accountingBookId,
        [FromQuery] int fiscalYear,
        [FromQuery] Guid? categoryId,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant ||
            !_companyContext.HasCompany)
        {
            return BadRequest(
                "A tenant and company must be selected.");
        }

        if (!Guid.TryParse(
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value,
                out _))
        {
            return Unauthorized();
        }

        try
        {
            var query = new FixedAssetBudgetVarianceQuery(
                fiscalYear,
                categoryId);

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
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{accountingBookId:guid}/variance/export")]
    public async Task<IActionResult> ExportVariance(
        Guid accountingBookId,
        [FromQuery] int fiscalYear,
        [FromQuery] Guid? categoryId,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant ||
            !_companyContext.HasCompany)
        {
            return BadRequest(
                "A tenant and company must be selected.");
        }

        if (!Guid.TryParse(
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value,
                out _))
        {
            return Unauthorized();
        }

        try
        {
            var query = new FixedAssetBudgetVarianceQuery(
                fiscalYear,
                categoryId);

            var file = await _exportService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                query,
                cancellationToken);

            return File(
                file,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"FixedAssetBudgetVariance_{fiscalYear}.xlsx");
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
