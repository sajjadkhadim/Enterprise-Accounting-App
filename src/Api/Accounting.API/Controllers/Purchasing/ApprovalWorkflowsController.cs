
using Accounting.Domain.Common.Interfaces;
using Accounting.Purchasing.Application.Approvals.DTOs;
using Accounting.Purchasing.Application.Approvals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.Purchasing;

[ApiController]
[Authorize]
[Route("api/purchasing/approval-workflows")]
public sealed class ApprovalWorkflowsController : ControllerBase
{
    private readonly IApprovalWorkflowService _service;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public ApprovalWorkflowsController(
        IApprovalWorkflowService service,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _service = service;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateApprovalWorkflowRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        var result = await _service.CreateAsync(
            tenantId, companyId, request, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { workflowId = result.Id },
            result);
    }

    [HttpGet("{workflowId:guid}")]
    public async Task<IActionResult> GetById(
        Guid workflowId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        var result = await _service.GetByIdAsync(
            tenantId, companyId, workflowId, cancellationToken);

        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet("document")]
    public async Task<IActionResult> GetByDocument(
        [FromQuery] string documentType,
        [FromQuery] Guid documentId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        var result = await _service.GetByDocumentAsync(
            tenantId, companyId, documentType, documentId, cancellationToken);

        return result is null ? NotFound() : Ok(result);
    }

    [HttpPatch("{workflowId:guid}/approve")]
    public async Task<IActionResult> ApproveStep(
        Guid workflowId,
        [FromBody] ApprovalActionRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        if (!TryGetUser(out var userId))
            return Unauthorized("User identity is missing.");

        var result = await _service.ApproveStepAsync(
            tenantId, companyId, workflowId, userId,
            request.Comments, cancellationToken);

        return Ok(result);
    }

    [HttpPatch("{workflowId:guid}/reject")]
    public async Task<IActionResult> RejectStep(
        Guid workflowId,
        [FromBody] ApprovalActionRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        if (!TryGetUser(out var userId))
            return Unauthorized("User identity is missing.");

        var result = await _service.RejectStepAsync(
            tenantId, companyId, workflowId, userId,
            request.Comments, cancellationToken);

        return Ok(result);
    }

    [HttpPatch("{workflowId:guid}/cancel")]
    public async Task<IActionResult> Cancel(
        Guid workflowId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        await _service.CancelAsync(
            tenantId, companyId, workflowId, cancellationToken);

        return NoContent();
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

        var userIdClaim = User.FindFirst(
            System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        return Guid.TryParse(userIdClaim, out userId);
    }
}

public sealed record ApprovalActionRequest(string? Comments);
