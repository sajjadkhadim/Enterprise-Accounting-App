using System.Security.Claims;
using Accounting.CashManagement.Application.Forecasting.DTOs;
using Accounting.CashManagement.Application.Forecasting.Services;
using Accounting.CashManagement.Domain.Forecasting.Enums;
using Accounting.Domain.Common.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.CashManagement;

[ApiController]
[Authorize]
[Route("api/cash-management/forecast-adjustments")]
public sealed class ForecastAdjustmentsController : ControllerBase
{
    private readonly CreateForecastAdjustmentService _createService;
    private readonly ForecastAdjustmentInquiryService _inquiryService;
    private readonly SubmitForecastAdjustmentService _submitService;
    private readonly ApproveForecastAdjustmentService _approveService;
    private readonly RejectForecastAdjustmentService _rejectService;
    private readonly CancelForecastAdjustmentService _cancelService;
    private readonly ForecastAdjustmentListService _listService;
    private readonly UpdateForecastAdjustmentService _updateService;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public ForecastAdjustmentsController(
        CreateForecastAdjustmentService createService,
        ForecastAdjustmentInquiryService inquiryService,
        SubmitForecastAdjustmentService submitService,
        ApproveForecastAdjustmentService approveService,
        RejectForecastAdjustmentService rejectService,
        CancelForecastAdjustmentService cancelService,
        ForecastAdjustmentListService listService,
        UpdateForecastAdjustmentService updateService,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _createService = createService;
        _inquiryService = inquiryService;
        _submitService = submitService;
        _approveService = approveService;
        _rejectService = rejectService;
        _cancelService = cancelService;
        _listService = listService;
        _updateService = updateService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateForecastAdjustmentRequest request,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return Unauthorized();

        var userId = GetCurrentUserId();
        if (userId is null)
            return Unauthorized();

        var result = await _createService.ExecuteAsync(
            request,
            userId.Value,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { adjustmentId = result.Id },
            result);
    }

    [HttpGet("{adjustmentId:guid}")]
    public async Task<IActionResult> GetById(
        Guid adjustmentId,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return Unauthorized();

        var result = await _inquiryService.ExecuteAsync(
            adjustmentId,
            cancellationToken);

        return Ok(result);
    }

    [HttpPost("{adjustmentId:guid}/submit")]
    public async Task<IActionResult> Submit(
        Guid adjustmentId,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return Unauthorized();

        var result = await _submitService.ExecuteAsync(
            adjustmentId,
            cancellationToken);

        return Ok(result);
    }

    [HttpPost("{adjustmentId:guid}/approve")]
    public async Task<IActionResult> Approve(
        Guid adjustmentId,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return Unauthorized();

        var userId = GetCurrentUserId();
        if (userId is null)
            return Unauthorized();

        var result = await _approveService.ExecuteAsync(
            adjustmentId,
            userId.Value,
            cancellationToken);

        return Ok(result);
    }

    [HttpPost("{adjustmentId:guid}/reject")]
    public async Task<IActionResult> Reject(
        Guid adjustmentId,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return Unauthorized();

        var result = await _rejectService.ExecuteAsync(
            adjustmentId,
            cancellationToken);

        return Ok(result);
    }

    [HttpPost("{adjustmentId:guid}/cancel")]
    public async Task<IActionResult> Cancel(
        Guid adjustmentId,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return Unauthorized();

        var result = await _cancelService.ExecuteAsync(
            adjustmentId,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> Search(
    [FromQuery] Guid accountingBookId,
    [FromQuery] ForecastAdjustmentStatus? status = null,
    [FromQuery] DateOnly? expectedDateFrom = null,
    [FromQuery] DateOnly? expectedDateTo = null,
    [FromQuery] Guid? bankAccountId = null,
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 20,
    CancellationToken cancellationToken = default)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return Unauthorized();

        var result = await _listService.ExecuteAsync(
            accountingBookId,
            status,
            expectedDateFrom,
            expectedDateTo,
            bankAccountId,
            pageNumber,
            pageSize,
            cancellationToken);

        return Ok(result);
    }

    [HttpPut("{adjustmentId:guid}")]
    public async Task<ActionResult<ForecastAdjustmentResponse>> Update(
    Guid adjustmentId,
    UpdateForecastAdjustmentRequest request,
    CancellationToken cancellationToken)
    {
        var result = await _updateService.ExecuteAsync(
            adjustmentId,
            request,
            cancellationToken);

        return Ok(result);
    }

    private Guid? GetCurrentUserId()
    {
        var userIdValue =
            User.FindFirstValue(ClaimTypes.NameIdentifier) ??
            User.FindFirstValue("sub");

        return Guid.TryParse(userIdValue, out var userId)
            ? userId
            : null;
    }
}