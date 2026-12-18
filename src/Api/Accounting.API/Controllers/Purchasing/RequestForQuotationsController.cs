
using Accounting.Domain.Common.Interfaces;
using Accounting.Purchasing.Application.Rfqs.DTOs;
using Accounting.Purchasing.Application.Rfqs.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.Purchasing;

[ApiController]
[Route("api/purchasing/rfqs")]
public sealed class RequestForQuotationsController : ControllerBase
{
    private readonly IRequestForQuotationService _service;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public RequestForQuotationsController(
        IRequestForQuotationService service,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _service = service;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateRequestForQuotationRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        var result = await _service.CreateAsync(
            tenantId, companyId, request, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { rfqId = result.Id },
            result);
    }

    [HttpGet]
    public async Task<IActionResult> Search(CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        var result = await _service.SearchAsync(
            tenantId, companyId, cancellationToken);

        return Ok(result);
    }

    [HttpGet("{rfqId:guid}")]
    public async Task<IActionResult> GetById(
        Guid rfqId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        var result = await _service.GetByIdAsync(
            tenantId, companyId, rfqId, cancellationToken);

        return result is null ? NotFound() : Ok(result);
    }

    [HttpPatch("{rfqId:guid}/publish")]
    public async Task<IActionResult> Publish(
        Guid rfqId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        var result = await _service.PublishAsync(
            tenantId, companyId, rfqId, cancellationToken);

        return Ok(result);
    }

    [HttpPatch("{rfqId:guid}/close")]
    public async Task<IActionResult> Close(
        Guid rfqId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        var result = await _service.CloseAsync(
            tenantId, companyId, rfqId, cancellationToken);

        return Ok(result);
    }

    [HttpPatch("{rfqId:guid}/cancel")]
    public async Task<IActionResult> Cancel(
        Guid rfqId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        await _service.CancelAsync(
            tenantId, companyId, rfqId, cancellationToken);

        return NoContent();
    }

    private bool TryGetContext(
        out Guid tenantId,
        out Guid companyId)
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
