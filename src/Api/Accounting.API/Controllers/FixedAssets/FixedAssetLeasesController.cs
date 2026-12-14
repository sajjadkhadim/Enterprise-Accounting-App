using System.Security.Claims;
using Accounting.Domain.Common.Interfaces;
using Accounting.FixedAssets.Application.Leases.DTOs;
using Accounting.FixedAssets.Application.Leases.Services;
using Accounting.FixedAssets.Domain.Leases.Entities;
using Accounting.FixedAssets.Domain.Leases.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Controllers.FixedAssets;

[ApiController]
[Authorize]
[Route("api/fixed-assets/leases")]
public sealed class FixedAssetLeasesController : ControllerBase
{
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly CreateFixedAssetLeaseService _createLeaseService;
    private readonly ApproveFixedAssetLeaseService _approveLeaseService;
    private readonly ActivateFixedAssetLeaseService _activateLeaseService;
    private readonly GetLeasePaymentSchedulesService _getLeasePaymentSchedulesService;
    private readonly RecordLeasePaymentService _recordLeasePaymentService;
    private readonly GetLeasePaymentTransactionsService _getLeasePaymentTransactionsService;
    private readonly ApproveLeasePaymentService _approveLeasePaymentService;
    private readonly PostLeasePaymentService _postLeasePaymentService;
    private readonly SubmitFixedAssetLeaseService _submitFixedAssetLeaseService;
    private readonly IFixedAssetLeaseRepository _leaseRepository;


