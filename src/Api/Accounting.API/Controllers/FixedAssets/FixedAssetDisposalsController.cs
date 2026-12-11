using System.Security.Claims;
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Disposal.DTOs;
using Accounting.FixedAssets.Application.Disposal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.FixedAssets;

[ApiController]
[Authorize]
[Route("api/fixed-assets/disposals")]
public sealed class FixedAssetDisposalsController : ControllerBase
{
    private readonly CreateFixedAssetDisposalService _createService;
    private readonly GetFixedAssetDisposalService _getService;
    private readonly CreateFixedAssetDisposalJournalService _createJournalService;
    private readonly PostFixedAssetDisposalService _postService;
    private readonly ListFixedAssetDisposalsService _listService;
    private readonly SubmitFixedAssetDisposalService _submitService;
    private readonly ApproveFixedAssetDisposalService _approveService;
    private readonly RejectFixedAssetDisposalService _rejectService;
    private readonly CancelFixedAssetDisposalService _cancelService;
    private readonly GetFixedAssetDisposalReportService _reportService;
    private readonly ExportFixedAssetDisposalsExcelService _exportExcelService;
    private readonly ExportFixedAssetDisposalsPdfService _exportPdfService;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public FixedAssetDisposalsController(
        CreateFixedAssetDisposalService createService,
        GetFixedAssetDisposalService getService,
        CreateFixedAssetDisposalJournalService createJournalService,
        PostFixedAssetDisposalService postService,
        ListFixedAssetDisposalsService listService,
        SubmitFixedAssetDisposalService submitService,
        ApproveFixedAssetDisposalService approveService,
        RejectFixedAssetDisposalService rejectService,
        CancelFixedAssetDisposalService cancelService,
        GetFixedAssetDisposalReportService reportService,
        ExportFixedAssetDisposalsExcelService exportExcelService,
        ExportFixedAssetDisposalsPdfService exportPdfService,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _createService = createService;
        _getService = getService;
        _createJournalService = createJournalService;
        _postService = postService;
        _listService = listService;
        _submitService = submitService;
        _approveService = approveService;
        _rejectService = rejectService;
        _cancelService = cancelService;
        _reportService = reportService;
        _exportExcelService = exportExcelService;
        _exportPdfService = exportPdfService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromQuery] Guid accountingBookId,
        [FromBody] CreateFixedAssetDisposalRequest request,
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
                new { accountingBookId, disposalId = result.Id },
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

    [HttpGet("{accountingBookId:guid}/{disposalId:guid}")]
    public async Task<IActionResult> GetById(
        Guid accountingBookId,
        Guid disposalId,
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
                disposalId,
                cancellationToken);

            return Ok(result);
        }
        catch (InvalidOperationException)
        {
            return NotFound();
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
    [FromQuery] Guid accountingBookId,
    CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        try
        {
            var result = await _listService.ExecuteAsync(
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

    [HttpPost("{accountingBookId:guid}/{disposalId:guid}/journal")]
    public async Task<IActionResult> CreateJournal(
    Guid accountingBookId,
    Guid disposalId,
    CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        try
        {
            var result = await _createJournalService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                new CreateFixedAssetDisposalJournalRequest(disposalId),
                userId,
                cancellationToken);

            return Ok(result);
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


    [HttpPost("{accountingBookId:guid}/{disposalId:guid}/post")]
    public async Task<IActionResult> Post(
        Guid accountingBookId,
        Guid disposalId,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        try
        {
            var result = await _postService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                disposalId,
                userId,
                cancellationToken);

            return Ok(result);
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


    [HttpPost("{accountingBookId:guid}/{disposalId:guid}/submit")]
    public async Task<IActionResult> Submit(
        Guid accountingBookId,
        Guid disposalId,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        try
        {
            await _submitService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                disposalId,
                cancellationToken);

            return NoContent();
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

    [HttpPost("{accountingBookId:guid}/{disposalId:guid}/approve")]
    public async Task<IActionResult> Approve(
        Guid accountingBookId,
        Guid disposalId,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        try
        {
            await _approveService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                disposalId,
                cancellationToken);

            return NoContent();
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

    [HttpPost("{accountingBookId:guid}/{disposalId:guid}/reject")]
    public async Task<IActionResult> Reject(
        Guid accountingBookId,
        Guid disposalId,
        [FromBody] RejectFixedAssetDisposalRequest request,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        try
        {
            await _rejectService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                disposalId,
                request.Reason,
                cancellationToken);

            return NoContent();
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

    [HttpPost("{accountingBookId:guid}/{disposalId:guid}/cancel")]
    public async Task<IActionResult> Cancel(
        Guid accountingBookId,
        Guid disposalId,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        try
        {
            await _cancelService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                disposalId,
                cancellationToken);

            return NoContent();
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

    [HttpGet("report")]
    public async Task<IActionResult> GetReport(
    [FromQuery] Guid accountingBookId,
    [FromQuery] string currencyCode,
    [FromQuery] DateOnly? fromDate,
    [FromQuery] DateOnly? toDate,
    CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        try
        {
            var result = await _reportService.ExecuteAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                currencyCode,
                fromDate,
                toDate,
                cancellationToken);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("export/excel")]
    public async Task<IActionResult> ExportExcel(
    [FromQuery] Guid accountingBookId,
    [FromQuery] string currencyCode,
    [FromQuery] DateOnly? fromDate,
    [FromQuery] DateOnly? toDate,
    CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        var file = await _exportExcelService.ExecuteAsync(
             _tenantContext.TenantId!.Value,
            _companyContext.CompanyId!.Value,
            accountingBookId,
            currencyCode,
            fromDate,
            toDate,
            cancellationToken);

        var fileName = $"fixed-asset-disposals-{DateTime.UtcNow:yyyyMMddHHmmss}.xlsx";

        return File(
            file,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            fileName);
    }

    [HttpGet("export/pdf")]
    public async Task<IActionResult> ExportPdf(
    [FromQuery] Guid accountingBookId,
    [FromQuery] string currencyCode,
    [FromQuery] DateOnly? fromDate,
    [FromQuery] DateOnly? toDate,
    CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        var file = await _exportPdfService.ExecuteAsync(
            _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
            accountingBookId,
            currencyCode,
            fromDate,
            toDate,
            cancellationToken);

        var fileName = $"fixed-asset-disposals-{DateTime.UtcNow:yyyyMMddHHmmss}.pdf";

        return File(file, "application/pdf", fileName);
    }
}