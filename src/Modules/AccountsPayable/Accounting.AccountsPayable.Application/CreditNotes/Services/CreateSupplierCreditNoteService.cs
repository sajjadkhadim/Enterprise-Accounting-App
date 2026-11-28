
using Accounting.AccountsPayable.Domain.CreditNotes.Entities;
using Accounting.AccountsPayable.Domain.CreditNotes.Interfaces;
using Accounting.AccountsPayable.Domain.Bills.Repositories;
using Accounting.AccountsPayable.Domain.Suppliers.Enums;

namespace Accounting.AccountsPayable.Application.CreditNotes.Services;

public sealed class CreateSupplierCreditNoteService
{
    private readonly ISupplierCreditNoteRepository _creditNoteRepository;
    private readonly ISupplierBillRepository _billRepository;

    public CreateSupplierCreditNoteService(
        ISupplierCreditNoteRepository creditNoteRepository,
        ISupplierBillRepository billRepository)
    {
        _creditNoteRepository = creditNoteRepository;
        _billRepository = billRepository;
    }

    public async Task<Guid> ExecuteAsync(
        Guid tenantId,
        Guid companyId,
        Guid accountingBookId,
        Guid supplierId,
        string creditNoteNumber,
        string? supplierReferenceNumber,
        DateOnly creditNoteDate,
        string currencyCode,
        IReadOnlyCollection<CreateCreditNoteLineData> lines,
        CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty || companyId == Guid.Empty)
            throw new ArgumentException("Tenant and company are required.");

        if (accountingBookId == Guid.Empty || supplierId == Guid.Empty)
            throw new ArgumentException(
                "Accounting book and supplier are required.");

        if (string.IsNullOrWhiteSpace(creditNoteNumber))
            throw new ArgumentException(
                "Credit note number is required.");

        if (string.IsNullOrWhiteSpace(currencyCode) ||
            currencyCode.Trim().Length != 3)
            throw new ArgumentException("A valid currency code is required.");

        if (!await _billRepository.AccountingBookExistsAsync(
            accountingBookId, tenantId, companyId, cancellationToken))
            throw new InvalidOperationException("Accounting book not found.");

        var supplier = await _billRepository.GetSupplierAsync(
            supplierId, tenantId, companyId, cancellationToken)
            ?? throw new InvalidOperationException("Supplier not found.");

        if (supplier.Status != SupplierStatus.Active)
            throw new InvalidOperationException("Supplier is not active.");

        var normalizedCurrency = currencyCode.Trim().ToUpperInvariant();

        if (supplier.CurrencyCode != normalizedCurrency)
            throw new InvalidOperationException(
                "Credit note currency must match supplier currency.");

        if (await _creditNoteRepository.ExistsByNumberAsync(
            tenantId, companyId, creditNoteNumber.Trim(), cancellationToken))
            throw new InvalidOperationException(
                "Credit note number already exists for this company.");

        if (lines.Count == 0)
            throw new ArgumentException(
                "At least one credit note line is required.");

        var accountIds = lines.Select(x => x.AccountId).Distinct().ToList();

        if (!await _billRepository.AccountsAreValidAsync(
            accountIds, tenantId, companyId,
            accountingBookId, cancellationToken))
            throw new InvalidOperationException(
                "One or more accounts are invalid or not posting accounts.");

        var creditNote = new SupplierCreditNote(
            tenantId,
            companyId,
            accountingBookId,
            supplierId,
            creditNoteNumber,
            creditNoteDate,
            normalizedCurrency,
            supplierReferenceNumber);

        foreach (var line in lines)
        {
            creditNote.AddLine(new SupplierCreditNoteLine(
                line.AccountId,
                line.Description,
                line.Quantity,
                line.UnitPrice,
                line.TaxRate));
        }

        if (creditNote.TotalAmount <= 0)
            throw new InvalidOperationException(
                "Credit note total must be greater than zero.");

        await _creditNoteRepository.AddAsync(
            creditNote, cancellationToken);

        await _creditNoteRepository.SaveChangesAsync(cancellationToken);

        return creditNote.Id;
    }
}

public sealed record CreateCreditNoteLineData(
    Guid AccountId,
    string Description,
    decimal Quantity,
    decimal UnitPrice,
    decimal TaxRate);
