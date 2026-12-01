
using Accounting.CashManagement.Application.Transfers.DTOs;
using Accounting.CashManagement.Application.Transfers.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers;

[Route("api/cash-management/transfers")]
[ApiController]
[Authorize]
public sealed class BankTransfersController : ControllerBase
{
    private readonly CreateBankTransferService _createService;
    private readonly BankTransferInquiryService _inquiryService;
    private readonly BankTransferListService _listService;
    private readonly SubmitBankTransferForApprovalService _submitService;
    private readonly ApproveBankTransferService _approveService;
    private readonly PostBankTransferService _postService;
    private readonly VoidBankTransferService _voidService;

    public BankTransfersController(
        CreateBankTransferService createService,
        BankTransferInquiryService inquiryService,
        BankTransferListService listService,
        SubmitBankTransferForApprovalService submitService,
        ApproveBankTransferService approveService,
        PostBankTransferService postService,
        VoidBankTransferService voidService)
    {
        _createService = createService;
        _inquiryService = inquiryService;
        _listService = listService;
        _submitService = submitService;
        _approveService = approveService;
        _postService = postService;
        _voidService = voidService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromQuery] Guid accountingBookId,
        [FromBody] CreateBankTransferRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _createService.ExecuteAsync(
            accountingBookId,
            request,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { transferId = result.Id },
            result);
    }

    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] Guid accountingBookId,
        [FromQuery] Guid? sourceBankAccountId,
        [FromQuery] Guid? destinationBankAccountId,
        CancellationToken cancellationToken)
    {
        var result = await _listService.ExecuteAsync(
            accountingBookId,
            sourceBankAccountId,
            destinationBankAccountId,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{transferId:guid}")]
    public async Task<IActionResult> GetById(
        Guid transferId,
        CancellationToken cancellationToken)
    {
        var result = await _inquiryService.ExecuteAsync(
            transferId,
            cancellationToken);

        if (result is null)
            return NotFound();

        return Ok(result);
    }

    [HttpPost("{transferId:guid}/submit")]
    public async Task<IActionResult> SubmitForApproval(
        Guid transferId,
        CancellationToken cancellationToken)
    {
        var userIdValue =
            User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            ?? User.FindFirst("sub")?.Value;

        if (!Guid.TryParse(userIdValue, out var userId))
            return Forbid();

        var result = await _submitService.ExecuteAsync(
            transferId,
            userId,
            cancellationToken);

        return Ok(result);
    }

    [HttpPost("{transferId:guid}/approve")]
    public async Task<IActionResult> Approve(
        Guid transferId,
        CancellationToken cancellationToken)
    {
        var userIdValue =
            User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            ?? User.FindFirst("sub")?.Value;

        if (!Guid.TryParse(userIdValue, out var userId))
            return Forbid();

        var result = await _approveService.ExecuteAsync(
            transferId,
            userId,
            cancellationToken);

        return Ok(result);
    }

    [HttpPost("{transferId:guid}/post")]
    public async Task<IActionResult> Post(
        Guid transferId,
        CancellationToken cancellationToken)
    {
        var userIdValue =
            User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            ?? User.FindFirst("sub")?.Value;

        if (!Guid.TryParse(userIdValue, out var userId))
            return Forbid();

        var result = await _postService.ExecuteAsync(
            transferId,
            userId,
            cancellationToken);

        return Ok(result);
    }

    [HttpPost("{transferId:guid}/void")]
    public async Task<IActionResult> Void(
        Guid transferId,
        CancellationToken cancellationToken)
    {
        var result = await _voidService.ExecuteAsync(
            transferId,
            cancellationToken);

        return Ok(result);
    }
}
