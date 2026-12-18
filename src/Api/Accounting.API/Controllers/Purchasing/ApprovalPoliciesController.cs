
using Accounting.Domain.Common.Interfaces;
using Accounting.Purchasing.Application.Approvals.DTOs;
using Accounting.Purchasing.Application.Approvals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.Purchasing;

[ApiController]
[Authorize]
[Route("api/purchasing/approval-policies")]
public sealed class ApprovalPoliciesController : ControllerBase
{
    private readonly IApprovalPolicyService _service;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public ApprovalPoliciesController(
        IApprovalPolicyService service,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _service = service;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] SaveApprovalPolicyRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        var result = await _service.CreateAsync(
            tenantId, companyId, request, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { policyId = result.Id },
            result);
    }

    [HttpGet("{policyId:guid}")]
    public async Task<IActionResult> GetById(
        Guid policyId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        var result = await _service.GetByIdAsync(
            tenantId, companyId, policyId, cancellationToken);

        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet("active")]
    public async Task<IActionResult> GetActive(
        [FromQuery] string documentType,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        var result = await _service.GetActiveByDocumentTypeAsync(
            tenantId, companyId, documentType, cancellationToken);

        return result is null ? NotFound() : Ok(result);
    }

    [HttpPut("{policyId:guid}")]
    public async Task<IActionResult> Update(
        Guid policyId,
        [FromBody] SaveApprovalPolicyRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        var result = await _service.UpdateAsync(
            tenantId, companyId, policyId, request, cancellationToken);

        return Ok(result);
    }

    [HttpPatch("{policyId:guid}/activate")]
    public async Task<IActionResult> Activate(
        Guid policyId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        var result = await _service.ActivateAsync(
            tenantId, companyId, policyId, cancellationToken);

        return Ok(result);
    }

    [HttpPatch("{policyId:guid}/deactivate")]
    public async Task<IActionResult> Deactivate(
        Guid policyId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        var result = await _service.DeactivateAsync(
            tenantId, companyId, policyId, cancellationToken);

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
