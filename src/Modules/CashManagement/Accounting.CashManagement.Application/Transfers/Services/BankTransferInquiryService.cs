
using Accounting.CashManagement.Application.Transfers.DTOs;
using Accounting.CashManagement.Domain.Transfers.Interfaces;
using Accounting.Domain.Common.Interfaces;

namespace Accounting.CashManagement.Application.Transfers.Services;

public sealed class BankTransferInquiryService
{
    private readonly IBankTransferRepository _transferRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ICompanyContext _companyContext;

    public BankTransferInquiryService(
        IBankTransferRepository transferRepository,
        ITenantContext tenantContext,
        ICompanyContext companyContext)
    {
        _transferRepository = transferRepository;
        _tenantContext = tenantContext;
        _companyContext = companyContext;
    }

    public async Task<BankTransferResponse?> ExecuteAsync(
        Guid transferId,
        CancellationToken cancellationToken = default)
    {
        if (transferId == Guid.Empty)
            throw new ArgumentException("Transfer ID is required.");

        var tenantId = _tenantContext.TenantId!.Value;
        var companyId = _companyContext.CompanyId!.Value;

        var transfer = await _transferRepository.GetByIdAsync(
            transferId,
            tenantId,
            companyId,
            cancellationToken);

        if (transfer is null)
            return null;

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
