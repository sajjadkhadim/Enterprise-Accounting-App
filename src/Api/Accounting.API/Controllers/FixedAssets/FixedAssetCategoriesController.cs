
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Categories.DTOs;
using Accounting.FixedAssets.Application.Categories.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.FixedAssets;

[ApiController]
[Authorize]
[Route("api/fixed-assets/categories")]
public sealed class FixedAssetCategoriesController : ControllerBase
{
    private readonly CreateFixedAssetCategoryService _createService;
    private readonly GetFixedAssetCategoryService _getService;
    private readonly ChangeFixedAssetCategoryMeasurementModelService _changeMeasurementModelService;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public FixedAssetCategoriesController(
        CreateFixedAssetCategoryService createService,
        GetFixedAssetCategoryService getService,
        ChangeFixedAssetCategoryMeasurementModelService changeMeasurementModelService,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _createService = createService;
        _getService = getService;
        _changeMeasurementModelService = changeMeasurementModelService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromQuery] Guid accountingBookId,
        [FromBody] CreateFixedAssetCategoryRequest request,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        try
        {
            var result = await _createService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                request,
                cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { accountingBookId, categoryId = result.Id },
                result);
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

    [HttpGet("{accountingBookId:guid}/{categoryId:guid}")]
    public async Task<IActionResult> GetById(
        Guid accountingBookId,
        Guid categoryId,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        try
        {
            var result = await _getService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                categoryId,
                cancellationToken);

            return Ok(result);
        }
        catch (InvalidOperationException)
        {
            return NotFound();
        }
    }

    [HttpPut("{accountingBookId:guid}/{categoryId:guid}/measurement-model")]
    public async Task<IActionResult> ChangeMeasurementModel(
        Guid accountingBookId,
        Guid categoryId,
        [FromBody] ChangeFixedAssetCategoryMeasurementModelRequest request,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        try
        {
            await _changeMeasurementModelService.ExecuteAsync(
                accountingBookId,
                categoryId,
                request,
                cancellationToken);

            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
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
