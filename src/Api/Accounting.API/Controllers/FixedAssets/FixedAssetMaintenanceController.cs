
using System.Security.Claims;
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Maintenance.DTOs;
using Accounting.FixedAssets.Application.Maintenance.Interfaces;
using Accounting.FixedAssets.Application.Maintenance.Services;
using Accounting.FixedAssets.Domain.Maintenance.Enums;
using Accounting.FixedAssets.Domain.Maintenance.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.FixedAssets;

[ApiController]
[Authorize]
[Route("api/fixed-assets/maintenance")]
public sealed class FixedAssetMaintenanceController : ControllerBase
{
    private readonly IFixedAssetMaintenanceService _maintenanceService;
    private readonly IFixedAssetMaintenanceNotificationSettingsService _notificationSettingsService;
    private readonly IFixedAssetMaintenanceNotificationRecipientService _notificationRecipientService;
    private readonly IFixedAssetMaintenanceScheduleRepository _scheduleRepository;
    private readonly IFixedAssetMaintenanceVendorService _vendorService;
    private readonly IFixedAssetMaintenanceVendorInvoiceService _vendorInvoiceService;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public FixedAssetMaintenanceController(
        IFixedAssetMaintenanceService maintenanceService,
        IFixedAssetMaintenanceNotificationSettingsService notificationSettingsService,
        IFixedAssetMaintenanceNotificationRecipientService notificationRecipientService,
        IFixedAssetMaintenanceScheduleRepository scheduleRepository,
        IFixedAssetMaintenanceVendorService vendorService,
        IFixedAssetMaintenanceVendorInvoiceService vendorInvoiceService,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _maintenanceService = maintenanceService;
        _notificationSettingsService = notificationSettingsService;
        _notificationRecipientService = notificationRecipientService;
        _scheduleRepository = scheduleRepository;
        _vendorService = vendorService;
        _vendorInvoiceService = vendorInvoiceService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    private bool TryGetContext(
        out Guid tenantId,
        out Guid companyId,
        out Guid userId)
    {
        tenantId = Guid.Empty;
        companyId = Guid.Empty;
        userId = Guid.Empty;

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return false;

        tenantId = _tenantContext.TenantId!.Value;
        companyId = _companyContext.CompanyId!.Value;

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        return Guid.TryParse(userIdClaim, out userId);
    }

    // Maintenance schedules

    [HttpPost("schedules")]
    public async Task<IActionResult> CreateSchedule(
        [FromBody] CreateMaintenanceScheduleRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return BadRequest("A tenant and company must be selected, and a valid user must be authenticated.");

        var result = await _maintenanceService.CreateScheduleAsync(
            tenantId, companyId, userId, request, cancellationToken);

        return CreatedAtAction(
            nameof(GetSchedulesByAsset),
            new
            {
                accountingBookId = request.AccountingBookId,
                fixedAssetId = request.FixedAssetId
            },
            result);
    }

    [HttpPut("schedules/{scheduleId:guid}")]
    public async Task<IActionResult> UpdateSchedule(
        Guid scheduleId,
        [FromBody] UpdateMaintenanceScheduleRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        var result = await _maintenanceService.UpdateScheduleAsync(
            tenantId, companyId, scheduleId, request, cancellationToken);

        return Ok(result);
    }

    [HttpPost("schedules/{scheduleId:guid}/deactivate")]
    public async Task<IActionResult> DeactivateSchedule(
        Guid scheduleId,
        [FromQuery] Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        await _maintenanceService.DeactivateScheduleAsync(
            tenantId, companyId, scheduleId, accountingBookId, cancellationToken);

        return NoContent();
    }


    [HttpPost("schedules/{scheduleId:guid}/activate")]
    public async Task<IActionResult> ActivateSchedule(
        Guid scheduleId,
        [FromQuery] Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        await _maintenanceService.ActivateScheduleAsync(
            tenantId, companyId, scheduleId, accountingBookId, cancellationToken);

        return NoContent();
    }


    [HttpGet("schedules/by-asset/{fixedAssetId:guid}")]
    public async Task<IActionResult> GetSchedulesByAsset(
        Guid fixedAssetId,
        [FromQuery] Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        var result = await _maintenanceService.GetSchedulesByAssetAsync(
            tenantId, companyId, accountingBookId, fixedAssetId, cancellationToken);

        return Ok(result);
    }

    [HttpGet("schedules/due")]
    public async Task<IActionResult> GetDueSchedules(
        [FromQuery] Guid accountingBookId,
        [FromQuery] DateOnly? asOfDate,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        var result = await _maintenanceService.GetDueSchedulesAsync(
            tenantId,
            companyId,
            accountingBookId,
            asOfDate ?? DateOnly.FromDateTime(DateTime.UtcNow),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("schedules")]
    public async Task<IActionResult> GetAllSchedules(
        [FromQuery] Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        var result = await _maintenanceService.GetAllSchedulesAsync(
            tenantId,
            companyId,
            accountingBookId,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("schedules/date-range")]
    public async Task<IActionResult> GetSchedulesByDateRange(
    [FromQuery] Guid accountingBookId,
    [FromQuery] DateOnly fromDate,
    [FromQuery] DateOnly toDate,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        if (fromDate > toDate)
            return BadRequest("From date cannot be after to date.");

        var schedules = await _maintenanceService.GetSchedulesByDateRangeAsync(
            tenantId,
            companyId,
            accountingBookId,
            fromDate,
            toDate,
            cancellationToken);

        return Ok(schedules);
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard(
    [FromQuery] Guid accountingBookId,
    [FromQuery] DateOnly? asOfDate,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        var result = await _maintenanceService.GetDashboardAsync(
            tenantId,
            companyId,
            accountingBookId,
            asOfDate ?? DateOnly.FromDateTime(DateTime.UtcNow),
            cancellationToken);

        return Ok(result);
    }

    // Maintenance work orders

    [HttpPost("work-orders")]
    public async Task<IActionResult> CreateWorkOrder(
        [FromBody] CreateMaintenanceWorkOrderRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return BadRequest("A tenant and company must be selected, and a valid user must be authenticated.");

        var result = await _maintenanceService.CreateWorkOrderAsync(
            tenantId, companyId, userId, request, cancellationToken);

        return CreatedAtAction(
            nameof(GetWorkOrder),
            new
            {
                workOrderId = result.Id,
                accountingBookId = request.AccountingBookId
            },
            result);
    }

    [HttpGet("work-orders/{workOrderId:guid}")]
    public async Task<IActionResult> GetWorkOrder(
        Guid workOrderId,
        [FromQuery] Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        var result = await _maintenanceService.GetWorkOrderAsync(
            tenantId, companyId, accountingBookId, workOrderId, cancellationToken);

        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet("work-orders/by-asset/{fixedAssetId:guid}")]
    public async Task<IActionResult> GetWorkOrdersByAsset(
        Guid fixedAssetId,
        [FromQuery] Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        var result = await _maintenanceService.GetWorkOrdersByAssetAsync(
            tenantId, companyId, accountingBookId, fixedAssetId, cancellationToken);

        return Ok(result);
    }

    [HttpGet("work-orders/by-status/{status}")]
    public async Task<IActionResult> GetWorkOrdersByStatus(
        MaintenanceStatus status,
        [FromQuery] Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        if (!Enum.IsDefined(status))
            return BadRequest("Invalid maintenance status.");

        var result = await _maintenanceService.GetWorkOrdersByStatusAsync(
            tenantId, companyId, accountingBookId, status, cancellationToken);

        return Ok(result);
    }


    [HttpGet("work-orders/date-range")]
    public async Task<IActionResult> GetWorkOrdersByDateRange(
        [FromQuery] Guid accountingBookId,
        [FromQuery] DateOnly fromDate,
        [FromQuery] DateOnly toDate,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        if (fromDate > toDate)
            return BadRequest("From date cannot be later than to date.");

        var result = await _maintenanceService.GetWorkOrdersByDateRangeAsync(
            tenantId,
            companyId,
            accountingBookId,
            fromDate,
            toDate,
            cancellationToken);

        return Ok(result);
    }


    [HttpPut("work-orders/{workOrderId:guid}")]
    public async Task<IActionResult> UpdateWorkOrder(
        Guid workOrderId,
        [FromBody] UpdateMaintenanceWorkOrderRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        await _maintenanceService.UpdateWorkOrderAsync(
            tenantId, companyId, workOrderId, request, cancellationToken);

        return NoContent();
    }

    [HttpPost("work-orders/{workOrderId:guid}/start")]
    public async Task<IActionResult> StartWorkOrder(
        Guid workOrderId,
        [FromBody] StartMaintenanceWorkOrderRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        await _maintenanceService.StartWorkOrderAsync(
            tenantId, companyId, workOrderId, request, cancellationToken);

        return NoContent();
    }

    [HttpPost("work-orders/{workOrderId:guid}/complete")]
    public async Task<IActionResult> CompleteWorkOrder(
        Guid workOrderId,
        [FromBody] CompleteMaintenanceWorkOrderRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return BadRequest("A tenant and company must be selected, and a valid user must be authenticated.");

        await _maintenanceService.CompleteWorkOrderAsync(
            tenantId, companyId, workOrderId, userId, request, cancellationToken);

        return NoContent();
    }

    [HttpPost("work-orders/{workOrderId:guid}/cancel")]
    public async Task<IActionResult> CancelWorkOrder(
        Guid workOrderId,
        [FromQuery] Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        await _maintenanceService.CancelWorkOrderAsync(
            tenantId, companyId, workOrderId, accountingBookId, cancellationToken);

        return NoContent();
    }


    [HttpGet("notification-settings")]
    public async Task<IActionResult> GetNotificationSettings(
    [FromQuery] Guid accountingBookId,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        var settings = await _notificationSettingsService.GetAsync(
            tenantId,
            companyId,
            accountingBookId,
            cancellationToken);

        return Ok(settings);
    }

    [HttpPut("notification-settings")]
    public async Task<IActionResult> UpdateNotificationSettings(
        UpdateMaintenanceNotificationSettingsRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        var settings = await _notificationSettingsService.UpdateAsync(
            tenantId,
            companyId,
            request,
            cancellationToken);

        return Ok(settings);
    }

    [HttpGet("notification-recipients")]
    public async Task<IActionResult> GetNotificationRecipients(
    [FromQuery] Guid accountingBookId,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        var recipients = await _notificationRecipientService.GetAllAsync(
            tenantId,
            companyId,
            accountingBookId,
            cancellationToken);

        return Ok(recipients);
    }

    [HttpPost("notification-recipients")]
    public async Task<IActionResult> AddNotificationRecipient(
        AddMaintenanceNotificationRecipientRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        var recipient = await _notificationRecipientService.AddAsync(
            tenantId,
            companyId,
            request,
            cancellationToken);

        return Ok(recipient);
    }

    [HttpPut("notification-recipients/{recipientId:guid}")]
    public async Task<IActionResult> UpdateNotificationRecipient(
        Guid recipientId,
        UpdateMaintenanceNotificationRecipientRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        await _notificationRecipientService.UpdateAsync(
            tenantId,
            companyId,
            recipientId,
            request,
            cancellationToken);

        return NoContent();
    }

    [HttpGet("reports/maintenance-costs")]
    public async Task<IActionResult> GetMaintenanceCostReport(
    [FromQuery] Guid accountingBookId,
    [FromQuery] DateOnly fromDate,
    [FromQuery] DateOnly toDate,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        if (fromDate > toDate)
            return BadRequest("From date cannot be after to date.");

        var report = await _maintenanceService.GetMaintenanceCostReportAsync(
            tenantId,
            companyId,
            accountingBookId,
            fromDate,
            toDate,
            cancellationToken);

        return Ok(report);
    }

    [HttpPost("vendors")]
    public async Task<IActionResult> CreateVendor(
    [FromBody] CreateMaintenanceVendorRequest request,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        var result = await _vendorService.CreateAsync(
            tenantId, companyId, request, cancellationToken);

        return CreatedAtAction(
            nameof(GetVendor),
            new { vendorId = result.Id },
            result);
    }

    [HttpGet("vendors/{vendorId:guid}")]
    public async Task<IActionResult> GetVendor(
        Guid vendorId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        var result = await _vendorService.GetByIdAsync(
            tenantId, companyId, vendorId, cancellationToken);

        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet("vendors")]
    public async Task<IActionResult> GetVendors(
        [FromQuery] bool includeInactive = false,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        var result = await _vendorService.GetAllAsync(
            tenantId, companyId, includeInactive, cancellationToken);

        return Ok(result);
    }

    [HttpPut("vendors/{vendorId:guid}")]
    public async Task<IActionResult> UpdateVendor(
        Guid vendorId,
        [FromBody] UpdateMaintenanceVendorRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        var result = await _vendorService.UpdateAsync(
            tenantId, companyId, vendorId, request, cancellationToken);

        return Ok(result);
    }

    [HttpPost("vendors/{vendorId:guid}/deactivate")]
    public async Task<IActionResult> DeactivateVendor(
        Guid vendorId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        await _vendorService.DeactivateAsync(
            tenantId, companyId, vendorId, cancellationToken);

        return NoContent();
    }

    [HttpPost("vendors/{vendorId:guid}/activate")]
    public async Task<IActionResult> ActivateVendor(
        Guid vendorId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        await _vendorService.ActivateAsync(
            tenantId, companyId, vendorId, cancellationToken);

        return NoContent();
    }

    [HttpGet("reports/vendor-performance")]
    public async Task<IActionResult> GetVendorPerformanceReport(
    [FromQuery] Guid accountingBookId,
    [FromQuery] DateOnly fromDate,
    [FromQuery] DateOnly toDate,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        var result = await _maintenanceService.GetVendorPerformanceReportAsync(
            tenantId,
            companyId,
            accountingBookId,
            fromDate,
            toDate,
            cancellationToken);

        return Ok(result);
    }

    [HttpPost("invoices")]
    public async Task<IActionResult> CreateVendorInvoice(
    [FromBody] CreateMaintenanceVendorInvoiceRequest request,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return BadRequest("A tenant and company must be selected.");

        var result = await _vendorInvoiceService.CreateAsync(
            tenantId, companyId, userId, request, cancellationToken);

        return CreatedAtAction(
            nameof(GetVendorInvoice),
            new
            {
                accountingBookId = request.AccountingBookId,
                invoiceId = result.Id
            },
            result);
    }

    [HttpGet("invoices/{invoiceId:guid}")]
    public async Task<IActionResult> GetVendorInvoice(
        Guid invoiceId,
        [FromQuery] Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        var result = await _vendorInvoiceService.GetByIdAsync(
            tenantId, companyId, accountingBookId, invoiceId, cancellationToken);

        return Ok(result);
    }

    [HttpGet("vendors/{vendorId:guid}/invoices")]
    public async Task<IActionResult> GetVendorInvoices(
        Guid vendorId,
        [FromQuery] Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        var result = await _vendorInvoiceService.GetByVendorAsync(
            tenantId, companyId, accountingBookId, vendorId, cancellationToken);

        return Ok(result);
    }

    [HttpGet("work-orders/{workOrderId:guid}/invoices")]
    public async Task<IActionResult> GetWorkOrderInvoices(
        Guid workOrderId,
        [FromQuery] Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        var result = await _vendorInvoiceService.GetByWorkOrderAsync(
            tenantId, companyId, accountingBookId, workOrderId, cancellationToken);

        return Ok(result);
    }

    [HttpPut("invoices/{invoiceId:guid}")]
    public async Task<IActionResult> UpdateVendorInvoice(
        Guid invoiceId,
        [FromBody] UpdateMaintenanceVendorInvoiceRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        var result = await _vendorInvoiceService.UpdateAsync(
            tenantId, companyId, invoiceId, request, cancellationToken);

        return Ok(result);
    }

    [HttpPost("invoices/{invoiceId:guid}/payments")]
    public async Task<IActionResult> RecordVendorInvoicePayment(
        Guid invoiceId,
        [FromBody] RecordMaintenanceVendorInvoicePaymentRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return BadRequest("A tenant and company must be selected.");

        var result = await _vendorInvoiceService.RecordPaymentAsync(
            tenantId,
            companyId,
            invoiceId,
            userId,
            request,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("invoices/{invoiceId:guid}/payments")]
    public async Task<IActionResult> GetVendorInvoicePaymentHistory(
    Guid invoiceId,
    [FromQuery] Guid accountingBookId,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return BadRequest("A tenant and company must be selected.");

        var result = await _vendorInvoiceService.GetPaymentHistoryAsync(
            tenantId,
            companyId,
            accountingBookId,
            invoiceId,
            cancellationToken);

        return Ok(result);
    }

    [HttpPost("invoices/{invoiceId:guid}/submit")]
    public async Task<IActionResult> SubmitVendorInvoice(
    Guid invoiceId,
    [FromBody] SubmitMaintenanceVendorInvoiceRequest request,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return BadRequest("A tenant and company must be selected.");

        var result = await _vendorInvoiceService.SubmitAsync(
            tenantId, companyId, invoiceId, userId, request, cancellationToken);

        return Ok(result);
    }

    [HttpPost("invoices/{invoiceId:guid}/approve")]
    public async Task<IActionResult> ApproveVendorInvoice(
        Guid invoiceId,
        [FromQuery] Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return BadRequest("A tenant and company must be selected.");

        var result = await _vendorInvoiceService.ApproveAsync(
            tenantId, companyId, accountingBookId, invoiceId, userId, cancellationToken);

        return Ok(result);
    }

    [HttpPost("invoices/{invoiceId:guid}/reject")]
    public async Task<IActionResult> RejectVendorInvoice(
        Guid invoiceId,
        [FromBody] RejectMaintenanceVendorInvoiceRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return BadRequest("A tenant and company must be selected.");

        var result = await _vendorInvoiceService.RejectAsync(
            tenantId, companyId, invoiceId, userId, request, cancellationToken);

        return Ok(result);
    }

    [HttpGet("invoices/{invoiceId:guid}/approval-history")]
    public async Task<IActionResult> GetVendorInvoiceApprovalHistory(
        Guid invoiceId,
        [FromQuery] Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        var result = await _vendorInvoiceService.GetApprovalHistoryAsync(
            tenantId, companyId, accountingBookId, invoiceId, cancellationToken);

        return Ok(result);
    }

    [HttpGet("invoices")]
    public async Task<IActionResult> GetFilteredVendorInvoices(
    [FromQuery] MaintenanceVendorInvoiceFilterRequest request,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        var result = await _vendorInvoiceService.GetFilteredAsync(
            tenantId,
            companyId,
            request,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("reports/vendor-invoice-aging")]
    public async Task<IActionResult> GetVendorInvoiceAgingReport(
    [FromQuery] Guid accountingBookId,
    [FromQuery] DateOnly? asOfDate,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        var result = await _vendorInvoiceService.GetAgingReportAsync(
            tenantId,
            companyId,
            accountingBookId,
            asOfDate ?? DateOnly.FromDateTime(DateTime.UtcNow),
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("reports/vendor-payments")]
    public async Task<IActionResult> GetVendorPaymentReport(
    [FromQuery] Guid accountingBookId,
    [FromQuery] DateOnly fromDate,
    [FromQuery] DateOnly toDate,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        if (fromDate > toDate)
            return BadRequest("FromDate cannot be later than ToDate.");

        var result = await _vendorInvoiceService.GetPaymentReportAsync(
            tenantId,
            companyId,
            accountingBookId,
            fromDate,
            toDate,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("invoices/export/excel")]
    public async Task<IActionResult> ExportVendorInvoicesToExcel(
    [FromQuery] ExportMaintenanceVendorInvoicesRequest request,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        if (request.FromDate.HasValue &&
            request.ToDate.HasValue &&
            request.FromDate.Value > request.ToDate.Value)
        {
            return BadRequest("FromDate cannot be later than ToDate.");
        }

        var file = await _vendorInvoiceService.ExportInvoicesToExcelAsync(
            tenantId,
            companyId,
            request,
            cancellationToken);

        return File(
            file,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"maintenance-vendor-invoices-{DateTime.UtcNow:yyyyMMddHHmmss}.xlsx");
    }

    [HttpGet("invoices/{invoiceId:guid}/export/pdf")]
    public async Task<IActionResult> ExportVendorInvoiceToPdf(
    Guid invoiceId,
    [FromQuery] Guid accountingBookId,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        var invoice = await _vendorInvoiceService.GetByIdAsync(
            tenantId,
            companyId,
            accountingBookId,
            invoiceId,
            cancellationToken);

        if (invoice is null)
            return NotFound();

        var generator = new MaintenanceVendorInvoicePdfGenerator();
        var pdf = generator.Generate(invoice);

        return File(
            pdf,
            "application/pdf",
            $"maintenance-invoice-{invoice.InvoiceNumber}.pdf");
    }

    [HttpPost("invoices/{invoiceId:guid}/email")]
    public async Task<IActionResult> EmailVendorInvoice(
    Guid invoiceId,
    [FromBody] EmailMaintenanceVendorInvoiceRequest request,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return BadRequest("A tenant and company must be selected.");

        await _vendorInvoiceService.EmailInvoiceAsync(
            tenantId,
            companyId,
            invoiceId,
            userId,
            request,
            cancellationToken);

        return Ok(new { message = "Vendor invoice email sent successfully." });
    }

    [HttpGet("invoices/{invoiceId:guid}/email-history")]
    public async Task<IActionResult> GetVendorInvoiceEmailHistory(
    Guid invoiceId,
    [FromQuery] Guid accountingBookId,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        var history = await _vendorInvoiceService.GetEmailHistoryAsync(
            tenantId,
            companyId,
            accountingBookId,
            invoiceId,
            cancellationToken);

        return Ok(history);
    }
}
