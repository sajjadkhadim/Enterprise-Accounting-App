
using Accounting.AccountsReceivable.Application.CreditNotes.DTOs;
using Accounting.AccountsReceivable.Domain.CreditNotes.Entities;
using Accounting.AccountsReceivable.Domain.CreditNotes.Enums;
using Accounting.AccountsReceivable.Domain.CreditNotes.Interfaces;
using Accounting.AccountsReceivable.Domain.Invoices.Enums;
using Accounting.Application.Abstractions;

namespace Accounting.AccountsReceivable.Application.CreditNotes.Services;

public sealed class ApplyCustomerCreditNoteService
{
    private readonly ICustomerCreditNoteRepository _creditNoteRepository;
    private readonly ICustomerCreditNoteApplicationRepository _applicationRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ApplyCustomerCreditNoteService(
        ICustomerCreditNoteRepository creditNoteRepository,
        ICustomerCreditNoteApplicationRepository applicationRepository,
        IUnitOfWork unitOfWork)
    {
        _creditNoteRepository = creditNoteRepository;
        _applicationRepository = applicationRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> ExecuteAsync(
        Guid creditNoteId,
        ApplyCustomerCreditNoteRequest request,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        if (creditNoteId == Guid.Empty ||
            tenantId == Guid.Empty ||
            companyId == Guid.Empty)
        {
            throw new InvalidOperationException(
                "Credit note, tenant, and company IDs are required.");
        }

        ArgumentNullException.ThrowIfNull(request);

        if (request.CustomerInvoiceId == Guid.Empty)
            throw new InvalidOperationException(
                "Customer invoice ID is required.");

        if (request.Amount <= 0)
            throw new InvalidOperationException(
                "Application amount must be greater than zero.");

        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var creditNote = await _creditNoteRepository.GetForUpdateAsync(
                    creditNoteId,
                    tenantId,
                    companyId,
                    ct);

                if (creditNote is null)
                    throw new InvalidOperationException(
                        "Customer credit note was not found.");

                if (creditNote.Status is not (
                    CustomerCreditNoteStatus.Posted or
                    CustomerCreditNoteStatus.PartiallyApplied))
                {
                    throw new InvalidOperationException(
                        "Only posted or partially applied credit notes can be applied.");
                }

                // Lock the invoice before checking its outstanding balance.
                var invoice = await _creditNoteRepository.GetInvoiceForUpdateAsync(
                    request.CustomerInvoiceId,
                    tenantId,
                    companyId,
                    ct);

                if (invoice is null)
                    throw new InvalidOperationException(
                        "Customer invoice was not found.");

                if (invoice.CustomerId != creditNote.CustomerId ||
                    invoice.AccountingBookId != creditNote.AccountingBookId ||
                    invoice.CompanyId != creditNote.CompanyId ||
                    invoice.CurrencyCode != creditNote.CurrencyCode)
                {
                    throw new InvalidOperationException(
                        "Credit note and invoice must belong to the same customer, company, accounting book, and currency.");
                }

                if (invoice.Status is not (
                    CustomerInvoiceStatus.Posted or
                    CustomerInvoiceStatus.PartiallyPaid or
                    CustomerInvoiceStatus.Overdue))
                {
                    throw new InvalidOperationException(
                        "Credit note can only be applied to posted, partially paid, or overdue invoices.");
                }

                var unappliedCreditNoteBalance =
                    creditNote.UnappliedAmount;

                if (request.Amount > unappliedCreditNoteBalance)
                    throw new InvalidOperationException(
                        "Application amount exceeds the remaining credit note balance.");

                var outstandingInvoiceBalance =
                    await _creditNoteRepository.GetInvoiceOutstandingBalanceAsync(
                        invoice.Id,
                        tenantId,
                        ct);

                if (request.Amount > outstandingInvoiceBalance)
                    throw new InvalidOperationException(
                        "Application amount exceeds the invoice outstanding balance.");

                var application = new CustomerCreditNoteApplication(
                    invoice.Id,
                    request.Amount);

                creditNote.AddApplication(application);

                var remainingInvoiceBalance =
                    outstandingInvoiceBalance - request.Amount;

                invoice.UpdatePaymentStatus(remainingInvoiceBalance);

                await _applicationRepository.AddAsync(application, ct);
                await _creditNoteRepository.SaveChangesAsync(ct);

                return application.Id;
            },
            cancellationToken);
    }
}
