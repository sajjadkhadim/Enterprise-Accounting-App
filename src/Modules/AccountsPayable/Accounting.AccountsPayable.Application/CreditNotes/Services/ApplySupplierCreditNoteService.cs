
using Accounting.AccountsPayable.Application.CreditNotes.DTOs;
using Accounting.AccountsPayable.Domain.Bills.Enums;
using Accounting.AccountsPayable.Domain.Bills.Repositories;
using Accounting.AccountsPayable.Domain.CreditNotes.Entities;
using Accounting.AccountsPayable.Domain.CreditNotes.Enums;
using Accounting.AccountsPayable.Domain.CreditNotes.Interfaces;
using Accounting.AccountsPayable.Domain.Payments.Enums;
using Accounting.AccountsPayable.Domain.Payments.Interfaces;
using Accounting.Application.Abstractions;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.AccountsPayable.Application.CreditNotes.Services;

public sealed class ApplySupplierCreditNoteService
{
    private readonly ISupplierCreditNoteRepository _creditNoteRepository;
    private readonly ISupplierCreditNoteApplicationRepository _applicationRepository;
    private readonly ISupplierBillRepository _billRepository;
    private readonly ISupplierPaymentRepository _paymentRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IUnitOfWork _unitOfWork;

    public ApplySupplierCreditNoteService(
        ISupplierCreditNoteRepository creditNoteRepository,
        ISupplierCreditNoteApplicationRepository applicationRepository,
        ISupplierBillRepository billRepository,
        ISupplierPaymentRepository paymentRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        IUnitOfWork unitOfWork)
    {
        _creditNoteRepository = creditNoteRepository;
        _applicationRepository = applicationRepository;
        _billRepository = billRepository;
        _paymentRepository = paymentRepository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _unitOfWork = unitOfWork;
    }

    public async Task<decimal> ExecuteAsync(
        Guid creditNoteId,
        ApplySupplierCreditNoteRequest request,
        CancellationToken cancellationToken = default)
    {
        if (creditNoteId == Guid.Empty)
            throw new ArgumentException("Credit note ID is required.");

        if (request is null || request.Applications.Count == 0)
            throw new ArgumentException("At least one bill application is required.");

        var tenantId = _tenantContext.TenantId;
        var companyId = _companyContext.CompanyId;

        if (tenantId == Guid.Empty || companyId is null || companyId == Guid.Empty)
            throw new InvalidOperationException(
                "An active tenant and company are required.");

        if (request.Applications.Any(x =>
                x.SupplierBillId == Guid.Empty || x.Amount <= 0))
            throw new ArgumentException(
                "Every application must have a valid bill ID and positive amount.");

        if (request.Applications.GroupBy(x => x.SupplierBillId)
            .Any(group => group.Count() > 1))
            throw new ArgumentException(
                "A supplier bill can only appear once in an application request.");

        foreach (var application in request.Applications)
        {
            if (decimal.Round(application.Amount, 2) != application.Amount)
                throw new ArgumentException(
                    "Application amounts cannot have more than two decimal places.");
        }

        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var creditNote = await _creditNoteRepository.GetForUpdateAsync(
                    creditNoteId,
                    tenantId!.Value,
                    companyId.Value,
                    ct);

                if (creditNote is null)
                    throw new KeyNotFoundException("Supplier credit note not found.");

                if (creditNote.Status is not (
                    SupplierCreditNoteStatus.Posted or
                    SupplierCreditNoteStatus.PartiallyApplied))
                    throw new InvalidOperationException(
                        "Only posted or partially applied credit notes can be applied.");

                var alreadyApplied =
                    await _applicationRepository.GetTotalAppliedAmountAsync(
                        creditNoteId,
                        tenantId!.Value,
                        companyId.Value,
                        ct);

                var unappliedAmount = decimal.Round(
                    creditNote.TotalAmount - alreadyApplied, 2);

                var requestedTotal = decimal.Round(
                    request.Applications.Sum(x => x.Amount), 2);

                if (requestedTotal > unappliedAmount)
                    throw new InvalidOperationException(
                        "The requested amount exceeds the credit note's unapplied balance.");

                var bills = new Dictionary<Guid,
                    Accounting.AccountsPayable.Domain.Bills.Entities.SupplierBill>();

                foreach (var application in request.Applications
                    .OrderBy(x => x.SupplierBillId))
                {
                    var bill = await _billRepository.GetForUpdateAsync(
                        application.SupplierBillId,
                        tenantId!.Value,
                        companyId.Value,
                        ct);

                    if (bill is null)
                        throw new KeyNotFoundException(
                            $"Supplier bill {application.SupplierBillId} was not found.");

                    if (bill.SupplierId != creditNote.SupplierId ||
                        bill.CompanyId != creditNote.CompanyId ||
                        bill.AccountingBookId != creditNote.AccountingBookId ||
                        bill.CurrencyCode != creditNote.CurrencyCode)
                        throw new InvalidOperationException(
                            "The supplier bill must match the credit note's supplier, company, accounting book, and currency.");

                    if (bill.Status is not (
                        BillStatus.Posted or BillStatus.PartiallyPaid))
                        throw new InvalidOperationException(
                            "Only posted or partially paid supplier bills can receive credit applications.");

                    var outstanding = await _paymentRepository
                        .GetBillOutstandingBalanceAsync(
                            bill.Id,
                            tenantId!.Value,
                            companyId.Value,
                            ct);

                    if (application.Amount > outstanding)
                        throw new InvalidOperationException(
                            $"Application amount exceeds the outstanding balance of bill {bill.BillNumber}.");

                    bills.Add(bill.Id, bill);
                }

                foreach (var application in request.Applications)
                {
                    var bill = bills[application.SupplierBillId];

                    var outstanding = await _paymentRepository
                        .GetBillOutstandingBalanceAsync(
                            bill.Id,
                            tenantId!.Value,
                            companyId.Value,
                            ct);

                    var record = new SupplierCreditNoteApplication(
                        tenantId!.Value,
                        companyId.Value,
                        creditNoteId,
                        bill.Id,
                        application.Amount);

                    await _applicationRepository.AddAsync(record, ct);

                    bill.UpdatePaymentStatus(
                        decimal.Round(outstanding - application.Amount, 2));
                }

                creditNote.UpdateApplicationStatus(
                    decimal.Round(unappliedAmount - requestedTotal, 2));

                await _applicationRepository.SaveChangesAsync(ct);
                await _billRepository.SaveChangesAsync(ct);
                await _creditNoteRepository.SaveChangesAsync(ct);

                return requestedTotal;
            },
            cancellationToken);
    }
}
