
using System.Security.Claims;
using Accounting.Domain.Common.Interfaces;
using Accounting.Purchasing.Application.Requisitions.DTOs;
using Accounting.Purchasing.Application.Requisitions.Interfaces;
using Accounting.Purchasing.Domain.Requisitions.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.Purchasing;

[ApiController]
[Authorize]
[Route("api/purchasing/requisitions")]
public class PurchaseRequisitionsController : ControllerBase
{
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IPurchaseRequisitionService _requisitionService;

    public PurchaseRequisitionsController(
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        IPurchaseRequisitionService requisitionService)
    {
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _requisitionService = requisitionService;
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

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreatePurchaseRequisitionRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        if (!TryGetUser(out var userId))
            return Unauthorized("A valid authenticated user ID is required.");

        try
        {
            var result = await _requisitionService.CreateAsync(
                tenantId,
                companyId,
                userId,
                request,
                cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { requisitionId = result.Id },
                result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] string? search,
        [FromQuery] PurchaseRequisitionStatus? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        try
        {
            var result = await _requisitionService.SearchAsync(
                tenantId,
                companyId,
                search,
                status,
                page,
                pageSize,
                cancellationToken);

            return Ok(new
            {
                result.TotalCount,
                result.Items,
                Page = page,
                PageSize = pageSize
            });
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("{requisitionId:guid}")]
    public async Task<IActionResult> GetById(
        Guid requisitionId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        var result = await _requisitionService.GetByIdAsync(
            tenantId,
            companyId,
            requisitionId,
            cancellationToken);

        return result is null ? NotFound() : Ok(result);
    }

    [HttpPatch("{requisitionId:guid}/submit")]
    public async Task<IActionResult> Submit(
        Guid requisitionId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        try
        {
            var result = await _requisitionService.SubmitAsync(
                tenantId,
                companyId,
                requisitionId,
                cancellationToken);

            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpPatch("{requisitionId:guid}/cancel")]
    public async Task<IActionResult> Cancel(
        Guid requisitionId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId))
            return BadRequest("Tenant or company context is missing.");

        try
        {
            await _requisitionService.CancelAsync(
                tenantId,
                companyId,
                requisitionId,
                cancellationToken);

            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }
}
