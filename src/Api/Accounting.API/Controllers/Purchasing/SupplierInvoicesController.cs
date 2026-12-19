
using System.Security.Claims;
using Accounting.Domain.Common.Interfaces;
using Accounting.Purchasing.Application.Invoices.DTOs;
using Accounting.Purchasing.Application.Invoices.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.Purchasing;

[ApiController]
[Route("api/purchasing/supplier-invoices")]
[Authorize]
public sealed class SupplierInvoicesController : ControllerBase
{
    private readonly ISupplierInvoiceService _service;
    private readonly ISupplierInvoiceMatchingService _matchingService;
    private readonly IPostSupplierInvoiceService _postingService;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public SupplierInvoicesController(
        ISupplierInvoiceService service,
        ISupplierInvoiceMatchingService matchingService,
        IPostSupplierInvoiceService postingService,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _service = service;
        _matchingService = matchingService;
        _postingService = postingService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateSupplierInvoiceRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        if (!TryGetUser(out var userId))
            return Unauthorized("User identity is missing.");

        var result = await _service.CreateAsync(
            tenantId,
            companyId,
            request with { CreatedByUserId = userId },
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { invoiceId = result.Id },
            result);
    }

    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] Guid? supplierId,
        [FromQuery] string? invoiceNumber,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        var result = await _service.SearchAsync(
            tenantId, companyId, supplierId, invoiceNumber, cancellationToken);

        return Ok(result);
    }

    [HttpGet("{invoiceId:guid}")]
    public async Task<IActionResult> GetById(
        Guid invoiceId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        var result = await _service.GetByIdAsync(
            tenantId, companyId, invoiceId, cancellationToken);

        return result is null ? NotFound() : Ok(result);
    }

    [HttpPatch("{invoiceId:guid}/submit")]
    public async Task<IActionResult> Submit(
         Guid invoiceId,
         CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        try
        {
            await _service.SubmitAsync(
                tenantId, companyId, invoiceId, cancellationToken);

            return NoContent();
        }
        catch (InvalidOperationException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
    }

    [HttpPost("{invoiceId:guid}/match")]
    public async Task<IActionResult> Match(
        Guid invoiceId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        if (!TryGetUser(out var userId))
            return Unauthorized("User identity is missing.");

        try
        {
            var result = await _matchingService.MatchAsync(
                tenantId,
                companyId,
                invoiceId,
                userId,
                cancellationToken);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{invoiceId:guid}/matching-history")]
    public async Task<IActionResult> GetMatchingHistory(
        Guid invoiceId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        try
        {
            var history = await _matchingService.GetMatchingHistoryAsync(
                tenantId,
                companyId,
                invoiceId,
                cancellationToken);

            return Ok(history);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPost("{invoiceId:guid}/post")]
    public async Task<IActionResult> Post(
        Guid invoiceId,
        [FromQuery] Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        if (!TryGetUser(out var userId))
            return Unauthorized("User identity is missing.");

        try
        {
            var journalEntryId = await _postingService.ExecuteAsync(
                tenantId,
                companyId,
                invoiceId,
                accountingBookId,
                userId,
                cancellationToken);

            var invoice = await _service.GetByIdAsync(
                tenantId,
                companyId,
                invoiceId,
                cancellationToken);

            return Ok(new
            {
                Invoice = invoice,
                JournalEntryId = journalEntryId
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    private async Task<IActionResult> UpdateAsync(
        Func<Guid, Guid, Task<SupplierInvoiceResponse>> action)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        try
        {
            var result = await action(tenantId, companyId);
            return Ok(result);
        }
        catch (InvalidOperationException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized();
        }
    }

    private bool TryGetContext(out Guid tenantId, out Guid companyId)
    {
        tenantId = Guid.Empty;
        companyId = Guid.Empty;

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return false;

        tenantId = _tenantContext.TenantId!.Value;
        companyId = _companyContext.CompanyId!.Value;
        return true;
    }

    private bool TryGetUser(out Guid userId)
    {
        userId = Guid.Empty;

        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        return Guid.TryParse(userIdValue, out userId)
               && userId != Guid.Empty;
    }
}
