
using Accounting.Domain.Common.Interfaces;
using Accounting.Purchasing.Application.Quotations.DTOs;
using Accounting.Purchasing.Application.Quotations.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.Purchasing;

[ApiController]
[Route("api/purchasing/quotation-comparisons")]
public sealed class SupplierQuotationComparisonsController : ControllerBase
{
    private readonly ISupplierQuotationComparisonService _service;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public SupplierQuotationComparisonsController(
        ISupplierQuotationComparisonService service,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _service = service;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateSupplierQuotationComparisonRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant and company context are required.");

        var userId = GetUserId();

        if (userId is null)
            return BadRequest("Authenticated user context is required.");

        var result = await _service.CreateAsync(
            tenantId, companyId, userId.Value, request, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { comparisonId = result.Id },
            result);
    }

    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] Guid? rfqId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant and company context are required.");

        var result = await _service.SearchAsync(
            tenantId, companyId, rfqId, page, pageSize, cancellationToken);

        return Ok(result);
    }

    [HttpGet("{comparisonId:guid}")]
    public async Task<IActionResult> GetById(
        Guid comparisonId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant and company context are required.");

        var result = await _service.GetByIdAsync(
            tenantId, companyId, comparisonId, cancellationToken);

        return result is null ? NotFound() : Ok(result);
    }

    [HttpPatch("{comparisonId:guid}/recommend/{quotationId:guid}")]
    public Task<IActionResult> Recommend(
        Guid comparisonId,
        Guid quotationId,
        CancellationToken cancellationToken) =>
        Update(
            comparisonId,
            (tenantId, companyId) => _service.RecommendQuotationAsync(
                tenantId, companyId, comparisonId, quotationId, cancellationToken));

    [HttpPatch("{comparisonId:guid}/complete")]
    public async Task<IActionResult> Complete(
        Guid comparisonId,
        [FromBody] CompleteQuotationComparisonRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant and company context are required.");

        var result = await _service.CompleteAsync(
            tenantId, companyId, comparisonId,
            request.SelectedQuotationId, cancellationToken);

        return Ok(result);
    }

    [HttpPatch("{comparisonId:guid}/cancel")]
    public Task<IActionResult> Cancel(
        Guid comparisonId,
        CancellationToken cancellationToken) =>
        Update(
            comparisonId,
            (tenantId, companyId) => _service.CancelAsync(
                tenantId, companyId, comparisonId, cancellationToken));

    private async Task<IActionResult> Update(
        Guid comparisonId,
        Func<Guid, Guid, Task<SupplierQuotationComparisonResponse>> action)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant and company context are required.");

        var result = await action(tenantId, companyId);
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

    private Guid? GetUserId()
    {
        if (!Guid.TryParse(
                User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value,
                out var userId))
            return null;

        return userId;
    }
}

public sealed record CompleteQuotationComparisonRequest(
    Guid SelectedQuotationId);
