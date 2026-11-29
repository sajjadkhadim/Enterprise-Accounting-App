
using System.Security.Claims;
using Accounting.AccountsReceivable.Application.Invoices.DTOs;
using Accounting.AccountsReceivable.Application.Invoices.Services;
using Accounting.AccountsReceivable.Domain.Invoices.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.AccountsReceivable;

[ApiController]
[Authorize]
[Route("api/accounts-receivable/invoices")]
public sealed class CustomerInvoicesController : ControllerBase
{
    private readonly CreateCustomerInvoiceService _createService;
    private readonly CustomerInvoiceInquiryService _inquiryService;
    private readonly SubmitCustomerInvoiceForApprovalService _submitService;
    private readonly ApproveCustomerInvoiceService _approveService;
    private readonly RejectCustomerInvoiceService _rejectService;
    private readonly VoidCustomerInvoiceService _voidService;
    private readonly PostCustomerInvoiceService _postService;

    public CustomerInvoicesController(
        CreateCustomerInvoiceService createService,
        CustomerInvoiceInquiryService inquiryService,
        SubmitCustomerInvoiceForApprovalService submitService,
        ApproveCustomerInvoiceService approveService,
        RejectCustomerInvoiceService rejectService,
        VoidCustomerInvoiceService voidService,
        PostCustomerInvoiceService postService)
    {
        _createService = createService;
        _inquiryService = inquiryService;
        _submitService = submitService;
        _approveService = approveService;
        _rejectService = rejectService;
        _voidService = voidService;
        _postService = postService;
    }

    [HttpPost]
    public async Task<ActionResult<CustomerInvoiceResponse>> Create(
        [FromBody] CreateCustomerInvoiceRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _createService.ExecuteAsync(
            request,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { invoiceId = result.Id },
            result);
    }

    [HttpGet("{invoiceId:guid}")]
    public async Task<ActionResult<CustomerInvoiceResponse>> GetById(
        Guid invoiceId,
        CancellationToken cancellationToken)
    {
        var result = await _inquiryService.GetByIdAsync(
            invoiceId,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] Guid? customerId,
        [FromQuery] CustomerInvoiceStatus? status,
        [FromQuery] DateOnly? fromDate,
        [FromQuery] DateOnly? toDate,
        [FromQuery] string? searchTerm,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        var result = await _inquiryService.SearchAsync(
            customerId,
            status,
            fromDate,
            toDate,
            searchTerm,
            pageNumber,
            pageSize,
            cancellationToken);

        return Ok(new
        {
            result.TotalCount,
            result.Items
        });
    }

    [HttpPost("{invoiceId:guid}/submit")]
    public async Task<IActionResult> Submit(
        Guid invoiceId,
        CancellationToken cancellationToken)
    {
        await _submitService.ExecuteAsync(invoiceId, cancellationToken);

        return Ok(new
        {
            message = "Customer invoice submitted for approval."
        });
    }

    [HttpPost("{invoiceId:guid}/approve")]
    public async Task<IActionResult> Approve(
        Guid invoiceId,
        CancellationToken cancellationToken)
    {
        await _approveService.ExecuteAsync(invoiceId, cancellationToken);

        return Ok(new
        {
            message = "Customer invoice approved successfully."
        });
    }

    [HttpPost("{invoiceId:guid}/reject")]
    public async Task<IActionResult> Reject(
        Guid invoiceId,
        [FromBody] RejectCustomerInvoiceRequest request,
        CancellationToken cancellationToken)
    {
        await _rejectService.ExecuteAsync(
            invoiceId,
            request.Reason,
            cancellationToken);

        return Ok(new
        {
            message = "Customer invoice rejected successfully."
        });
    }

    [HttpPost("{invoiceId:guid}/void")]
    public async Task<IActionResult> Void(
        Guid invoiceId,
        CancellationToken cancellationToken)
    {
        await _voidService.ExecuteAsync(invoiceId, cancellationToken);

        return Ok(new
        {
            message = "Draft customer invoice voided successfully."
        });
    }

    [HttpPost("{invoiceId:guid}/post")]
    public async Task<IActionResult> Post(
        Guid invoiceId,
        CancellationToken cancellationToken)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var journalEntryId = await _postService.ExecuteAsync(
            invoiceId,
            Guid.Parse(User.FindFirstValue("tenant_id")
                ?? throw new UnauthorizedAccessException("Tenant claim is missing.")),
            Guid.Parse(Request.Headers["X-Company-Id"].FirstOrDefault()
                ?? throw new InvalidOperationException("Company header is required.")),
            userId,
            cancellationToken);

        return Ok(new
        {
            message = "Customer invoice posted successfully.",
            journalEntryId
        });
    }
}
