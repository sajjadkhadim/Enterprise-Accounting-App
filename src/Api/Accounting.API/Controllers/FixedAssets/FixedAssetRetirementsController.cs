
using System.Security.Claims;
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Retirement.DTOs;
using Accounting.FixedAssets.Application.Retirement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.FixedAssets;

[Authorize]
[ApiController]
[Route("api/fixed-assets/retirements")]
public sealed class FixedAssetRetirementsController : ControllerBase
{
    private readonly CreateFixedAssetRetirementService _createService;
    private readonly GetFixedAssetRetirementService _getService;
    private readonly ListFixedAssetRetirementsService _listService;
    private readonly UpdateFixedAssetRetirementService _updateService;
    private readonly SubmitFixedAssetRetirementService _submitService;
    private readonly ApproveFixedAssetRetirementService _approveService;
    private readonly RejectFixedAssetRetirementService _rejectService;
    private readonly CancelFixedAssetRetirementService _cancelService;
    private readonly CompleteFixedAssetRetirementService _completeService;
    private readonly GetFixedAssetRetirementReportService _getReportService;
    private readonly ExportFixedAssetRetirementReportToExcelService _exportReportToExcelService;
    private readonly ExportFixedAssetRetirementReportToPdfService _exportReportToPdfService;
    private readonly GetFixedAssetRetirementHistoryService _historyService;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public FixedAssetRetirementsController(
        CreateFixedAssetRetirementService createService,
        GetFixedAssetRetirementService getService,
        ListFixedAssetRetirementsService listService,
        UpdateFixedAssetRetirementService updateService,
        SubmitFixedAssetRetirementService submitService,
        ApproveFixedAssetRetirementService approveService,
        RejectFixedAssetRetirementService rejectService,
        CancelFixedAssetRetirementService cancelService,
        CompleteFixedAssetRetirementService completeService,
        GetFixedAssetRetirementReportService getReportService,
        ExportFixedAssetRetirementReportToExcelService exportReportToExcelService,
        ExportFixedAssetRetirementReportToPdfService exportReportToPdfService,
        GetFixedAssetRetirementHistoryService historyService,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _createService = createService;
        _getService = getService;
        _listService = listService;
        _updateService = updateService;
        _submitService = submitService;
        _approveService = approveService;
        _rejectService = rejectService;
        _cancelService = cancelService;
        _completeService = completeService;
        _getReportService = getReportService;
        _exportReportToExcelService = exportReportToExcelService;
        _exportReportToPdfService = exportReportToPdfService;
        _historyService = historyService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    private bool TryGetContext(out Guid tenantId, out Guid companyId)
    {
        tenantId = Guid.Empty;
        companyId = Guid.Empty;

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return false;

        tenantId = _tenantContext.TenantId!.Value;
        companyId = _companyContext.CompanyId!.Value;

        return true;
    }

    private bool TryGetUserId(out Guid userId)
    {
        userId = Guid.Empty;
        return Guid.TryParse(
            User.FindFirst(ClaimTypes.NameIdentifier)?.Value,
            out userId);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromQuery] Guid accountingBookId,
        [FromBody] CreateFixedAssetRetirementRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out _, out _))
            return BadRequest("A tenant and company must be selected.");

        if (!TryGetUserId(out var userId))
            return Unauthorized("User Authentication failed!");

        var result = await _createService.ExecuteAsync(
            accountingBookId, 
            request, 
            userId,
            cancellationToken);

        return CreatedAtAction(
            nameof(Get),
            new { accountingBookId, retirementId = result.Id },
            result);
    }

    [HttpGet("{accountingBookId:guid}/{retirementId:guid}")]
    public async Task<IActionResult> Get(
        Guid accountingBookId,
        Guid retirementId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("A tenant and company must be selected.");

        var result = await _getService.ExecuteAsync(
            tenantId, companyId, accountingBookId, retirementId,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("A tenant and company must be selected.");

        var result = await _listService.ExecuteAsync(
            tenantId, companyId, accountingBookId, cancellationToken);

        return Ok(result);
    }

    [HttpPut("{accountingBookId:guid}/{retirementId:guid}")]
    public async Task<IActionResult> Update(
        Guid accountingBookId,
        Guid retirementId,
        [FromBody] UpdateFixedAssetRetirementRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out _, out _))
            return BadRequest("A tenant and company must be selected.");

        if (!TryGetUserId(out var userId))
            return Unauthorized("User Authentication failed!");

        var result = await _updateService.ExecuteAsync(
            accountingBookId, 
            retirementId, 
            request, 
            userId,
            cancellationToken);

        return Ok(result);
    }

    [HttpPost("{accountingBookId:guid}/{retirementId:guid}/submit")]
    public async Task<IActionResult> Submit(
        Guid accountingBookId,
        Guid retirementId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out _, out _))
            return BadRequest("A tenant and company must be selected.");

        if (!TryGetUserId(out var userId))
            return Unauthorized("User Authentication failed!");

        var result = await _submitService.ExecuteAsync(
            accountingBookId,
            retirementId,
            userId,
            cancellationToken);

        return Ok(result);
    }

    [HttpPost("{accountingBookId:guid}/{retirementId:guid}/approve")]
    public async Task<IActionResult> Approve(
        Guid accountingBookId,
        Guid retirementId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out _, out _))
            return BadRequest("A tenant and company must be selected.");

        if (!TryGetUserId(out var userId))
            return Unauthorized("User Authentication failed!");

        var result = await _approveService.ExecuteAsync(
            accountingBookId,
            retirementId,
            userId,
            cancellationToken);

        return Ok(result);
    }

    [HttpPost("{accountingBookId:guid}/{retirementId:guid}/reject")]
    public async Task<IActionResult> Reject(
        Guid accountingBookId,
        Guid retirementId,
        [FromBody] RejectFixedAssetRetirementRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out _, out _))
            return BadRequest("A tenant and company must be selected.");

        if (!TryGetUserId(out var userId))
            return Unauthorized("User Authentication failed!");

        var result = await _rejectService.ExecuteAsync(
            accountingBookId,
            retirementId,
            userId,
            request.Reason,
            cancellationToken);

        return Ok(result);
    }

    [HttpPost("{accountingBookId:guid}/{retirementId:guid}/cancel")]
    public async Task<IActionResult> Cancel(
        Guid accountingBookId,
        Guid retirementId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out _, out _))
            return BadRequest("A tenant and company must be selected.");

        if (!TryGetUserId(out var userId))
            return Unauthorized("User Authentication failed!");

        var result = await _cancelService.ExecuteAsync(
            accountingBookId,
            retirementId,
            userId,
            cancellationToken);

        return Ok(result);
    }

    [HttpPost("{accountingBookId:guid}/{retirementId:guid}/complete")]
    public async Task<IActionResult> Complete(
        Guid accountingBookId,
        Guid retirementId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out _, out _) || !TryGetUserId(out var userId))
            return Unauthorized();

        var result = await _completeService.ExecuteAsync(
            accountingBookId, retirementId, userId, cancellationToken);

        return Ok(result);
    }

    [HttpGet("report")]
    public async Task<IActionResult> GetReport(
    [FromQuery] Guid accountingBookId,
    [FromQuery] string currencyCode,
    [FromQuery] DateOnly? fromDate,
    [FromQuery] DateOnly? toDate,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("A tenant and company must be selected.");

        var result = await _getReportService.ExecuteAsync(
            tenantId,
            companyId,
            accountingBookId,
            currencyCode,
            fromDate,
            toDate,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("report/excel")]
    public async Task<IActionResult> ExportReportToExcel(
    [FromQuery] Guid accountingBookId,
    [FromQuery] string currencyCode,
    [FromQuery] DateOnly? fromDate,
    [FromQuery] DateOnly? toDate,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("A tenant and company must be selected.");

        var file = await _exportReportToExcelService.ExecuteAsync(
            tenantId,
            companyId,
            accountingBookId,
            currencyCode,
            fromDate,
            toDate,
            cancellationToken);

        var fileName = $"fixed-asset-retirements-{DateTime.UtcNow:yyyyMMddHHmmss}.xlsx";

        return File(
            file,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            fileName);
    }

    [HttpGet("report/pdf")]
    public async Task<IActionResult> ExportReportToPdf(
    [FromQuery] Guid accountingBookId,
    [FromQuery] string currencyCode,
    [FromQuery] DateOnly? fromDate,
    [FromQuery] DateOnly? toDate,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("A tenant and company must be selected.");

        var file = await _exportReportToPdfService.ExecuteAsync(
            tenantId,
            companyId,
            accountingBookId,
            currencyCode,
            fromDate,
            toDate,
            cancellationToken);

        var fileName = $"fixed-asset-retirements-{DateTime.UtcNow:yyyyMMddHHmmss}.pdf";

        return File(file, "application/pdf", fileName);
    }

    [HttpGet("{accountingBookId}/{retirementId}/history")]
    public async Task<IActionResult> GetHistory(
    Guid accountingBookId,
    Guid retirementId,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("A tenant and company must be selected.");

        var result = await _historyService.ExecuteAsync(
            tenantId,
            companyId,
            accountingBookId,
            retirementId,
            cancellationToken);

        return Ok(result);
    }
}
