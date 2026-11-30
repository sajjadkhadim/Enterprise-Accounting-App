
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
    private readonly UpdateBankAccountService _updateService;
    private readonly ChangeBankAccountStatusService _statusService;
    private readonly BankAccountListService _listService;

    public BankAccountsController(
        CreateBankAccountService createService,
        BankAccountInquiryService inquiryService,
        UpdateBankAccountService updateService,
        ChangeBankAccountStatusService statusService,
        BankAccountListService listService)
    {
        _createService = createService;
        _inquiryService = inquiryService;
        _updateService = updateService;
        _statusService = statusService;
        _listService = listService;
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
        CancellationToken cancellationToken)
    {
        var result = await _listService.ExecuteAsync(
            accountingBookId,
            searchTerm,
            cancellationToken);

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
        await _statusService.ExecuteAsync(
            bankAccountId,
            status,
            cancellationToken);

        return NoContent();
    }
}
