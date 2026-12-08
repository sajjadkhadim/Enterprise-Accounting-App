
using System.Security.Claims;
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Reconciliation.DTOs;
using Accounting.FixedAssets.Application.Reconciliation.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.FixedAssets;

[ApiController]
[Authorize]
[Route("api/fixed-assets/reconciliation")]
public sealed class FixedAssetGlReconciliationController : ControllerBase
{
    private readonly GetFixedAssetGlReconciliationService _service;
    private readonly RecordFixedAssetOpeningBalanceService _recordOpeningBalanceService;
    private readonly CorrectFixedAssetOpeningBalanceHistoryService _correctionService;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public FixedAssetGlReconciliationController(
        GetFixedAssetGlReconciliationService service,
        RecordFixedAssetOpeningBalanceService recordOpeningBalanceService,
        CorrectFixedAssetOpeningBalanceHistoryService correctionService,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _service = service;
        _recordOpeningBalanceService = recordOpeningBalanceService;
        _correctionService = correctionService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpGet("{accountingBookId:guid}")]
    public async Task<ActionResult<FixedAssetGlReconciliationResponse>> Get(
        Guid accountingBookId,
        [FromQuery] DateOnly asOfDate,
        [FromQuery] Guid? categoryId,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdClaim, out _))
            return Unauthorized();

        var query = new FixedAssetGlReconciliationQuery(asOfDate, categoryId);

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
        catch (ArgumentException exception)
        {
            return BadRequest(exception.Message);
        }
        catch (InvalidOperationException exception)
        {
            return BadRequest(exception.Message);
        }
    }

    [HttpPost("{accountingBookId:guid}/opening-balance")]
    public async Task<IActionResult> RecordOpeningBalance(
        Guid accountingBookId,
        [FromBody] RecordFixedAssetOpeningBalanceRequest request,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdClaim, out _))
            return Unauthorized();

        await _recordOpeningBalanceService.ExecuteAsync(
            _tenantContext.TenantId!.Value,
            _companyContext.CompanyId!.Value,
            accountingBookId,
            request.FixedAssetId,
            request.EffectiveDate,
            cancellationToken);

        return Ok(new
        {
            message = "Fixed asset opening balance recorded successfully."
        });
    }

    [HttpPost("{accountingBookId:guid}/opening-balances")]
    public async Task<IActionResult> RecordBookOpeningBalances(
        Guid accountingBookId,
        [FromBody] RecordFixedAssetBookOpeningBalancesRequest request,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdClaim, out _))
            return Unauthorized();

        var recordedCount =
            await _recordOpeningBalanceService.ExecuteForAccountingBookAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                request.EffectiveDate,
                cancellationToken);

        return Ok(new
        {
            message = "Opening balances processed successfully.",
            recordedCount
        });
    }

    [HttpPost("{accountingBookId:guid}/opening-balance-corrections")]
    public async Task<IActionResult> CorrectOpeningBalanceHistory(
        Guid accountingBookId,
        [FromQuery] DateOnly effectiveDate,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdClaim, out _))
            return Unauthorized();

        try
        {
            var correctedCount = await _correctionService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                effectiveDate,
                cancellationToken);

            return Ok(new
            {
                message = "Opening balance history correction completed.",
                correctedCount
            });
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { error = exception.Message });
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new { error = exception.Message });
        }
    }
}
