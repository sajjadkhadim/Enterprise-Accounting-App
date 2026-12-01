
using Accounting.Application.Abstractions;
using Accounting.CashManagement.Application.Transfers.DTOs;
using Accounting.CashManagement.Domain.Transfers.Enums;
using Accounting.CashManagement.Domain.Transfers.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Transfers.Services;

public sealed class VoidBankTransferService
{
    private readonly IBankTransferRepository _transferRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;
    private readonly IUnitOfWork _unitOfWork;

    public VoidBankTransferService(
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
        Guid transferId,
        CancellationToken cancellationToken = default)
    {
        if (transferId == Guid.Empty)
            throw new ArgumentException("Transfer ID is required.");

        var tenantId = _tenantContext.TenantId;
        var companyId = _companyContext.CompanyId;

        if (tenantId is null || tenantId == Guid.Empty)
            throw new UnauthorizedAccessException("Tenant context is required.");

        if (companyId is null || companyId == Guid.Empty)
            throw new UnauthorizedAccessException("Company context is required.");

        return await _unitOfWork.ExecuteInTransactionAsync(
            async ct =>
            {
                var transfer = await _transferRepository.GetForUpdateAsync(
                    transferId,
                    tenantId.Value,
                    companyId.Value,
                    ct);

                if (transfer is null)
                    throw new KeyNotFoundException(
                        "Bank transfer was not found.");

                if (transfer.Status != BankTransferStatus.Draft)
                    throw new InvalidOperationException(
                        "Only draft bank transfers can be voided.");

                transfer.Void();

                await _transferRepository.SaveChangesAsync(ct);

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
            },
            cancellationToken);
    }
}
