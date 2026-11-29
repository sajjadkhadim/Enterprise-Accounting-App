
using System.Security.Claims;
using Accounting.AccountsReceivable.Application.Receipts.DTOs;
using Accounting.AccountsReceivable.Application.Receipts.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.AccountsReceivable;

[ApiController]
[Authorize]
[Route("api/accounts-receivable/receipts")]
public sealed class CustomerReceiptsController : ControllerBase
{
    private readonly CreateCustomerReceiptService _createService;
    private readonly CustomerReceiptInquiryService _inquiryService;
    private readonly PostCustomerReceiptService _postService;
    private readonly ReverseCustomerReceiptService _reverseService;
    private readonly VoidCustomerReceiptService _voidService;

    public CustomerReceiptsController(
        CreateCustomerReceiptService createService,
        CustomerReceiptInquiryService inquiryService,
        PostCustomerReceiptService postService,
        ReverseCustomerReceiptService reverseService,
        VoidCustomerReceiptService voidService)
    {
        _createService = createService;
        _inquiryService = inquiryService;
        _postService = postService;
        _reverseService = reverseService;
        _voidService = voidService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateCustomerReceiptRequest request,
        CancellationToken cancellationToken)
    {
        var response = await _createService.ExecuteAsync(
            request,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { receiptId = response.Id },
            response);
    }

    [HttpGet("{receiptId:guid}")]
    public async Task<IActionResult> GetById(
        Guid receiptId,
        CancellationToken cancellationToken)
    {
        var response = await _inquiryService.GetByIdAsync(
            receiptId,
            cancellationToken);

        return Ok(response);
    }

    [HttpPost("{receiptId:guid}/post")]
    public async Task<IActionResult> Post(
        Guid receiptId,
        CancellationToken cancellationToken)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var tenantIdValue = User.FindFirstValue("tenant_id");

        if (!Guid.TryParse(tenantIdValue, out var tenantId))
            return Unauthorized();

        var companyIdValue =
            Request.Headers["X-Company-Id"].FirstOrDefault();

        if (!Guid.TryParse(companyIdValue, out var companyId))
            return BadRequest(new
            {
                message = "A valid X-Company-Id header is required."
            });

        var journalEntryId = await _postService.ExecuteAsync(
            receiptId,
            tenantId,
            companyId,
            userId,
            cancellationToken);

        return Ok(new
        {
            message = "Customer receipt posted successfully.",
            journalEntryId
        });
    }

    [HttpPost("{receiptId:guid}/reverse")]
    public async Task<IActionResult> Reverse(
    Guid receiptId,
    [FromQuery] DateOnly reversalDate,
    CancellationToken cancellationToken)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var tenantIdValue = User.FindFirstValue("tenant_id");

        if (!Guid.TryParse(tenantIdValue, out var tenantId))
            return Unauthorized();

        var companyIdValue = Request.Headers["X-Company-Id"].FirstOrDefault();

        if (!Guid.TryParse(companyIdValue, out var companyId))
            return BadRequest("A valid X-Company-Id header is required.");

        var reversalJournalEntryId = await _reverseService.ExecuteAsync(
            receiptId,
            tenantId,
            companyId,
            userId,
            reversalDate,
            cancellationToken);

        return Ok(new
        {
            message = "Customer receipt reversed successfully.",
            reversalJournalEntryId
        });
    }

    [HttpPost("{receiptId:guid}/void")]
    public async Task<IActionResult> Void(
    Guid receiptId,
    CancellationToken cancellationToken)
    {
        var tenantIdValue = User.FindFirstValue("tenant_id");

        if (!Guid.TryParse(tenantIdValue, out var tenantId))
            return Unauthorized();

        var companyIdValue = Request.Headers["X-Company-Id"].FirstOrDefault();

        if (!Guid.TryParse(companyIdValue, out var companyId))
            return BadRequest("A valid X-Company-Id header is required.");

        await _voidService.ExecuteAsync(
            receiptId,
            tenantId,
            companyId,
            cancellationToken);

        return Ok(new
        {
            message = "Customer receipt voided successfully."
        });
    }
}
