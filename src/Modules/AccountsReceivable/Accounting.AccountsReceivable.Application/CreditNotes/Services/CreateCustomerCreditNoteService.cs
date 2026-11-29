using Accounting.AccountsReceivable.Application.CreditNotes.DTOs;
using Accounting.AccountsReceivable.Domain.CreditNotes.Entities;
using Accounting.AccountsReceivable.Domain.CreditNotes.Interfaces;
using Accounting.Application.Abstractions;

namespace Accounting.AccountsReceivable.Application.CreditNotes.Services;

public class CreateCustomerCreditNoteService
{
    private readonly ICustomerCreditNoteRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateCustomerCreditNoteService(
        ICustomerCreditNoteRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<CustomerCreditNoteResponse> ExecuteAsync(
        CreateCustomerCreditNoteRequest request,
        Guid tenantId,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Tenant ID is required.");

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company ID is required.");

        ArgumentNullException.ThrowIfNull(request);

        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                if (await _repository.ExistsByNumberAsync(
                    tenantId,
                    companyId,
                    request.CreditNoteNumber.Trim(),
                    ct))
                {
                    throw new InvalidOperationException(
                        "Credit note number already exists.");
                }

                if (!await _repository.CustomerExistsAsync(
                    request.CustomerId,
                    tenantId,
                    companyId,
                    ct))
                {
                    throw new InvalidOperationException(
                        "Customer is invalid or inactive.");
                }

                if (request.Lines is null || request.Lines.Count == 0)
                    throw new InvalidOperationException(
                        "At least one credit note line is required.");

                var accountIds = request.Lines
                    .Select(x => x.AccountId)
                    .Distinct()
                    .ToList();

                if (!await _repository.AccountsAreValidAsync(
                    accountIds,
                    tenantId,
                    request.AccountingBookId,
                    ct))
                {
                    throw new InvalidOperationException(
                        "One or more credit note accounts are invalid for the accounting book.");
                }

                var creditNote = new CustomerCreditNote(
                    tenantId,
                    companyId,
                    request.AccountingBookId,
                    request.CustomerId,
                    request.CreditNoteNumber,
                    request.CreditNoteDate,
                    request.CurrencyCode,
                    request.CustomerReferenceNumber);

                foreach (var lineRequest in request.Lines)
                {
                    creditNote.AddLine(
                        new CustomerCreditNoteLine(
                            lineRequest.AccountId,
                            lineRequest.Description,
                            lineRequest.Quantity,
                            lineRequest.UnitPrice,
                            lineRequest.TaxRate));
                }

                await _repository.AddAsync(creditNote, ct);
                await _repository.SaveChangesAsync(ct);

                return Map(creditNote);
            },
            cancellationToken);
    }

    private static CustomerCreditNoteResponse Map(
        CustomerCreditNote creditNote)
    {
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
            Lines = creditNote.Lines.Select(x => new CustomerCreditNoteLineResponse
            {
                Id = x.Id,
                AccountId = x.AccountId,
                Description = x.Description,
                Quantity = x.Quantity,
                UnitPrice = x.UnitPrice,
                TaxRate = x.TaxRate,
                Subtotal = x.Subtotal,
                TaxAmount = x.TaxAmount,
                Total = x.Total
            }).ToList(),
            Applications = creditNote.Applications.Select(x =>
                new CustomerCreditNoteApplicationResponse
                {
                    Id = x.Id,
                    CustomerInvoiceId = x.CustomerInvoiceId,
                    Amount = x.Amount,
                    AppliedAtUtc = x.AppliedAtUtc
                }).ToList()
        };
    }
}