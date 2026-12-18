
using Accounting.Domain.Common.Interfaces;
using Accounting.Purchasing.Application.Quotations.DTOs;
using Accounting.Purchasing.Application.Quotations.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.Purchasing;

[ApiController]
[Route("api/purchasing/supplier-quotations")]
public sealed class SupplierQuotationsController : ControllerBase
{
    private readonly ISupplierQuotationService _quotationService;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public SupplierQuotationsController(
        ISupplierQuotationService quotationService,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _quotationService = quotationService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateSupplierQuotationRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant and company context are required.");

        var result = await _quotationService.CreateAsync(
            tenantId, companyId, request, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { quotationId = result.Id },
            result);
    }

    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] Guid? rfqId,
        [FromQuery] Guid? supplierId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant and company context are required.");

        var result = await _quotationService.SearchAsync(
            tenantId, companyId, rfqId, supplierId,
            page, pageSize, cancellationToken);

        return Ok(result);
    }

    [HttpGet("{quotationId:guid}")]
    public async Task<IActionResult> GetById(
        Guid quotationId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant and company context are required.");

        var result = await _quotationService.GetByIdAsync(
            tenantId, companyId, quotationId, cancellationToken);

        return result is null ? NotFound() : Ok(result);
    }

    [HttpPatch("{quotationId:guid}/submit")]
    public Task<IActionResult> Submit(
        Guid quotationId,
        CancellationToken cancellationToken) =>
        UpdateStatus(
            quotationId,
            (tenantId, companyId) => _quotationService.SubmitAsync(
                tenantId, companyId, quotationId, cancellationToken));

    [HttpPatch("{quotationId:guid}/under-review")]
    public Task<IActionResult> MarkUnderReview(
        Guid quotationId,
        CancellationToken cancellationToken) =>
        UpdateStatus(
            quotationId,
            (tenantId, companyId) => _quotationService.MarkUnderReviewAsync(
                tenantId, companyId, quotationId, cancellationToken));

    [HttpPatch("{quotationId:guid}/accept")]
    public Task<IActionResult> Accept(
        Guid quotationId,
        CancellationToken cancellationToken) =>
        UpdateStatus(
            quotationId,
            (tenantId, companyId) => _quotationService.AcceptAsync(
                tenantId, companyId, quotationId, cancellationToken));

    [HttpPatch("{quotationId:guid}/reject")]
    public Task<IActionResult> Reject(
        Guid quotationId,
        CancellationToken cancellationToken) =>
        UpdateStatus(
            quotationId,
            (tenantId, companyId) => _quotationService.RejectAsync(
                tenantId, companyId, quotationId, cancellationToken));

    [HttpPatch("{quotationId:guid}/withdraw")]
    public Task<IActionResult> Withdraw(
        Guid quotationId,
        CancellationToken cancellationToken) =>
        UpdateStatus(
            quotationId,
            (tenantId, companyId) => _quotationService.WithdrawAsync(
                tenantId, companyId, quotationId, cancellationToken));

    private async Task<IActionResult> UpdateStatus(
        Guid quotationId,
        Func<Guid, Guid, Task<SupplierQuotationResponse>> update)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant and company context are required.");

        var result = await update(tenantId, companyId);
        return Ok(result);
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
}
