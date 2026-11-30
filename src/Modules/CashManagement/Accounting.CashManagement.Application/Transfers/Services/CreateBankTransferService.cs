
using Accounting.Application.Abstractions;
using Accounting.CashManagement.Application.Transfers.DTOs;
using Accounting.CashManagement.Domain.Transfers.Entities;
using Accounting.CashManagement.Domain.Transfers.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Transfers.Services;

public sealed class CreateBankTransferService
{
    private readonly IBankTransferRepository _transferRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IUnitOfWork _unitOfWork;

    public CreateBankTransferService(
        IBankTransferRepository transferRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext,
        IUnitOfWork unitOfWork)
    {
        _transferRepository = transferRepository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
        _unitOfWork = unitOfWork;
    }

    public async Task<BankTransferResponse> ExecuteAsync(
        Guid accountingBookId,
        CreateBankTransferRequest request,
        CancellationToken cancellationToken = default)
    {
        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        ArgumentNullException.ThrowIfNull(request);

        var tenantId = _tenantContext.TenantId!.Value;
        var companyId = _companyContext.CompanyId!.Value;

        if (tenantId == Guid.Empty || companyId == Guid.Empty)
            throw new InvalidOperationException(
                "Tenant and company contexts must be established.");

        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var currencyCode = request.CurrencyCode.Trim().ToUpperInvariant();

                var accountsAreValid =
                    await _transferRepository.BankAccountsAreValidAsync(
                        tenantId,
                        companyId,
                        accountingBookId,
                        request.SourceBankAccountId,
                        request.DestinationBankAccountId,
                        currencyCode,
                        ct);

                if (!accountsAreValid)
                    throw new InvalidOperationException(
                        "Both bank accounts must be active, belong to the selected company and accounting book, and use the transfer currency.");

                var numberExists =
                    await _transferRepository.ExistsByNumberAsync(
                        tenantId,
                        companyId,
                        accountingBookId,
                        request.TransferNumber.Trim(),
                        ct);

                if (numberExists)
                    throw new InvalidOperationException(
                        "A bank transfer with this number already exists.");

                var transfer = new BankTransfer(
                    tenantId,
                    companyId,
                    accountingBookId,
                    request.SourceBankAccountId,
                    request.DestinationBankAccountId,
                    request.TransferNumber,
                    request.Reference,
                    request.Description,
                    request.TransferDate,
                    request.Amount,
                    currencyCode);

                await _transferRepository.AddAsync(transfer, ct);
                await _transferRepository.SaveChangesAsync(ct);

                return MapToResponse(transfer);
            },
            cancellationToken);
    }

    private static BankTransferResponse MapToResponse(
        BankTransfer transfer)
    {
        return new BankTransferResponse(
            transfer.Id,
            transfer.CompanyId,
            transfer.AccountingBookId,
            transfer.SourceBankAccountId,
            transfer.DestinationBankAccountId,
            transfer.TransferNumber,
            transfer.Reference,
            transfer.Description,
            transfer.TransferDate,
            transfer.Amount,
            transfer.CurrencyCode,
            transfer.Status,
            transfer.JournalEntryId,
            transfer.ReversalJournalEntryId,
            transfer.CreatedAtUtc);
    }
}
