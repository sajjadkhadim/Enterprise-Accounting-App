
using System.Security.Claims;
using Accounting.AccountsReceivable.Application.CreditNotes.DTOs;
using Accounting.AccountsReceivable.Application.CreditNotes.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.AccountsReceivable;

[ApiController]
[Authorize]
[Route("api/accounts-receivable/credit-notes")]
public sealed class CustomerCreditNotesController : ControllerBase
{
    private readonly CreateCustomerCreditNoteService _createService;
    private readonly CustomerCreditNoteInquiryService _inquiryService;
    private readonly SubmitCustomerCreditNoteForApprovalService _submitService;
    private readonly ApproveCustomerCreditNoteService _approveService;
    private readonly RejectCustomerCreditNoteService _rejectService;
    private readonly VoidCustomerCreditNoteService _voidService;
    private readonly PostCustomerCreditNoteService _postService;
    private readonly ApplyCustomerCreditNoteService _applyService;

    public CustomerCreditNotesController(
        CreateCustomerCreditNoteService createService,
        CustomerCreditNoteInquiryService inquiryService,
        SubmitCustomerCreditNoteForApprovalService submitService,
        ApproveCustomerCreditNoteService approveService,
        RejectCustomerCreditNoteService rejectService,
        VoidCustomerCreditNoteService voidService,
        PostCustomerCreditNoteService postService,
        ApplyCustomerCreditNoteService applyService)
    {
        _createService = createService;
        _inquiryService = inquiryService;
        _submitService = submitService;
        _approveService = approveService;
        _rejectService = rejectService;
        _voidService = voidService;
        _postService = postService;
        _applyService = applyService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateCustomerCreditNoteRequest request,
        CancellationToken cancellationToken)
    {
        var tenantIdValue = User.FindFirstValue("tenant_id");

        if (!Guid.TryParse(tenantIdValue, out var tenantId))
            return Unauthorized();

        var companyId = GetCompanyId();

        if (companyId is null)
            return BadRequest(new
            {
                message = "A valid X-Company-Id header is required."
            });

        var response = await _createService.ExecuteAsync(
            request,
            tenantId,
            companyId.Value,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { creditNoteId = response.Id },
            response);
    }

    [HttpGet("{creditNoteId:guid}")]
    public async Task<IActionResult> GetById(
        Guid creditNoteId,
        CancellationToken cancellationToken)
    {
        var tenantIdValue = User.FindFirstValue("tenant_id");

        if (!Guid.TryParse(tenantIdValue, out var tenantId))
            return Unauthorized();

        var companyId = GetCompanyId();

        if (companyId is null)
            return BadRequest(new
            {
                message = "A valid X-Company-Id header is required."
            });

        var response = await _inquiryService.ExecuteAsync(
            creditNoteId,
            tenantId,
            companyId.Value,
            cancellationToken);

        if (response is null)
            return NotFound();

        return Ok(response);
    }

    [HttpPost("{creditNoteId:guid}/submit")]
    public async Task<IActionResult> Submit(
        Guid creditNoteId,
        CancellationToken cancellationToken)
    {
        var (tenantId, companyId, error) = GetTenantAndCompany();

        if (error is not null)
            return error;

        await _submitService.ExecuteAsync(
            creditNoteId,
            tenantId,
            companyId,
            cancellationToken);

        return Ok(new
        {
            message = "Customer credit note submitted for approval successfully."
        });
    }

    [HttpPost("{creditNoteId:guid}/approve")]
    public async Task<IActionResult> Approve(
        Guid creditNoteId,
        CancellationToken cancellationToken)
    {
        var (tenantId, companyId, error) = GetTenantAndCompany();

        if (error is not null)
            return error;

        await _approveService.ExecuteAsync(
            creditNoteId,
            tenantId,
            companyId,
            cancellationToken);

        return Ok(new
        {
            message = "Customer credit note approved successfully."
        });
    }

    [HttpPost("{creditNoteId:guid}/reject")]
    public async Task<IActionResult> Reject(
        Guid creditNoteId,
        CancellationToken cancellationToken)
    {
        var (tenantId, companyId, error) = GetTenantAndCompany();

        if (error is not null)
            return error;

        await _rejectService.ExecuteAsync(
            creditNoteId,
            tenantId,
            companyId,
            cancellationToken);

        return Ok(new
        {
            message = "Customer credit note rejected successfully."
        });
    }

    [HttpPost("{creditNoteId:guid}/void")]
    public async Task<IActionResult> Void(
        Guid creditNoteId,
        CancellationToken cancellationToken)
    {
        var (tenantId, companyId, error) = GetTenantAndCompany();

        if (error is not null)
            return error;

        await _voidService.ExecuteAsync(
            creditNoteId,
            tenantId,
            companyId,
            cancellationToken);

        return Ok(new
        {
            message = "Customer credit note voided successfully."
        });
    }

    [HttpPost("{creditNoteId:guid}/post")]
    public async Task<IActionResult> Post(
        Guid creditNoteId,
        CancellationToken cancellationToken)
    {
        var (tenantId, companyId, error) = GetTenantAndCompany();

        if (error is not null)
            return error;

        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var journalEntryId = await _postService.ExecuteAsync(
            creditNoteId,
            tenantId,
            companyId,
            userId,
            cancellationToken);

        return Ok(new
        {
            message = "Customer credit note posted successfully.",
            journalEntryId
        });
    }

    [HttpPost("{creditNoteId:guid}/applications")]
    public async Task<IActionResult> Apply(
        Guid creditNoteId,
        [FromBody] ApplyCustomerCreditNoteRequest request,
        CancellationToken cancellationToken)
    {
        var (tenantId, companyId, error) = GetTenantAndCompany();

        if (error is not null)
            return error;

        var applicationId = await _applyService.ExecuteAsync(
            creditNoteId,
            request,
            tenantId,
            companyId,
            cancellationToken);

        return Ok(new
        {
            message = "Customer credit note applied successfully.",
            applicationId
        });
    }

    private Guid? GetCompanyId()
    {
        var value = Request.Headers["X-Company-Id"].FirstOrDefault();

        return Guid.TryParse(value, out var companyId)
            ? companyId
            : null;
    }

    private (Guid TenantId, Guid CompanyId, IActionResult? Error)
        GetTenantAndCompany()
    {
        var tenantIdValue = User.FindFirstValue("tenant_id");

        if (!Guid.TryParse(tenantIdValue, out var tenantId))
            return (Guid.Empty, Guid.Empty, Unauthorized());

        var companyId = GetCompanyId();

        if (companyId is null)
            return (
                Guid.Empty,
                Guid.Empty,
                BadRequest("A valid X-Company-Id header is required."));

        return (tenantId, companyId.Value, null);
    }
}
