
using Accounting.AccountsReceivable.Application.CreditNotes.DTOs;
using Accounting.AccountsReceivable.Domain.CreditNotes.Interfaces;

namespace Accounting.AccountsReceivable.Application.CreditNotes.Services;

public sealed class CustomerCreditNoteInquiryService
{
    private readonly ICustomerCreditNoteRepository _repository;

    public CustomerCreditNoteInquiryService(
        ICustomerCreditNoteRepository repository)
    {
        _repository = repository;
    }

    public async Task<CustomerCreditNoteResponse?> ExecuteAsync(
        Guid creditNoteId,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        var creditNote = await _repository.GetByIdAsync(
            creditNoteId,
            tenantId,
            companyId,
            cancellationToken);

        if (creditNote is null)
            return null;

        return new CustomerCreditNoteResponse
        {
            Id = creditNote.Id,
            CompanyId = creditNote.CompanyId,
            AccountingBookId = creditNote.AccountingBookId,
            CustomerId = creditNote.CustomerId,
            CreditNoteNumber = creditNote.CreditNoteNumber,
            CustomerReferenceNumber = creditNote.CustomerReferenceNumber,
            CreditNoteDate = creditNote.CreditNoteDate,
            CurrencyCode = creditNote.CurrencyCode,
            Status = (int)creditNote.Status,
            Subtotal = creditNote.Subtotal,
            TaxTotal = creditNote.TaxTotal,
            TotalAmount = creditNote.TotalAmount,
            AppliedAmount = creditNote.AppliedAmount,
            UnappliedAmount = creditNote.UnappliedAmount,
            JournalEntryId = creditNote.JournalEntryId,
            CreatedAtUtc = creditNote.CreatedAtUtc,

            Lines = creditNote.Lines.Select(line =>
                new CustomerCreditNoteLineResponse
                {
                    Id = line.Id,
                    AccountId = line.AccountId,
                    Description = line.Description,
                    Quantity = line.Quantity,
                    UnitPrice = line.UnitPrice,
                    TaxRate = line.TaxRate,
                    Subtotal = line.Subtotal,
                    TaxAmount = line.TaxAmount,
                    Total = line.Total
                }).ToList(),

            Applications = creditNote.Applications.Select(application =>
                new CustomerCreditNoteApplicationResponse
                {
                    Id = application.Id,
                    CustomerInvoiceId = application.CustomerInvoiceId,
                    Amount = application.Amount,
                    AppliedAtUtc = application.AppliedAtUtc
                }).ToList()
        };
    }
}
