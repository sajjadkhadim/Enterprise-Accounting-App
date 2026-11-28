
using System.Security.Claims;
using Accounting.AccountsPayable.Application.Payments.DTOs;
using Accounting.AccountsPayable.Application.Payments.Services;
using Accounting.AccountsPayable.Domain.Payments.Enums;
using Accounting.Domain.Common.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.AccountsPayable;

[Authorize]
[ApiController]
[Route("api/accounts-payable/payments")]
public class SupplierPaymentsController : ControllerBase
{
    private readonly CreateSupplierPaymentService _createPaymentService;
    private readonly PostSupplierPaymentService _postSupplierPaymentService;
    private readonly SupplierPaymentInquiryService _inquiryService;
    private readonly ReverseSupplierPaymentService _reverseSupplierPaymentService;
    private readonly VoidSupplierPaymentService _voidSupplierPaymentService;

    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public SupplierPaymentsController(
        CreateSupplierPaymentService createPaymentService,
        PostSupplierPaymentService postSupplierPaymentService,
        SupplierPaymentInquiryService inquiryService,
        ReverseSupplierPaymentService reverseSupplierPaymentService,
        VoidSupplierPaymentService voidSupplierPaymentService,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _createPaymentService = createPaymentService;
        _postSupplierPaymentService = postSupplierPaymentService;
        _inquiryService = inquiryService;
        _reverseSupplierPaymentService = reverseSupplierPaymentService;
        _voidSupplierPaymentService = voidSupplierPaymentService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpPost]
    [ProducesResponseType(typeof(SupplierPaymentResponse), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(
        [FromBody] CreateSupplierPaymentRequest request,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("Tenant and company context are required.");

        try
        {
            var result = await _createPaymentService.ExecuteAsync(
                request,
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Id },
                result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPost("{paymentId:guid}/post")]
    public async Task<IActionResult> Post(
        Guid paymentId,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("Tenant and company context are required.");

        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userId, out var parsedUserId))
            return Unauthorized();

        try
        {
            await _postSupplierPaymentService.ExecuteAsync(
                paymentId,
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                parsedUserId,
                cancellationToken);

            return Ok(new
            {
                message = "Supplier payment posted successfully and General Ledger journal created."
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("Tenant and company context are required.");

        var result = await _inquiryService.GetByIdAsync(
            id,
            _tenantContext.TenantId!.Value,
            _companyContext.CompanyId!.Value,
            cancellationToken);

        if (result is null)
            return NotFound(new { message = "Supplier payment not found." });

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] string? paymentNumber,
        [FromQuery] Guid? supplierId,
        [FromQuery] SupplierPaymentStatus? status,
        [FromQuery] DateOnly? fromDate,
        [FromQuery] DateOnly? toDate,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("Tenant and company context are required.");

        try
        {
            var result = await _inquiryService.SearchAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                paymentNumber,
                supplierId,
                status,
                fromDate,
                toDate,
                page,
                pageSize,
                cancellationToken);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{paymentId:guid}/reverse")]
    public async Task<IActionResult> Reverse(
    Guid paymentId,
    [FromQuery] DateOnly reversalDate,
    CancellationToken cancellationToken)
    {
        try
        {
            if (!_tenantContext.TenantId.HasValue ||
                !_companyContext.CompanyId.HasValue)
            {
                return BadRequest(new
                {
                    message = "Tenant and company context are required."
                });
            }

            var userIdClaim = User.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (!Guid.TryParse(userIdClaim, out var userId))
                return Unauthorized();

            var reversalJournalId =
                await _reverseSupplierPaymentService.ExecuteAsync(
                    paymentId,
                    _tenantContext.TenantId.Value,
                    _companyContext.CompanyId.Value,
                    userId,
                    reversalDate,
                    cancellationToken);

            return Ok(new
            {
                message = "Supplier payment reversed successfully.",
                reversalJournalEntryId = reversalJournalId
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{paymentId:guid}/void")]
    public async Task<IActionResult> Void(
    Guid paymentId,
    CancellationToken cancellationToken)
    {
        try
        {
            if (!_tenantContext.TenantId.HasValue ||
                !_companyContext.CompanyId.HasValue)
            {
                return BadRequest(new
                {
                    message = "Tenant and company context are required."
                });
            }

            await _voidSupplierPaymentService.ExecuteAsync(
                paymentId,
                _tenantContext.TenantId.Value,
                _companyContext.CompanyId.Value,
                cancellationToken);

            return Ok(new
            {
                message = "Draft supplier payment voided successfully."
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
