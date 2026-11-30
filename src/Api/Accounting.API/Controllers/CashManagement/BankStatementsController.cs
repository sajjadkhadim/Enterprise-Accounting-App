
using Accounting.CashManagement.Application.Statements.DTOs;
using Accounting.CashManagement.Application.Statements.Services;
using Accounting.Domain.Common.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.CashManagement;

[ApiController]
[Authorize]
[Route("api/cash-management/statements")]
public sealed class BankStatementsController : ControllerBase
{
    private readonly CreateBankStatementService _createService;
    private readonly BankStatementInquiryService _inquiryService;
    private readonly BankStatementListService _listService;
    private readonly AddBankStatementLineService _addLineService;
    private readonly MatchBankStatementLineService _matchBankStatementLineService;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public BankStatementsController(
        CreateBankStatementService createService,
        BankStatementInquiryService inquiryService,
        BankStatementListService listService,
        AddBankStatementLineService addLineService,
        MatchBankStatementLineService matchBankStatementLineService,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _createService = createService;
        _inquiryService = inquiryService;
        _listService = listService;
        _addLineService = addLineService;
        _matchBankStatementLineService = matchBankStatementLineService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromQuery] Guid accountingBookId,
        [FromBody] CreateBankStatementRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _createService.ExecuteAsync(
            accountingBookId,
            request,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { statementId = result.Id },
            result);
    }

    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] Guid accountingBookId,
        [FromQuery] Guid? bankAccountId,
        [FromQuery] DateOnly? periodStartDate,
        [FromQuery] DateOnly? periodEndDate,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return Forbid();

        var result = await _listService.ExecuteAsync(
            _tenantContext.TenantId!.Value,
            _companyContext.CompanyId!.Value,
            accountingBookId,
            bankAccountId,
            periodStartDate,
            periodEndDate,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{statementId:guid}")]
    public async Task<IActionResult> GetById(
        Guid statementId,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return Forbid();

        var result = await _inquiryService.ExecuteAsync(
            statementId,
            _tenantContext.TenantId!.Value,
            _companyContext.CompanyId!.Value,
            cancellationToken);

        return Ok(result);
    }

    [HttpPost("{statementId:guid}/lines")]
    public async Task<IActionResult> AddLine(
    Guid statementId,
    [FromBody] AddBankStatementLineRequest request,
    CancellationToken cancellationToken)
    {
        var result = await _addLineService.ExecuteAsync(
            statementId,
            request,
            cancellationToken);

        return Ok(result);
    }

    [HttpPost("{statementId:guid}/lines/{lineId:guid}/match")]
public async Task<IActionResult> MatchLine(
    Guid statementId,
    Guid lineId,
    [FromBody] MatchBankStatementLineRequest request,
    CancellationToken cancellationToken)
{
    if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
        return Forbid();

    var response = await _matchBankStatementLineService.ExecuteAsync(
        statementId,
        lineId,
        request,
        cancellationToken);

    return Ok(response);
}
}
