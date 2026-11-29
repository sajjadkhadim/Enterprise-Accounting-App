
using System.Security.Claims;
using Accounting.AccountsReceivable.Application.Reports.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.AccountsReceivable;

[ApiController]
[Authorize]
[Route("api/accounts-receivable/reports")]
public sealed class AccountsReceivableReportsController : ControllerBase
{
    private readonly CustomerAgingReportService _agingService;
    private readonly CustomerStatementService _statementService;

    public AccountsReceivableReportsController(
        CustomerAgingReportService agingService,
        CustomerStatementService statementService)
    {
        _agingService = agingService;
        _statementService = statementService;
    }

    [HttpGet("aging")]
    public async Task<IActionResult> GetAging(
        [FromQuery] Guid accountingBookId,
        [FromQuery] DateOnly asOfDate,
        [FromQuery] Guid? customerId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return Unauthorized();

        var result = await _agingService.ExecuteAsync(
            tenantId,
            companyId,
            accountingBookId,
            asOfDate,
            customerId,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("customers/{customerId:guid}/statement")]
    public async Task<IActionResult> GetCustomerStatement(
        Guid customerId,
        [FromQuery] Guid accountingBookId,
        [FromQuery] DateOnly fromDate,
        [FromQuery] DateOnly toDate,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return Unauthorized();

        var result = await _statementService.ExecuteAsync(
            tenantId,
            companyId,
            accountingBookId,
            customerId,
            fromDate,
            toDate,
            cancellationToken);

        return Ok(result);
    }

    private bool TryGetContext(
        out Guid tenantId,
        out Guid companyId)
    {
        tenantId = Guid.Empty;
        companyId = Guid.Empty;

        var tenantClaim = User.FindFirst("tenant_id")?.Value;
        var companyHeader = Request.Headers["X-Company-Id"].FirstOrDefault();

        return Guid.TryParse(tenantClaim, out tenantId) &&
               Guid.TryParse(companyHeader, out companyId);
    }
}
