
using Accounting.AccountsReceivable.Application.Receipts.DTOs;
using Accounting.AccountsReceivable.Domain.Invoices.Enums;
using Accounting.AccountsReceivable.Domain.Receipts.Entities;
using Accounting.AccountsReceivable.Domain.Receipts.Enums;
using Accounting.AccountsReceivable.Domain.Receipts.Interfaces;
using Accounting.Application.Abstractions;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.AccountsReceivable.Application.Receipts.Services;

public sealed class CreateCustomerReceiptService
{
    private readonly ICustomerReceiptRepository _receiptRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IUnitOfWork _unitOfWork;

    public CreateCustomerReceiptService(
        ICustomerReceiptRepository receiptRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        IUnitOfWork unitOfWork)
    {
        _receiptRepository = receiptRepository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _unitOfWork = unitOfWork;
    }

    public async Task<CustomerReceiptResponse> ExecuteAsync(
        CreateCustomerReceiptRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var tenantId = _tenantContext.TenantId;
        var companyId = _companyContext.CompanyId;

        if (!tenantId.HasValue || tenantId.Value == Guid.Empty)
            throw new InvalidOperationException("Tenant context is missing.");

        if (!companyId.HasValue || companyId.Value == Guid.Empty)
            throw new InvalidOperationException("Company context is missing.");

        if (request.AccountingBookId == Guid.Empty ||
            request.CustomerId == Guid.Empty ||
            request.BankAccountId == Guid.Empty)
            throw new InvalidOperationException(
                "Accounting book, customer and bank account are required.");

        if (string.IsNullOrWhiteSpace(request.ReceiptNumber) ||
            request.ReceiptNumber.Trim().Length > 50)
            throw new InvalidOperationException(
                "Receipt number is required and cannot exceed 50 characters.");

        var currencyCode = request.CurrencyCode.Trim().ToUpperInvariant();

        if (currencyCode.Length != 3)
            throw new InvalidOperationException(
                "Currency code must contain exactly three characters.");

        if (!Enum.IsDefined(request.ReceiptMethod))
            throw new InvalidOperationException("Invalid receipt method.");

        if (request.Allocations is null || request.Allocations.Count == 0)
            throw new InvalidOperationException(
                "At least one invoice allocation is required.");

        if (request.Allocations.Any(x =>
                x.CustomerInvoiceId == Guid.Empty ||
                x.Amount <= 0 ||
                decimal.Round(x.Amount, 2) != x.Amount))
            throw new InvalidOperationException(
                "Every allocation must have a valid invoice ID and a positive amount with no more than two decimal places.");

        if (request.Allocations
            .GroupBy(x => x.CustomerInvoiceId)
            .Any(x => x.Count() > 1))
            throw new InvalidOperationException(
                "An invoice can only be allocated once per receipt.");

        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                if (!await _receiptRepository.CustomerExistsAsync(
                        request.CustomerId,
                        tenantId!.Value,
                        companyId!.Value,
                        ct))
                    throw new InvalidOperationException(
                        "Customer does not exist or is inactive.");

                if (!await _receiptRepository.BankAccountIsValidAsync(
                        request.BankAccountId,
                        tenantId!.Value,
                        request.AccountingBookId,
                        ct))
                    throw new InvalidOperationException(
                        "Bank account is invalid or does not belong to the accounting book.");

                if (await _receiptRepository.ExistsByNumberAsync(
                        tenantId!.Value,
                        companyId!.Value,
                        request.ReceiptNumber.Trim(),
                        ct))
                    throw new InvalidOperationException(
                        "Receipt number already exists.");

                var receipt = new CustomerReceipt(
                    tenantId!.Value,
                    companyId!.Value,
                    request.AccountingBookId,
                    request.CustomerId,
                    request.ReceiptNumber,
                    request.ReceiptDate,
                    currencyCode,
                    request.BankAccountId,
                    request.ReceiptMethod);

                var orderedAllocations = request.Allocations
                    .OrderBy(x => x.CustomerInvoiceId)
                    .ToList();

                foreach (var allocationRequest in orderedAllocations)
                {
                    var invoice = await _receiptRepository.GetInvoiceForUpdateAsync(
                        allocationRequest.CustomerInvoiceId,
                        tenantId!.Value,
                        companyId!.Value,
                        ct);

                    if (invoice is null ||
                        invoice.AccountingBookId != request.AccountingBookId ||
                        invoice.CustomerId != request.CustomerId ||
                        invoice.CurrencyCode != currencyCode ||
                        (invoice.Status != CustomerInvoiceStatus.Posted &&
                         invoice.Status != CustomerInvoiceStatus.PartiallyPaid &&
                         invoice.Status != CustomerInvoiceStatus.Overdue))
                    {
                        throw new InvalidOperationException(
                            $"Invoice {allocationRequest.CustomerInvoiceId} is invalid for this receipt.");
                    }

                    var outstanding =
                        await _receiptRepository.GetInvoiceOutstandingBalanceAsync(
                            allocationRequest.CustomerInvoiceId,
                            tenantId!.Value,
                            ct);

                    if (allocationRequest.Amount > outstanding)
                    {
                        throw new InvalidOperationException(
                            $"Allocation exceeds the outstanding balance for invoice {allocationRequest.CustomerInvoiceId}. Outstanding balance: {outstanding}.");
                    }

                    receipt.AddAllocation(
                        new CustomerReceiptAllocation(
                            allocationRequest.CustomerInvoiceId,
                            allocationRequest.Amount));
                }

                await _receiptRepository.AddAsync(receipt, ct);
                await _receiptRepository.SaveChangesAsync(ct);

                return MapResponse(receipt);
            },
            cancellationToken);
    }

    private static CustomerReceiptResponse MapResponse(
        CustomerReceipt receipt)
    {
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
