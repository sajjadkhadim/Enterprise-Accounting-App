
using System.Security.Claims;
using Accounting.CashManagement.Application.BankAccounts.DTOs;
using Accounting.CashManagement.Application.BankAccounts.Services;
using Accounting.CashManagement.Domain.BankAccounts.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.CashManagement;

[ApiController]
[Authorize]
[Route("api/cash-management/bank-accounts")]
public sealed class BankAccountsController : ControllerBase
{
    private readonly CreateBankAccountService _createService;
    private readonly BankAccountInquiryService _inquiryService;
    private readonly BankAccountBalanceInquiryService _balanceService;
    private readonly UpdateBankAccountService _updateService;
    private readonly ChangeBankAccountStatusService _statusService;
    private readonly BankAccountListService _listService;
    private readonly BankAccountStatusAuditHistoryService _historyService;
    private readonly BankAccountTransactionHistoryService _transactionHistoryService;
    private readonly BankAccountStatementSummaryService _statementSummaryService;
    private readonly BankAccountReconciliationOverviewService _reconciliationOverviewService;

    public BankAccountsController(
        CreateBankAccountService createService,
        BankAccountInquiryService inquiryService,
        BankAccountBalanceInquiryService balanceService,
        UpdateBankAccountService updateService,
        ChangeBankAccountStatusService statusService,
        BankAccountListService listService,
        BankAccountStatusAuditHistoryService historyService,
        BankAccountTransactionHistoryService transactionHistoryService,
        BankAccountStatementSummaryService statementSummaryService,
        BankAccountReconciliationOverviewService reconciliationOverviewService)
    {
        _createService = createService;
        _inquiryService = inquiryService;
        _balanceService = balanceService;
        _updateService = updateService;
        _statusService = statusService;
        _listService = listService;
        _historyService = historyService;
        _transactionHistoryService = transactionHistoryService;
        _statementSummaryService = statementSummaryService;
        _reconciliationOverviewService = reconciliationOverviewService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateBankAccountRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _createService.ExecuteAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { bankAccountId = result.Id }, result);
    }

    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] Guid accountingBookId,
        [FromQuery] string? searchTerm,
        [FromQuery] BankAccountStatus? status,
        [FromQuery] string? currencyCode,
        CancellationToken cancellationToken)
    {
        var result = await _listService.ExecuteAsync(
            accountingBookId,
            searchTerm,
            cancellationToken,
            status,
            currencyCode);

        return Ok(result);
    }

    [HttpGet("{bankAccountId:guid}")]
    public async Task<IActionResult> GetById(
        Guid bankAccountId,
        CancellationToken cancellationToken)
    {
        var result = await _inquiryService.ExecuteAsync(
            bankAccountId,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{bankAccountId:guid}/balance")]
    public async Task<IActionResult> GetBalance(
        Guid bankAccountId,
        [FromQuery] DateOnly? asOfDate,
        CancellationToken cancellationToken)
    {
        var result = await _balanceService.ExecuteAsync(
            bankAccountId,
            asOfDate,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{bankAccountId:guid}/transactions")]
    public async Task<IActionResult> GetTransactions(
        Guid bankAccountId,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] DateOnly? fromDate = null,
        [FromQuery] DateOnly? toDate = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _transactionHistoryService.ExecuteAsync(
            bankAccountId,
            pageNumber,
            pageSize,
            fromDate,
            toDate,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{bankAccountId:guid}/statement-summary")]
    public async Task<IActionResult> GetStatementSummary(
        Guid bankAccountId,
        [FromQuery] DateOnly fromDate,
        [FromQuery] DateOnly toDate,
        CancellationToken cancellationToken)
    {
        var result = await _statementSummaryService.ExecuteAsync(
            bankAccountId,
            fromDate,
            toDate,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{bankAccountId:guid}/status-history")]
    public async Task<IActionResult> GetStatusHistory(
        Guid bankAccountId,
        CancellationToken cancellationToken)
    {
        var result = await _historyService.ExecuteAsync(
            bankAccountId,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{bankAccountId:guid}/reconciliation-overview")]
    public async Task<IActionResult> GetReconciliationOverview(
    Guid bankAccountId,
    [FromQuery] DateOnly? fromDate,
    [FromQuery] DateOnly? toDate,
    CancellationToken cancellationToken)
    {
        var result = await _reconciliationOverviewService.ExecuteAsync(
            bankAccountId,
            fromDate,
            toDate,
            cancellationToken);

        return Ok(result);
    }

    [HttpPut("{bankAccountId:guid}")]
    public async Task<IActionResult> Update(
        Guid bankAccountId,
        [FromBody] UpdateBankAccountRequest request,
        CancellationToken cancellationToken)
    {
        await _updateService.ExecuteAsync(
            bankAccountId,
            request,
            cancellationToken);

        return NoContent();
    }

    [HttpPatch("{bankAccountId:guid}/status")]
    public async Task<IActionResult> ChangeStatus(
        Guid bankAccountId,
        [FromQuery] BankAccountStatus status,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        await _statusService.ExecuteAsync(
            bankAccountId,
            status,
            userId,
            cancellationToken);

        return NoContent();
    }

    private Guid GetCurrentUserId()
    {
        var userIdValue =
            User.FindFirstValue(ClaimTypes.NameIdentifier) ??
            User.FindFirstValue("sub");

        if (!Guid.TryParse(userIdValue, out var userId) ||
            userId == Guid.Empty)
        {
            throw new UnauthorizedAccessException(
                "Authenticated user ID is missing or invalid.");
        }

        return userId;
    }
}
