
using Accounting.AccountsReceivable.Application.Receipts.DTOs;
using Accounting.AccountsReceivable.Domain.Receipts.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.AccountsReceivable.Application.Receipts.Services;

public sealed class CustomerReceiptInquiryService
{
    private readonly ICustomerReceiptRepository _receiptRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public CustomerReceiptInquiryService(
        ICustomerReceiptRepository receiptRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _receiptRepository = receiptRepository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    public async Task<CustomerReceiptResponse> GetByIdAsync(
        Guid receiptId,
        CancellationToken cancellationToken = default)
    {
        var tenantId = _tenantContext.TenantId;
        var companyId = _companyContext.CompanyId;

        if (!tenantId.HasValue || tenantId.Value == Guid.Empty)
            throw new InvalidOperationException("Tenant context is missing.");

        if (!companyId.HasValue || companyId.Value == Guid.Empty)
            throw new InvalidOperationException("Company context is missing.");

        if (receiptId == Guid.Empty)
            throw new ArgumentException("Receipt ID is required.");

        var receipt = await _receiptRepository.GetByIdAsync(
            receiptId,
            tenantId!.Value,
            companyId!.Value,
            cancellationToken);

        if (receipt is null)
            throw new InvalidOperationException("Customer receipt was not found.");

        return new CustomerReceiptResponse
        {
            Id = receipt.Id,
            CompanyId = receipt.CompanyId,
            AccountingBookId = receipt.AccountingBookId,
            CustomerId = receipt.CustomerId,
            ReceiptNumber = receipt.ReceiptNumber,
            ReceiptDate = receipt.ReceiptDate,
            CurrencyCode = receipt.CurrencyCode,
            BankAccountId = receipt.BankAccountId,
            ReceiptMethod = receipt.ReceiptMethod,
            Status = receipt.Status,
            TotalAmount = receipt.TotalAmount,
            JournalEntryId = receipt.JournalEntryId,
            ReversalJournalEntryId = receipt.ReversalJournalEntryId,
            ReversedAtUtc = receipt.ReversedAtUtc,
            CreatedAtUtc = receipt.CreatedAtUtc,
            Allocations = receipt.Allocations.Select(x =>
                new CustomerReceiptAllocationResponse
                {
                    Id = x.Id,
                    CustomerInvoiceId = x.CustomerInvoiceId,
                    Amount = x.Amount
                }).ToList()
        };
    }
}
