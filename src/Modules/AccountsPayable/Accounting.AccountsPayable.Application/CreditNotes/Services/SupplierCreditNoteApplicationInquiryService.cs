
using Accounting.AccountsPayable.Application.CreditNotes.DTOs;
using Accounting.AccountsPayable.Domain.CreditNotes.Interfaces;
using Accounting.AccountsPayable.Domain.Bills.Repositories;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.AccountsPayable.Application.CreditNotes.Services;

public sealed class SupplierCreditNoteApplicationInquiryService
{
    private readonly ISupplierCreditNoteRepository _creditNoteRepository;
    private readonly ISupplierCreditNoteApplicationRepository _applicationRepository;
    private readonly ISupplierBillRepository _billRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public SupplierCreditNoteApplicationInquiryService(
        ISupplierCreditNoteRepository creditNoteRepository,
        ISupplierCreditNoteApplicationRepository applicationRepository,
        ISupplierBillRepository billRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _creditNoteRepository = creditNoteRepository;
        _applicationRepository = applicationRepository;
        _billRepository = billRepository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    public async Task<SupplierCreditNoteApplicationInquiryResponse> ExecuteAsync(
        Guid creditNoteId,
        CancellationToken cancellationToken = default)
    {
        if (creditNoteId == Guid.Empty)
            throw new ArgumentException("Credit note ID is required.");

        var tenantId = _tenantContext.TenantId;
        var companyId = _companyContext.CompanyId;

        if (tenantId == Guid.Empty || companyId is null || companyId == Guid.Empty)
            throw new InvalidOperationException(
                "An active tenant and company are required.");

        var creditNote = await _creditNoteRepository.GetByIdAsync(
            creditNoteId,
            tenantId!.Value,
            companyId.Value);

        if (creditNote is null)
            throw new KeyNotFoundException("Supplier credit note not found.");

        var applications = await _applicationRepository.GetByCreditNoteIdAsync(
            creditNoteId,
            tenantId!.Value,
            companyId.Value,
            cancellationToken);

        var totalApplied = applications.Sum(x => x.Amount);

        var response = new SupplierCreditNoteApplicationInquiryResponse
        {
            CreditNoteId = creditNote.Id,
            CreditNoteNumber = creditNote.CreditNoteNumber,
            CreditNoteTotal = creditNote.TotalAmount,
            TotalApplied = decimal.Round(totalApplied, 2),
            UnappliedAmount = decimal.Round(
                creditNote.TotalAmount - totalApplied, 2)
        };

        foreach (var application in applications)
        {
            var bill = await _billRepository.GetByIdAsync(
                application.SupplierBillId,
                tenantId!.Value,
                companyId.Value);

            response.Applications.Add(
                new SupplierCreditNoteApplicationResponse
                {
                    Id = application.Id,
                    SupplierCreditNoteId = application.SupplierCreditNoteId,
                    SupplierBillId = application.SupplierBillId,
                    BillNumber = bill?.BillNumber ?? "Unknown",
                    Amount = application.Amount,
                    AppliedAtUtc = application.AppliedAtUtc
                });
        }

        return response;
    }
}
