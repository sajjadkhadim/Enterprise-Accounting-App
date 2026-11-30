
using Accounting.CashManagement.Application.Transfers.DTOs;
using Accounting.CashManagement.Domain.Transfers.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Transfers.Services;

public sealed class BankTransferListService
{
    private readonly IBankTransferRepository _transferRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public BankTransferListService(
        IBankTransferRepository transferRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _transferRepository = transferRepository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    public async Task<IReadOnlyList<BankTransferResponse>> ExecuteAsync(
        Guid accountingBookId,
        Guid? sourceBankAccountId = null,
        Guid? destinationBankAccountId = null,
        CancellationToken cancellationToken = default)
    {
        if (accountingBookId == Guid.Empty)
            throw new ArgumentException("Accounting book ID is required.");

        var tenantId = _tenantContext.TenantId!.Value;
        var companyId = _companyContext.CompanyId!.Value;

        var transfers = await _transferRepository.SearchAsync(
            tenantId,
            companyId,
            accountingBookId,
            sourceBankAccountId,
            destinationBankAccountId,
            cancellationToken);

        return transfers.Select(transfer => new BankTransferResponse(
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
            transfer.CreatedAtUtc))
            .ToList();
    }
}
