
using System.Security.Claims;
using Accounting.Domain.Common.Interfaces;
using Accounting.Inventory.Application.Adjustments.DTOs;
using Accounting.Inventory.Application.Adjustments.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.Inventory;

[ApiController]
[Authorize]
[Route("api/inventory/adjustments")]
public sealed class InventoryAdjustmentsController : ControllerBase
{
    private readonly IInventoryAdjustmentService _adjustmentService;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public InventoryAdjustmentsController(
        IInventoryAdjustmentService adjustmentService,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _adjustmentService = adjustmentService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateInventoryAdjustmentRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return Unauthorized();

        var result = await _adjustmentService.CreateAsync(
            tenantId,
            companyId,
            request,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { adjustmentId = result.Id },
            result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return Unauthorized();

        var result = await _adjustmentService.GetAllAsync(
            tenantId,
            companyId,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{adjustmentId:guid}")]
    public async Task<IActionResult> GetById(
        Guid adjustmentId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return Unauthorized();

        var result = await _adjustmentService.GetByIdAsync(
            tenantId,
            companyId,
            adjustmentId,
            cancellationToken);

        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost("{adjustmentId:guid}/post")]
    public async Task<IActionResult> Post(
        Guid adjustmentId,
        [FromQuery] Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return Unauthorized();

        if (accountingBookId == Guid.Empty)
            return BadRequest("A valid accountingBookId is required.");

        if (!TryGetUser(out var userId))
            return Unauthorized("A valid authenticated user ID is required.");
            
        var result = await _adjustmentService.PostAsync(
            tenantId,
            companyId,
            accountingBookId,
            adjustmentId,
            userId,
            cancellationToken);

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

    private bool TryGetUser(out Guid userId)
    {
        userId = Guid.Empty;

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        return Guid.TryParse(userIdClaim, out userId);
    }
}
