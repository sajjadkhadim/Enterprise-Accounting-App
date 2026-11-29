
using Accounting.AccountsReceivable.Domain.Invoices.Entities;
using Accounting.AccountsReceivable.Domain.Receipts.Enums;
using Accounting.AccountsReceivable.Domain.Receipts.Interfaces;
using Accounting.Application.Abstractions;
using Accounting.GeneralLedger.Application.Journals.Services;

namespace Accounting.AccountsReceivable.Application.Receipts.Services;

public sealed class ReverseCustomerReceiptService
{
    private readonly ICustomerReceiptRepository _receiptRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ReverseJournalEntryService _reverseJournalEntryService;

    public ReverseCustomerReceiptService(
        ICustomerReceiptRepository receiptRepository,
        IUnitOfWork unitOfWork,
        ReverseJournalEntryService reverseJournalEntryService)
    {
        _receiptRepository = receiptRepository;
        _unitOfWork = unitOfWork;
        _reverseJournalEntryService = reverseJournalEntryService;
    }

    public async Task<Guid> ExecuteAsync(
        Guid receiptId,
        Guid tenantId,
        Guid companyId,
        Guid userId,
        DateOnly reversalDate,
        CancellationToken cancellationToken = default)
    {
        if (receiptId == Guid.Empty ||
            tenantId == Guid.Empty ||
            companyId == Guid.Empty ||
            userId == Guid.Empty)
        {
            throw new InvalidOperationException(
                "Receipt, tenant, company and user IDs are required.");
        }

        return await _unitOfWork.ExecuteInTransactionAsync(
            ct => ExecuteWithinTransactionAsync(
                receiptId,
                tenantId,
                companyId,
                userId,
                reversalDate,
                ct),
            cancellationToken);
    }

    private async Task<Guid> ExecuteWithinTransactionAsync(
        Guid receiptId,
        Guid tenantId,
        Guid companyId,
        Guid userId,
        DateOnly reversalDate,
        CancellationToken cancellationToken)
    {
        var receipt = await _receiptRepository.GetForUpdateAsync(
            receiptId,
            tenantId,
            companyId,
            cancellationToken);

        if (receipt is null)
            throw new InvalidOperationException(
                "Customer receipt was not found.");

        if (receipt.Status != CustomerReceiptStatus.Posted)
            throw new InvalidOperationException(
                "Only posted customer receipts can be reversed.");

        if (!receipt.JournalEntryId.HasValue)
            throw new InvalidOperationException(
                "The customer receipt has no original journal entry.");

        var orderedAllocations = receipt.Allocations
            .OrderBy(x => x.CustomerInvoiceId)
            .ToList();

        if (orderedAllocations.Count == 0)
            throw new InvalidOperationException(
                "Customer receipt has no invoice allocations.");

        var lockedInvoices =
            new Dictionary<Guid, (CustomerInvoice Invoice, decimal Outstanding)>();

        foreach (var allocation in orderedAllocations)
        {
            var invoice = await _receiptRepository.GetInvoiceForUpdateAsync(
                allocation.CustomerInvoiceId,
                tenantId,
                companyId,
                cancellationToken);

            if (invoice is null)
                throw new InvalidOperationException(
                    $"Customer invoice '{allocation.CustomerInvoiceId}' was not found.");

            if (invoice.CustomerId != receipt.CustomerId ||
                invoice.AccountingBookId != receipt.AccountingBookId ||
                invoice.CurrencyCode != receipt.CurrencyCode)
            {
                throw new InvalidOperationException(
                    "The customer invoice does not match the receipt customer, accounting book, or currency.");
            }

            var outstanding =
                await _receiptRepository.GetInvoiceOutstandingBalanceAsync(
                    invoice.Id,
                    tenantId,
                    cancellationToken);

            lockedInvoices.Add(
                allocation.CustomerInvoiceId,
                (invoice, outstanding));
        }

        var reversalJournalEntryId =
            await _reverseJournalEntryService.ExecuteWithinTransactionAsync(
                receipt.JournalEntryId.Value,
                tenantId,
                userId,
                $"ARRECR-{Guid.NewGuid():N}",
                reversalDate,
                cancellationToken);

        receipt.MarkAsReversed(reversalJournalEntryId);

        foreach (var allocation in orderedAllocations)
        {
            var lockedInvoice = lockedInvoices[allocation.CustomerInvoiceId];

            var restoredBalance = Math.Min(
                lockedInvoice.Invoice.TotalAmount,
                lockedInvoice.Outstanding + allocation.Amount);

            lockedInvoice.Invoice.UpdatePaymentStatus(restoredBalance);
        }

        await _receiptRepository.SaveChangesAsync(cancellationToken);

        return reversalJournalEntryId;
    }
}
