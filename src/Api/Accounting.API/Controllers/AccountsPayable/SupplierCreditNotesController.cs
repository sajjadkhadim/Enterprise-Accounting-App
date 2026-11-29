
using Accounting.AccountsPayable.Application.CreditNotes.DTOs;
using Accounting.AccountsPayable.Application.CreditNotes.Services;
using Accounting.Domain.Common.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.AccountsPayable;

[ApiController]
[Authorize]
[Route("api/accounts-payable/credit-notes")]
public sealed class SupplierCreditNotesController : ControllerBase
{
    private readonly CreateSupplierCreditNoteService _createService;
    private readonly SubmitSupplierCreditNoteForApprovalService _submitService;
    private readonly ApproveSupplierCreditNoteService _approveService;
    private readonly PostSupplierCreditNoteService _postService;
    private readonly RejectSupplierCreditNoteService _rejectService;
    private readonly ApplySupplierCreditNoteService _applySupplierCreditNoteService;
    private readonly SupplierCreditNoteApplicationInquiryService _applicationInquiryService;

    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public SupplierCreditNotesController(
        CreateSupplierCreditNoteService createService,
        SubmitSupplierCreditNoteForApprovalService submitService,
        ApproveSupplierCreditNoteService approveService,
        PostSupplierCreditNoteService postService,
        RejectSupplierCreditNoteService rejectService,
        ApplySupplierCreditNoteService applySupplierCreditNoteService,
        SupplierCreditNoteApplicationInquiryService applicationInquiryService,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _createService = createService;
        _submitService = submitService;
        _approveService = approveService;
        _postService = postService;
        _rejectService = rejectService;
        _applySupplierCreditNoteService = applySupplierCreditNoteService;
        _applicationInquiryService = applicationInquiryService;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateSupplierCreditNoteRequest request,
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

            var creditNoteId = await _createService.ExecuteAsync(
                _tenantContext.TenantId.Value,
                _companyContext.CompanyId.Value,
                request.AccountingBookId,
                request.SupplierId,
                request.CreditNoteNumber,
                request.SupplierReferenceNumber,
                request.CreditNoteDate,
                request.CurrencyCode,
                request.Lines.Select(x => new CreateCreditNoteLineData(
                    x.AccountId,
                    x.Description,
                    x.Quantity,
                    x.UnitPrice,
                    x.TaxRate)).ToList(),
                cancellationToken);

            return Ok(new
            {
                id = creditNoteId,
                message = "Supplier credit note created successfully."
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{creditNoteId:guid}/submit")]
    public async Task<IActionResult> SubmitForApproval(
    Guid creditNoteId,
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

            await _submitService.ExecuteAsync(
                _tenantContext.TenantId.Value,
                _companyContext.CompanyId.Value,
                creditNoteId,
                cancellationToken);

            return Ok(new
            {
                message = "Supplier credit note submitted for approval successfully."
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{creditNoteId:guid}/approve")]
    public async Task<IActionResult> Approve(
    Guid creditNoteId,
    CancellationToken cancellationToken)
    {
        try
        {
            if (!_tenantContext.TenantId.HasValue ||
                !_companyContext.CompanyId.HasValue)
                return BadRequest(new { message = "Tenant and company context are required." });

            await _approveService.ExecuteAsync(
                _tenantContext.TenantId.Value,
                _companyContext.CompanyId.Value,
                creditNoteId,
                cancellationToken);

            return Ok(new { message = "Supplier credit note approved successfully." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{creditNoteId:guid}/post")]
    public async Task<IActionResult> Post(
    Guid creditNoteId,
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

            var userIdValue = User.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (!Guid.TryParse(userIdValue, out var userId))
            {
                return Unauthorized(new
                {
                    message = "Authenticated user ID is invalid."
                });
            }

            await _postService.ExecuteAsync(
                creditNoteId,
                _tenantContext.TenantId.Value,
                _companyContext.CompanyId.Value,
                userId,
                cancellationToken);

            return Ok(new
            {
                message = "Supplier credit note posted successfully."
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPost("{creditNoteId:guid}/reject")]
    public async Task<IActionResult> Reject(
        Guid creditNoteId,
        CancellationToken cancellationToken)
    {
        try
        {
            if (!_tenantContext.TenantId.HasValue ||
                !_companyContext.CompanyId.HasValue)
                return BadRequest(new { message = "Tenant and company context are required." });

            await _rejectService.ExecuteAsync(
                _tenantContext.TenantId.Value,
                _companyContext.CompanyId.Value,
                creditNoteId,
                cancellationToken);

            return Ok(new { message = "Supplier credit note rejected successfully." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }


    [HttpPost("{creditNoteId:guid}/apply")]
    public async Task<IActionResult> Apply(
        Guid creditNoteId,
        [FromBody] ApplySupplierCreditNoteRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var appliedAmount = await _applySupplierCreditNoteService.ExecuteAsync(
                creditNoteId,
                request,
                cancellationToken);

            return Ok(new
            {
                message = "Supplier credit note applied successfully.",
                appliedAmount
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("{creditNoteId:guid}/applications")]
    public async Task<IActionResult> GetApplications(
        Guid creditNoteId,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _applicationInquiryService.ExecuteAsync(
                creditNoteId,
                cancellationToken);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

}