    public FixedAssetLeasesController(
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        CreateFixedAssetLeaseService createLeaseService,
        ApproveFixedAssetLeaseService approveLeaseService,
        ActivateFixedAssetLeaseService activateLeaseService,
        GetLeasePaymentSchedulesService getLeasePaymentSchedulesService,
        RecordLeasePaymentService recordLeasePaymentService,
        GetLeasePaymentTransactionsService getLeasePaymentTransactionsService,
        ApproveLeasePaymentService approveLeasePaymentService,
        PostLeasePaymentService postLeasePaymentService,
        SubmitFixedAssetLeaseService submitFixedAssetLeaseService,
        IFixedAssetLeaseRepository leaseRepository)
    {
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _createLeaseService = createLeaseService;
        _approveLeaseService = approveLeaseService;
        _activateLeaseService = activateLeaseService;
        _getLeasePaymentSchedulesService = getLeasePaymentSchedulesService;
        _recordLeasePaymentService = recordLeasePaymentService;
        _getLeasePaymentTransactionsService = getLeasePaymentTransactionsService;
        _approveLeasePaymentService = approveLeasePaymentService;
        _postLeasePaymentService = postLeasePaymentService;
        _submitFixedAssetLeaseService = submitFixedAssetLeaseService;
        _leaseRepository = leaseRepository;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateFixedAssetLeaseRequest request,
        CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        var tenantId = _tenantContext.TenantId!.Value;
        var companyId = _companyContext.CompanyId!.Value;

        if (request.CompanyId != companyId)
            return BadRequest("The requested company does not match the selected company.");

        if (request.AccountingBookId == Guid.Empty)
            return BadRequest("An accounting book is required.");

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        try
        {
            var lease = new FixedAssetLease(
                tenantId,
                companyId,
                request.AccountingBookId,
                request.FixedAssetId,
                request.LeaseNumber,
                request.Description,
                request.LessorName,
                request.Classification,
                request.CommencementDate,
                request.StartDate,
                request.EndDate,
                request.CurrencyCode,
                request.PaymentFrequency,
                request.PaymentTiming,
                request.PeriodicPayment,
                request.DiscountRate,
                request.DiscountRateType,
                request.PaymentCount,
                request.InitialDirectCosts,
                request.LeaseIncentives,
                request.InitialRestorationCost,
                request.HasPurchaseOption,
                request.PurchaseOptionAmount,
                request.ReasonablyCertainToExercisePurchaseOption,
                request.HasTerminationOption,
                request.TerminationOptionDate,
                request.ReasonablyCertainNotToTerminate,
                request.IsShortTermExemptionApplied,
                request.IsLowValueExemptionApplied);

            lease.ConfigureAccounts(
                request.LeaseLiabilityAccountId,
                request.RightOfUseAssetAccountId,
                request.DepreciationExpenseAccountId,
                request.InterestExpenseAccountId);

            var createdLease = await _createLeaseService.CreateAsync(
                lease,
                userId,
                cancellationToken);

            return Created(
                $"/api/fixed-assets/leases/{createdLease.Id}",
                new
                {
                    createdLease.Id,
                    createdLease.LeaseNumber,
                    createdLease.Status,
                    createdLease.InitialLeaseLiability,
                    createdLease.InitialRightOfUseAsset
                });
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

    [HttpGet("{leaseId:guid}")]
    public async Task<IActionResult> GetById(
    Guid leaseId,
    [FromQuery] Guid accountingBookId,
    CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        if (accountingBookId == Guid.Empty)
            return BadRequest("An accounting book is required.");

        var lease = await _leaseRepository.GetByIdAsync(
            _tenantContext.TenantId!.Value,
            _companyContext.CompanyId!.Value,
            accountingBookId,
            leaseId,
            cancellationToken);

        if (lease is null)
            return NotFound();

        return Ok(FixedAssetLeaseResponse.FromEntity(lease));
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
    [FromQuery] Guid accountingBookId,
    CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        if (accountingBookId == Guid.Empty)
            return BadRequest("An accounting book is required.");

        var leases = await _leaseRepository.GetAllAsync(
            _tenantContext.TenantId!.Value,
            _companyContext.CompanyId!.Value,
            accountingBookId,
            cancellationToken);

        var response = leases
            .Select(FixedAssetLeaseResponse.FromEntity)
            .ToList();

        return Ok(response);
    }

    [HttpPost("{leaseId:guid}/approve")]
    public async Task<IActionResult> Approve(
    Guid leaseId,
    [FromQuery] Guid accountingBookId,
    CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        if (accountingBookId == Guid.Empty)
            return BadRequest("An accounting book is required.");

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        try
        {
            await _approveLeaseService.ApproveAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                leaseId,
                userId,
                cancellationToken);

            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpPost("{leaseId:guid}/activate")]
    public async Task<IActionResult> Activate(
    Guid leaseId,
    [FromQuery] Guid accountingBookId,
    [FromBody] ActivateFixedAssetLeaseRequest request,
    CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        if (accountingBookId == Guid.Empty)
            return BadRequest("An accounting book is required.");

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(userIdClaim, out var userId))
            return Unauthorized();

        try
        {
            await _activateLeaseService.ActivateAsync(
                _tenantContext.TenantId!.Value,
                _companyContext.CompanyId!.Value,
                accountingBookId,
                leaseId,
                request.JournalEntryId,
                userId,
                cancellationToken);

            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpGet("{leaseId:guid}/payment-schedules")]
    public async Task<IActionResult> GetPaymentSchedules(
    Guid leaseId,
    [FromQuery] Guid accountingBookId,
    CancellationToken cancellationToken)
    {
        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return BadRequest("A tenant and company must be selected.");

        if (accountingBookId == Guid.Empty)
            return BadRequest("An accounting book is required.");

        var schedules = await _getLeasePaymentSchedulesService.GetByLeaseAsync(
            _tenantContext.TenantId!.Value,
            _companyContext.CompanyId!.Value,
            accountingBookId,
            leaseId,
            cancellationToken);

        return Ok(schedules);
    }


    [HttpPost("{leaseId:guid}/payments")]
    public async Task<IActionResult> RecordPayment(
        Guid leaseId,
        [FromQuery] Guid accountingBookId,
        [FromBody] RecordLeasePaymentRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return BadRequest("A tenant and company must be selected.");

        if (request.LeaseId != leaseId)
            return BadRequest("The lease ID in the route and request must match.");

        try
        {
            var transaction = await _recordLeasePaymentService.RecordAsync(
                tenantId,
                companyId,
                accountingBookId,
                leaseId,
                request.PaymentScheduleId,
                request.CashAccountId,
                userId,
                request.PaymentDate,
                request.Amount,
                request.CurrencyCode,
                request.PaymentReference,
                cancellationToken);

            return Ok(new
            {
                transaction.Id,
                transaction.LeaseId,
                transaction.PaymentScheduleId,
                transaction.PaymentDate,
                transaction.Amount,
                transaction.CurrencyCode,
                transaction.PaymentReference
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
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


    [HttpGet("payment-schedules/{scheduleId:guid}/transactions")]
    public async Task<IActionResult> GetPaymentTransactions(
        Guid scheduleId,
        [FromQuery] Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out _))
            return BadRequest("A tenant and company must be selected.");

        var transactions = await _getLeasePaymentTransactionsService.GetByScheduleAsync(
            tenantId,
            companyId,
            accountingBookId,
            scheduleId,
            cancellationToken);

        return Ok(transactions);
    }

    [HttpPost("payments/{paymentTransactionId:guid}/approve")]
    public async Task<IActionResult> ApproveLeasePayment(
    Guid paymentTransactionId,
    [FromQuery] Guid accountingBookId,
    CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return BadRequest("A tenant and company must be selected.");

        try
        {
            await _approveLeasePaymentService.ApproveAsync(
                tenantId,
                companyId,
                accountingBookId,
                paymentTransactionId,
                userId,
                cancellationToken);

            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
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

    [HttpPost("payments/{paymentTransactionId:guid}/post")]
    public async Task<IActionResult> PostLeasePayment(
        Guid paymentTransactionId,
        [FromQuery] Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return BadRequest("A tenant and company must be selected.");

        try
        {
            await _postLeasePaymentService.PostAsync(
                tenantId,
                companyId,
                accountingBookId,
                paymentTransactionId,
                userId,
                cancellationToken);

            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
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

    [HttpPost("{leaseId:guid}/submit")]
    public async Task<IActionResult> SubmitLease(
        Guid leaseId,
        [FromQuery] Guid accountingBookId,
        CancellationToken cancellationToken)
    {
        if (!TryGetContext(out var tenantId, out var companyId, out var userId))
            return BadRequest("A tenant and company must be selected.");

        try
        {
            await _submitFixedAssetLeaseService.SubmitAsync(
                tenantId,
                companyId,
                accountingBookId,
                leaseId,
                userId,
                cancellationToken);

            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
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

    private bool TryGetContext(
       out Guid tenantId,
       out Guid companyId,
       out Guid userId)
    {
        tenantId = Guid.Empty;
        companyId = Guid.Empty;
        userId = Guid.Empty;

        if (!_tenantContext.HasTenant || !_companyContext.HasCompany)
            return false;

        tenantId = _tenantContext.TenantId!.Value;
        companyId = _companyContext.CompanyId!.Value;

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        return Guid.TryParse(userIdClaim, out userId);
    }


}