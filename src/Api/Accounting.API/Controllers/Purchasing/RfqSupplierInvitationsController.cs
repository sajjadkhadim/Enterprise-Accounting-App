using Accounting.Domain.Common.Interfaces;
using Accounting.Purchasing.Application.Rfqs.DTOs;
using Accounting.Purchasing.Application.Rfqs.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.Purchasing;

[ApiController]
[Route("api/purchasing/rfqs/{rfqId:guid}/suppliers")]
public sealed class RfqSupplierInvitationsController : ControllerBase
{
    private readonly IRfqSupplierInvitationService _service;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public RfqSupplierInvitationsController(
        IRfqSupplierInvitationService service,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _service = service;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpPost]
    public async Task<IActionResult> Invite(
        Guid rfqId,
        [FromBody] InviteSupplierToRfqRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        var result = await _service.InviteAsync(
            tenantId, companyId, rfqId, request, cancellationToken);

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetByRfq(
        Guid rfqId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        var result = await _service.GetByRfqAsync(
            tenantId, companyId, rfqId, cancellationToken);

        return Ok(result);
    }

    [HttpPatch("~/api/purchasing/rfq-supplier-invitations/{invitationId:guid}/accept")]
    public async Task<IActionResult> Accept(
        Guid invitationId,
        [FromBody] string? notes,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        var result = await _service.AcceptAsync(
            tenantId, companyId, invitationId, notes, cancellationToken);

        return Ok(result);
    }

    [HttpPatch("~/api/purchasing/rfq-supplier-invitations/{invitationId:guid}/decline")]
    public async Task<IActionResult> Decline(
        Guid invitationId,
        [FromBody] string? notes,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        var result = await _service.DeclineAsync(
            tenantId, companyId, invitationId, notes, cancellationToken);

        return Ok(result);
    }

    [HttpPatch("~/api/purchasing/rfq-supplier-invitations/{invitationId:guid}/withdraw")]
    public async Task<IActionResult> Withdraw(
        Guid invitationId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        var result = await _service.WithdrawAsync(
            tenantId, companyId, invitationId, cancellationToken);

        return Ok(result);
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