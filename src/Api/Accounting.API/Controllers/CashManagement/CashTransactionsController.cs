
using System.Security.Claims;
using Accounting.API.Services.CashManagement;
using Accounting.CashManagement.Application.Transactions.DTOs;
using Accounting.CashManagement.Application.Transactions.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.CashManagement;

[ApiController]
[Authorize]
[Route("api/cash-management/transactions")]
public sealed class CashTransactionsController : ControllerBase
{
    private readonly CreateCashTransactionService _createService;
    private readonly CashTransactionInquiryService _inquiryService;
    private readonly CashTransactionListService _listService;
    private readonly SubmitCashTransactionForApprovalService _submitService;
    private readonly ApproveCashTransactionService _approveService;
    private readonly PostCashTransactionService _postService;
    private readonly VoidCashTransactionService _voidService;
    private readonly PostMaintenanceVendorInvoiceCashTransactionService _maintenanceInvoicePostService;

    public CashTransactionsController(
        CreateCashTransactionService createService,
        CashTransactionInquiryService inquiryService,
        CashTransactionListService listService,
        SubmitCashTransactionForApprovalService submitService,
        ApproveCashTransactionService approveService,
        PostCashTransactionService postService,
        VoidCashTransactionService voidService,
        PostMaintenanceVendorInvoiceCashTransactionService maintenanceInvoicePostService)
    {
        _createService = createService;
        _inquiryService = inquiryService;
        _listService = listService;
        _submitService = submitService;
        _approveService = approveService;
        _postService = postService;
        _voidService = voidService;
        _maintenanceInvoicePostService = maintenanceInvoicePostService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromQuery] Guid accountingBookId,
        [FromBody] CreateCashTransactionRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _createService.ExecuteAsync(
            accountingBookId,
            request,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { transactionId = result.Id },
            result);
    }

    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] Guid accountingBookId,
        [FromQuery] Guid? bankAccountId,
        CancellationToken cancellationToken)
    {
        var result = await _listService.ExecuteAsync(
            accountingBookId,
            bankAccountId,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{transactionId:guid}")]
    public async Task<IActionResult> GetById(
        Guid transactionId,
        CancellationToken cancellationToken)
    {
        var result = await _inquiryService.ExecuteAsync(
            transactionId,
            cancellationToken);

        return Ok(result);
    }

    [HttpPost("{transactionId:guid}/submit")]
    public async Task<IActionResult> SubmitForApproval(
        Guid transactionId,
        CancellationToken cancellationToken)
    {
        var userClaim =
            User.FindFirstValue(ClaimTypes.NameIdentifier) ??
            User.FindFirstValue("sub");

        if (!Guid.TryParse(userClaim, out var userId) ||
            userId == Guid.Empty)
            return Forbid();

        var result = await _submitService.ExecuteAsync(
            transactionId,
            userId,
            cancellationToken);

        return Ok(result);
    }

    [HttpPost("{transactionId:guid}/approve")]
    public async Task<IActionResult> Approve(
        Guid transactionId,
        CancellationToken cancellationToken)
    {
        var userClaim =
            User.FindFirstValue(ClaimTypes.NameIdentifier) ??
            User.FindFirstValue("sub");

        if (!Guid.TryParse(userClaim, out var userId) ||
            userId == Guid.Empty)
            return Forbid();

        var result = await _approveService.ExecuteAsync(
            transactionId,
            userId,
            cancellationToken);

        return Ok(result);
    }

    [HttpPost("{transactionId:guid}/post")]
    public async Task<IActionResult> Post(
        Guid transactionId,
        CancellationToken cancellationToken)
    {
        var userClaim =
            User.FindFirstValue(ClaimTypes.NameIdentifier) ??
            User.FindFirstValue("sub");

        if (!Guid.TryParse(userClaim, out var userId) ||
            userId == Guid.Empty)
            return Forbid();

        var result = await _postService.ExecuteAsync(
            transactionId,
            userId,
            cancellationToken);

        return Ok(result);
    }

    [HttpPost("{transactionId:guid}/void")]
    public async Task<IActionResult> Void(
        Guid transactionId,
        CancellationToken cancellationToken)
    {
        var result = await _voidService.ExecuteAsync(
            transactionId,
            cancellationToken);

        return Ok(result);
    }

    [HttpPost("{transactionId:guid}/post-maintenance-invoice-payment")]
    public async Task<IActionResult> PostMaintenanceInvoicePayment(
    Guid transactionId,
    CancellationToken cancellationToken)
    {
        var userClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userClaim, out var userId) ||
            userId == Guid.Empty)
            return Forbid();

        var result = await _maintenanceInvoicePostService.ExecuteAsync(
            transactionId,
            userId,
            cancellationToken);

        return Ok(result);
    }
}
