
using System.Security.Claims;
using Accounting.Domain.Common.Interfaces;
using Accounting.Inventory.Application.PurchaseReturns.DTOs;
using Accounting.Inventory.Application.PurchaseReturns.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.Inventory;

[ApiController]
[Authorize]
[Route("api/inventory/purchase-returns")]
public sealed class PurchaseReturnsController : ControllerBase
{
    private readonly IPurchaseReturnService _service;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public PurchaseReturnsController(
        IPurchaseReturnService service,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _service = service;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreatePurchaseReturnRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is unavailable.");

        var result = await _service.CreateAsync(
            tenantId, companyId, request, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { returnId = result.Id },
            result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is unavailable.");

        var result = await _service.GetAllAsync(
            tenantId, companyId, cancellationToken);

        return Ok(result);
    }

    [HttpGet("{returnId:guid}")]
    public async Task<IActionResult> GetById(
        Guid returnId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is unavailable.");

        var result = await _service.GetByIdAsync(
            tenantId, companyId, returnId, cancellationToken);

        return Ok(result);
    }

    [HttpPost("{returnId:guid}/post")]
    public async Task<IActionResult> Post(
        Guid returnId,
         [FromQuery] Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is unavailable.");

        if (accountingBookId == Guid.Empty)
            return BadRequest("Accounting book ID is required.");

        if (!TryGetUser(out var userId))
            return Unauthorized("A valid authenticated user ID is required.");

        await _service.PostAsync(
            tenantId,
            companyId,
            accountingBookId,
            returnId,
            userId,
            cancellationToken);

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

    private bool TryGetUser(out Guid userId)
    {
        userId = Guid.Empty;

        var userIdClaim = User.FindFirst(
            ClaimTypes.NameIdentifier)?.Value;

        return Guid.TryParse(userIdClaim, out userId);
    }
}
